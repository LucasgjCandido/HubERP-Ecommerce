using HubERP_Negocio.DAO;
using HubERP_Win.Tema;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace HubERP_Win.Controles
{
    public partial class FinanceiroUC : UserControl
    {
        public FinanceiroUC()
        {
            InitializeComponent();
            AplicarTema();
            dtpInicio.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpFim.Value    = DateTime.Now;
            Calcular();
        }

        private void btnCalcular_Click(object sender, EventArgs e) => Calcular();

        private void Calcular()
        {
            try
            {
                var dao    = new FinanceiroDAO();
                var resumo = dao.ObterResumo(dtpInicio.Value.Date, dtpFim.Value.Date);
                var porMkt = dao.ObterPorMarketplace(dtpInicio.Value.Date, dtpFim.Value.Date);

                lblTotalVendido.Text = resumo.TotalVendido.ToString("C2");
                lblTotalTaxas.Text   = resumo.TotalTaxas.ToString("C2");
                lblLucro.Text        = resumo.LucroEstimado.ToString("C2");
                lblQtdPedidos.Text   = resumo.QtdPedidos.ToString();
                lblLucro.ForeColor   = resumo.LucroEstimado >= 0 ? Cores.Verde : Cores.Vermelho;

                chart.Series.Clear();
                chart.ChartAreas[0].BackColor                     = Cores.FundoCard;
                chart.ChartAreas[0].AxisX.LabelStyle.ForeColor    = Cores.TextoSecundario;
                chart.ChartAreas[0].AxisY.LabelStyle.ForeColor    = Cores.TextoSecundario;
                chart.ChartAreas[0].AxisX.LineColor               = Cores.Borda;
                chart.ChartAreas[0].AxisY.LineColor               = Cores.Borda;
                chart.ChartAreas[0].AxisY.MajorGrid.LineColor     = Cores.Borda;
                chart.ChartAreas[0].AxisX.MajorGrid.Enabled       = false;
                chart.ChartAreas[0].AxisY.LabelStyle.Format       = "C0";

                var serie = new Series("Vendas")
                {
                    ChartType           = SeriesChartType.Column,
                    IsValueShownAsLabel = true,
                    LabelForeColor      = Cores.TextoSecundario,
                    Font                = Cores.FonteLabel
                };
                serie["LabelFormat"] = "C0";

                Color[] coresMkt = { Cores.Amarelo, Cores.Vermelho, Cores.AzulClaro, Cores.Roxo };
                int idx = 0;

                foreach (var m in porMkt)
                {
                    var pt = serie.Points.Add((double)m.Total);
                    pt.AxisLabel = m.Marketplace;
                    pt.Color     = coresMkt[idx % coresMkt.Length];
                    pt.ToolTip   = $"{m.Marketplace}: {m.Total:C2} ({m.QtdPedidos} pedidos)";
                    idx++;
                }

                chart.Series.Add(serie);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao calcular financeiro:\n\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AplicarTema()
        {
            BackColor = Cores.Fundo;

            headerPanel.BackColor = Cores.FundoHeader;
            tituloLabel.ForeColor = Cores.TextoPrimario;
            tituloLabel.Font      = Cores.FonteTitulo;
            subLabel.ForeColor    = Cores.TextoSecundario;
            subLabel.Font         = Cores.FonteSubtitulo;
            accentLine.BackColor  = Cores.Roxo;

            filterPanel.BackColor = Cores.FundoCard;
            lblDe.ForeColor       = Cores.TextoSecundario;
            lblDe.Font            = Cores.FonteLabel;
            lblAte.ForeColor      = Cores.TextoSecundario;
            lblAte.Font           = Cores.FonteLabel;
            Cores.AplicarTemaDatePicker(dtpInicio);
            Cores.AplicarTemaDatePicker(dtpFim);
            Cores.AplicarTemaBotao(btnCalcular, Cores.Roxo, Color.White);

            AplicarCardTema(cardVendido, lblVendido,  lblTotalVendido, Cores.Azul);
            AplicarCardTema(cardTaxas,   lblTaxas,    lblTotalTaxas,   Cores.Vermelho);
            AplicarCardTema(cardLucro,   lblLucroTit, lblLucro,        Cores.Verde);
            AplicarCardTema(cardPedidos, lblPedidos,  lblQtdPedidos,   Cores.Amarelo);

            chart.BackColor = Cores.FundoCard;
            chart.BorderlineColor = Cores.Borda;
            chart.Legends.Clear();
            chart.Titles.Clear();
            var titulo = chart.Titles.Add("Vendas por Marketplace");
            titulo.ForeColor = Cores.TextoSecundario;
            titulo.Font      = Cores.FonteLabel;
        }

        private void AplicarCardTema(Panel card, Label titulo, Label valor, Color cor)
        {
            card.BackColor   = Cores.FundoCard;
            titulo.ForeColor = Cores.TextoSecundario;
            titulo.Font      = new Font("Segoe UI", 9, FontStyle.Bold);
            valor.ForeColor  = cor;
            valor.Font       = new Font("Segoe UI", 22, FontStyle.Bold);
        }
    }
}
