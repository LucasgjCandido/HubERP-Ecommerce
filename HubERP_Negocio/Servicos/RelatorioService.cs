using HubERP_Negocio.Mapeamento;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace HubERP_Negocio.Servicos
{
    public static class RelatorioService
    {
        public static string GerarEAbrir(List<Pedido> pedidos, DateTime de, DateTime ate)
        {
            string html    = GerarHtml(pedidos, de, ate);
            string caminho = Path.Combine(Path.GetTempPath(), "HubERP_Relatorio_Semanal.html");
            File.WriteAllText(caminho, html, Encoding.UTF8);
            return caminho;
        }

        private static string GerarHtml(List<Pedido> pedidos, DateTime de, DateTime ate)
        {
            decimal totalFaturado = pedidos.Sum(p => p.Valor);
            decimal ticketMedio   = pedidos.Count > 0 ? totalFaturado / pedidos.Count : 0;

            var porMarketplace = pedidos
                .GroupBy(p => p.Marketplace)
                .Select(g => new { Marketplace = g.Key, Qtd = g.Count(), Total = g.Sum(p => p.Valor) })
                .OrderByDescending(x => x.Total)
                .ToList();

            var sb = new StringBuilder();

            sb.Append(@"<!DOCTYPE html>
<html lang='pt-BR'>
<head>
<meta charset='UTF-8'>
<title>Relatório Semanal de Pedidos — Hub ERP</title>
<style>
  * { box-sizing: border-box; margin: 0; padding: 0; }
  body { font-family: 'Segoe UI', Arial, sans-serif; background: #f0f4f8; color: #2d3748; padding: 40px; }
  .page { max-width: 1050px; margin: 0 auto; }

  /* Header */
  .header { background: linear-gradient(135deg, #0a0e14 0%, #1a2744 100%); color: #fff; padding: 32px 40px; border-radius: 12px; margin-bottom: 28px; display: flex; justify-content: space-between; align-items: flex-end; }
  .header-left h1 { font-size: 22px; font-weight: 700; letter-spacing: 0.3px; }
  .header-left .sub { font-size: 13px; color: #8ecae6; margin-top: 6px; }
  .header-right { text-align: right; font-size: 12px; color: #8ecae6; line-height: 1.8; }
  .header-right .periodo { font-size: 16px; color: #fff; font-weight: 600; }
  .accent { width: 50px; height: 3px; background: #00c875; border-radius: 2px; margin-top: 10px; }

  /* Cards de resumo */
  .cards { display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 28px; }
  .card { background: #fff; border-radius: 10px; padding: 22px 24px; box-shadow: 0 2px 10px rgba(0,0,0,.07); border-top: 3px solid transparent; }
  .card.azul   { border-color: #1e88e5; }
  .card.verde  { border-color: #00c875; }
  .card.roxo   { border-color: #7b2ff7; }
  .card.amr    { border-color: #f9a825; }
  .card .lbl   { font-size: 11px; font-weight: 700; text-transform: uppercase; letter-spacing: 1px; color: #718096; }
  .card .val   { font-size: 26px; font-weight: 700; margin-top: 10px; }
  .card.azul  .val { color: #1e88e5; }
  .card.verde .val { color: #00c875; }
  .card.roxo  .val { color: #7b2ff7; }
  .card.amr   .val { color: #d68910; }

  /* Seções */
  .section { margin-bottom: 28px; }
  .section-title { font-size: 15px; font-weight: 700; color: #2d3748; margin-bottom: 14px; display: flex; align-items: center; gap: 10px; }
  .section-title::after { content: ''; flex: 1; height: 1px; background: #e2e8f0; }

  /* Tabela por marketplace */
  .mkt-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); gap: 12px; }
  .mkt-card { background: #fff; border-radius: 8px; padding: 16px 20px; box-shadow: 0 1px 6px rgba(0,0,0,.06); }
  .mkt-card .mkt-name { font-size: 13px; font-weight: 700; color: #4a5568; margin-bottom: 8px; }
  .mkt-card .mkt-val  { font-size: 20px; font-weight: 700; color: #1e88e5; }
  .mkt-card .mkt-sub  { font-size: 12px; color: #a0aec0; margin-top: 4px; }

  /* Tabela de pedidos */
  table { width: 100%; border-collapse: collapse; background: #fff; border-radius: 10px; overflow: hidden; box-shadow: 0 2px 10px rgba(0,0,0,.07); }
  thead { background: #0a0e14; }
  thead th { padding: 14px 16px; text-align: left; font-size: 11px; font-weight: 700; text-transform: uppercase; letter-spacing: 1px; color: #8ecae6; }
  tbody td { padding: 13px 16px; border-bottom: 1px solid #edf2f7; font-size: 13px; color: #4a5568; }
  tbody tr:last-child td { border-bottom: none; }
  tbody tr:hover { background: #f7fafc; }
  .num { font-weight: 600; color: #2d3748; }
  .val { font-weight: 600; color: #2d3748; }

  /* Badges de status */
  .badge { display: inline-block; padding: 4px 10px; border-radius: 20px; font-size: 11px; font-weight: 700; }
  .s-entregue { background: #c6f6d5; color: #22543d; }
  .s-enviado  { background: #bee3f8; color: #2a4a6b; }
  .s-pronto   { background: #fefcbf; color: #744210; }
  .s-processo { background: #e9d8fd; color: #44337a; }
  .s-aguard   { background: #fed7aa; color: #7b341e; }
  .s-cancel   { background: #fed7d7; color: #742a2a; }

  /* Footer */
  .footer { text-align: center; font-size: 11px; color: #a0aec0; margin-top: 32px; padding-top: 20px; border-top: 1px solid #e2e8f0; }
  .no-data { text-align: center; padding: 60px 20px; color: #a0aec0; font-size: 15px; }

  @media print {
    body { background: #fff; padding: 20px; }
    .card, table, .mkt-card { box-shadow: none; border: 1px solid #e2e8f0; }
  }
</style>
</head>
<body>
<div class='page'>
");

            // Header
            sb.Append($@"
  <div class='header'>
    <div class='header-left'>
      <h1>Hub ERP Ecommerce</h1>
      <div class='sub'>Relatório Semanal de Pedidos</div>
      <div class='accent'></div>
    </div>
    <div class='header-right'>
      <div class='periodo'>{de:dd/MM/yyyy} — {ate:dd/MM/yyyy}</div>
      <div>Gerado em {DateTime.Now:dd/MM/yyyy} às {DateTime.Now:HH:mm}</div>
      <div>{pedidos.Count} pedido(s) no período</div>
    </div>
  </div>
");

            // Cards de resumo
            sb.Append($@"
  <div class='cards'>
    <div class='card azul'>
      <div class='lbl'>Total de Pedidos</div>
      <div class='val'>{pedidos.Count}</div>
    </div>
    <div class='card verde'>
      <div class='lbl'>Total Faturado</div>
      <div class='val'>{totalFaturado:C2}</div>
    </div>
    <div class='card roxo'>
      <div class='lbl'>Ticket Médio</div>
      <div class='val'>{ticketMedio:C2}</div>
    </div>
    <div class='card amr'>
      <div class='lbl'>Marketplaces Ativos</div>
      <div class='val'>{porMarketplace.Count}</div>
    </div>
  </div>
");

            // Por marketplace
            sb.Append(@"
  <div class='section'>
    <div class='section-title'>Por Marketplace</div>
    <div class='mkt-grid'>
");
            if (porMarketplace.Count == 0)
            {
                sb.Append("<div class='no-data'>Nenhum dado no período.</div>");
            }
            else
            {
                foreach (var m in porMarketplace)
                {
                    sb.Append($@"
      <div class='mkt-card'>
        <div class='mkt-name'>{m.Marketplace}</div>
        <div class='mkt-val'>{m.Total:C2}</div>
        <div class='mkt-sub'>{m.Qtd} pedido(s)</div>
      </div>");
                }
            }

            sb.Append(@"
    </div>
  </div>
");

            // Tabela de pedidos
            sb.Append(@"
  <div class='section'>
    <div class='section-title'>Pedidos do Período</div>
    <table>
      <thead>
        <tr>
          <th>Número</th>
          <th>Cliente</th>
          <th>Produto</th>
          <th>Marketplace</th>
          <th>Data</th>
          <th>Status</th>
          <th style='text-align:right'>Valor</th>
        </tr>
      </thead>
      <tbody>
");

            if (pedidos.Count == 0)
            {
                sb.Append("<tr><td colspan='7' class='no-data'>Nenhum pedido encontrado para o período.</td></tr>");
            }
            else
            {
                foreach (var p in pedidos.OrderByDescending(x => x.DataPedido))
                {
                    string badgeClass = BadgeClass(p.Status);
                    string produtoSafe = p.NomeProduto.Length > 40
                        ? p.NomeProduto.Substring(0, 40) + "…"
                        : p.NomeProduto;

                    sb.Append($@"
        <tr>
          <td class='num'>{p.NumeroPedido}</td>
          <td>{p.Cliente}</td>
          <td>{produtoSafe}</td>
          <td>{p.Marketplace}</td>
          <td>{p.DataPedido:dd/MM/yyyy}</td>
          <td><span class='badge {badgeClass}'>{p.Status}</span></td>
          <td class='val' style='text-align:right'>{p.Valor:C2}</td>
        </tr>");
                }
            }

            sb.Append(@"
      </tbody>
    </table>
  </div>
");

            // Footer
            sb.Append($@"
  <div class='footer'>
    Hub ERP Ecommerce &nbsp;•&nbsp; Relatório gerado automaticamente em {DateTime.Now:dd/MM/yyyy HH:mm}
  </div>
</div>
</body>
</html>");

            return sb.ToString();
        }

        private static string BadgeClass(string status)
        {
            switch (status)
            {
                case "Entregue":          return "s-entregue";
                case "Enviado":           return "s-enviado";
                case "Pronto para Envio": return "s-pronto";
                case "Em Processo":       return "s-processo";
                case "Aguardando":        return "s-aguard";
                case "Cancelado":         return "s-cancel";
                default:                  return "s-processo";
            }
        }
    }
}
