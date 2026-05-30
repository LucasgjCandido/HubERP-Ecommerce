using System;

namespace HubERP_Negocio.Mapeamento
{
    public class Pedido
    {
        public int      ID           { get; set; }
        public string   NumeroPedido { get; set; }
        public string   Cliente      { get; set; }
        public int      IDProduto    { get; set; }
        public string   NomeProduto  { get; set; }
        public decimal  Valor        { get; set; }
        public string   Marketplace  { get; set; }
        public string   Status       { get; set; }
        public DateTime DataPedido   { get; set; }

        public static readonly string[] StatusOpcoes =
        {
            "Aguardando", "Em Processo", "Pronto para Envio",
            "Enviado", "Entregue", "Cancelado"
        };
    }
}
