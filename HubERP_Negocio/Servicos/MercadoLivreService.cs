using HubERP_Negocio.Mapeamento;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace HubERP_Negocio.Servicos
{
    public class MercadoLivreService
    {
        public const string RedirectUri = "https://www.mercadolivre.com.br";

        private const string AuthUrl  = "https://auth.mercadolivre.com.br/authorization";
        private const string TokenUrl = "https://api.mercadolibre.com/oauth/token";
        private const string ApiBase  = "https://api.mercadolibre.com";

        private readonly string _clientId;
        private readonly string _clientSecret;
        private          string _accessToken;

        public MercadoLivreService(string clientId, string clientSecret, string accessToken = null)
        {
            _clientId     = clientId;
            _clientSecret = clientSecret;
            _accessToken  = accessToken;
        }

        public string UrlAutorizacao()
            => $"{AuthUrl}?response_type=code&client_id={_clientId}&redirect_uri={Uri.EscapeDataString(RedirectUri)}";

        // Troca o código de autorização pelo access_token
        public (string accessToken, string refreshToken, string sellerId) TrocarCodigo(string code)
        {
            string corpo =
                $"grant_type=authorization_code&client_id={_clientId}&client_secret={_clientSecret}" +
                $"&code={code}&redirect_uri={Uri.EscapeDataString(RedirectUri)}";

            var dados = Deserializar(Post(TokenUrl, corpo));

            string at  = Val(dados, "access_token");
            string rt  = Val(dados, "refresh_token");
            string uid = Val(dados, "user_id");
            _accessToken = at;
            return (at, rt, uid);
        }

        // Renova o access_token usando o refresh_token
        public string RenovarToken(string refreshToken)
        {
            string corpo =
                $"grant_type=refresh_token&client_id={_clientId}&client_secret={_clientSecret}" +
                $"&refresh_token={refreshToken}";

            var dados = Deserializar(Post(TokenUrl, corpo));
            _accessToken = Val(dados, "access_token");
            return _accessToken;
        }

        // Busca pedidos do vendedor no período informado
        public List<Pedido> BuscarPedidos(string sellerId, DateTime de, DateTime ate)
        {
            var lista  = new List<Pedido>();
            int offset = 0;
            const int limit = 50;

            while (true)
            {
                string url = ApiBase + "/orders/search" +
                    $"?seller={sellerId}" +
                    $"&order.date_created.from={Uri.EscapeDataString(de.ToString("yyyy-MM-dd") + "T00:00:00.000-00:00")}" +
                    $"&order.date_created.to={Uri.EscapeDataString(ate.ToString("yyyy-MM-dd") + "T23:59:59.000-00:00")}" +
                    $"&offset={offset}&limit={limit}";

                var root    = Deserializar(Get(url));
                var results = root.ContainsKey("results") ? root["results"] as System.Collections.ArrayList : null;

                if (results == null || results.Count == 0) break;

                foreach (Dictionary<string, object> order in results)
                    lista.Add(MapearPedido(order));

                var paging = root.ContainsKey("paging") ? root["paging"] as Dictionary<string, object> : null;
                int total  = paging != null && paging.ContainsKey("total") ? Convert.ToInt32(paging["total"]) : 0;
                offset += results.Count;
                if (offset >= total) break;
            }

            return lista;
        }

        private Pedido MapearPedido(Dictionary<string, object> o)
        {
            string numero = "ML-" + Val(o, "id");

            string status = "Em Processo";
            switch (Val(o, "status"))
            {
                case "payment_required":   status = "Aguardando";        break;
                case "confirmed":
                case "payment_in_process": status = "Em Processo";       break;
                case "paid":               status = "Pronto para Envio"; break;
                case "shipped":            status = "Enviado";           break;
                case "delivered":          status = "Entregue";          break;
                case "cancelled":          status = "Cancelado";         break;
            }

            DateTime data = DateTime.Now;
            DateTime.TryParse(Val(o, "date_created"), out data);

            string cliente = "—";
            if (o.ContainsKey("buyer") && o["buyer"] is Dictionary<string, object> buyer)
                cliente = Val(buyer, "nickname") ?? "—";

            string  produto = "—";
            decimal valor   = 0;

            if (o.ContainsKey("order_items") && o["order_items"] is System.Collections.ArrayList items && items.Count > 0)
            {
                if (items[0] is Dictionary<string, object> item)
                {
                    if (item.ContainsKey("item") && item["item"] is Dictionary<string, object> info)
                        produto = Val(info, "title") ?? "—";

                    decimal up = 0; int qtd = 1;
                    decimal.TryParse(Val(item, "unit_price"), NumberStyles.Any, CultureInfo.InvariantCulture, out up);
                    int.TryParse(Val(item, "quantity"), out qtd);
                    valor = up * (qtd > 0 ? qtd : 1);
                }
            }

            // total_amount é mais confiável quando disponível
            decimal totalAmt;
            if (decimal.TryParse(Val(o, "total_amount"), NumberStyles.Any, CultureInfo.InvariantCulture, out totalAmt) && totalAmt > 0)
                valor = totalAmt;

            return new Pedido
            {
                NumeroPedido = numero,
                Cliente      = cliente,
                IDProduto    = 0,
                NomeProduto  = produto,
                Valor        = valor,
                Marketplace  = "Mercado Livre",
                Status       = status,
                DataPedido   = data
            };
        }

        private Dictionary<string, object> Deserializar(string json)
            => new JavaScriptSerializer { MaxJsonLength = int.MaxValue }
               .Deserialize<Dictionary<string, object>>(json);

        private static string Val(Dictionary<string, object> d, string k)
            => d != null && d.ContainsKey(k) ? d[k]?.ToString() : null;

        private string Get(string url)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Headers.Add("Authorization", "Bearer " + _accessToken);
            req.Accept = "application/json";
            using (var resp   = (HttpWebResponse)req.GetResponse())
            using (var reader = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                return reader.ReadToEnd();
        }

        private static string Post(string url, string corpo)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(corpo);
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method        = "POST";
            req.ContentType   = "application/x-www-form-urlencoded";
            req.ContentLength = bytes.Length;
            using (var s = req.GetRequestStream())
                s.Write(bytes, 0, bytes.Length);
            using (var resp   = (HttpWebResponse)req.GetResponse())
            using (var reader = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                return reader.ReadToEnd();
        }
    }
}
