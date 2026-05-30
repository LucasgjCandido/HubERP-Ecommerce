using System.Windows.Forms.DataVisualization.Charting;

namespace HubERP_Win.Controles
{
    partial class FinanceiroUC
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var chartArea = new ChartArea("Default");
            var legend    = new Legend();

            this.headerPanel  = new System.Windows.Forms.Panel();
            this.tituloLabel  = new System.Windows.Forms.Label();
            this.subLabel     = new System.Windows.Forms.Label();
            this.accentLine   = new System.Windows.Forms.Panel();
            this.filterPanel  = new System.Windows.Forms.Panel();
            this.lblDe        = new System.Windows.Forms.Label();
            this.dtpInicio    = new System.Windows.Forms.DateTimePicker();
            this.lblAte       = new System.Windows.Forms.Label();
            this.dtpFim       = new System.Windows.Forms.DateTimePicker();
            this.btnCalcular  = new System.Windows.Forms.Button();
            this.cardsPanel   = new System.Windows.Forms.Panel();
            this.cardVendido  = new System.Windows.Forms.Panel();
            this.lblVendido   = new System.Windows.Forms.Label();
            this.lblTotalVendido = new System.Windows.Forms.Label();
            this.cardTaxas    = new System.Windows.Forms.Panel();
            this.lblTaxas     = new System.Windows.Forms.Label();
            this.lblTotalTaxas= new System.Windows.Forms.Label();
            this.cardLucro    = new System.Windows.Forms.Panel();
            this.lblLucroTit  = new System.Windows.Forms.Label();
            this.lblLucro     = new System.Windows.Forms.Label();
            this.cardPedidos  = new System.Windows.Forms.Panel();
            this.lblPedidos   = new System.Windows.Forms.Label();
            this.lblQtdPedidos= new System.Windows.Forms.Label();
            this.chart        = new Chart();
            this.headerPanel.SuspendLayout();
            this.filterPanel.SuspendLayout();
            this.cardsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.Dock   = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Height = 88;
            this.headerPanel.Name   = "headerPanel";
            this.headerPanel.Controls.Add(this.tituloLabel);
            this.headerPanel.Controls.Add(this.subLabel);
            this.headerPanel.Controls.Add(this.accentLine);

            this.tituloLabel.Text     = "Financeiro";
            this.tituloLabel.Location = new System.Drawing.Point(30, 14);
            this.tituloLabel.Size     = new System.Drawing.Size(700, 40);
            this.tituloLabel.Name     = "tituloLabel";

            this.subLabel.Text     = "Resumo financeiro por período com gráfico de vendas por marketplace";
            this.subLabel.Location = new System.Drawing.Point(33, 56);
            this.subLabel.Size     = new System.Drawing.Size(700, 18);
            this.subLabel.Name     = "subLabel";

            this.accentLine.Dock   = System.Windows.Forms.DockStyle.Bottom;
            this.accentLine.Height = 3;
            this.accentLine.Name   = "accentLine";

            // filterPanel
            this.filterPanel.Dock   = System.Windows.Forms.DockStyle.Top;
            this.filterPanel.Height = 62;
            this.filterPanel.Name   = "filterPanel";
            this.filterPanel.Controls.Add(this.lblDe);
            this.filterPanel.Controls.Add(this.dtpInicio);
            this.filterPanel.Controls.Add(this.lblAte);
            this.filterPanel.Controls.Add(this.dtpFim);
            this.filterPanel.Controls.Add(this.btnCalcular);

            this.lblDe.Text     = "De:";
            this.lblDe.Location = new System.Drawing.Point(20, 22);
            this.lblDe.Size     = new System.Drawing.Size(30, 22);
            this.lblDe.Name     = "lblDe";

            this.dtpInicio.Location = new System.Drawing.Point(55, 18);
            this.dtpInicio.Size     = new System.Drawing.Size(180, 28);
            this.dtpInicio.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpInicio.Name     = "dtpInicio";

            this.lblAte.Text     = "Até:";
            this.lblAte.Location = new System.Drawing.Point(250, 22);
            this.lblAte.Size     = new System.Drawing.Size(36, 22);
            this.lblAte.Name     = "lblAte";

            this.dtpFim.Location = new System.Drawing.Point(290, 18);
            this.dtpFim.Size     = new System.Drawing.Size(180, 28);
            this.dtpFim.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFim.Name     = "dtpFim";

            this.btnCalcular.Text     = "  CALCULAR";
            this.btnCalcular.Location = new System.Drawing.Point(490, 12);
            this.btnCalcular.Size     = new System.Drawing.Size(150, 40);
            this.btnCalcular.Name     = "btnCalcular";
            this.btnCalcular.Click   += new System.EventHandler(this.btnCalcular_Click);

            // cardsPanel
            this.cardsPanel.Dock   = System.Windows.Forms.DockStyle.Top;
            this.cardsPanel.Height = 130;
            this.cardsPanel.Name   = "cardsPanel";
            this.cardsPanel.Controls.Add(this.cardVendido);
            this.cardsPanel.Controls.Add(this.cardTaxas);
            this.cardsPanel.Controls.Add(this.cardLucro);
            this.cardsPanel.Controls.Add(this.cardPedidos);

            CriarCard(cardVendido, lblVendido, "TOTAL VENDIDO",  lblTotalVendido, "R$ 0,00", 10);
            CriarCard(cardTaxas,   lblTaxas,   "TOTAL TAXAS",   lblTotalTaxas,   "R$ 0,00", 245);
            CriarCard(cardLucro,   lblLucroTit,"LUCRO ESTIMADO", lblLucro,        "R$ 0,00", 480);
            CriarCard(cardPedidos, lblPedidos, "Nº PEDIDOS",    lblQtdPedidos,   "0",        715);

            // chart
            chartArea.Name = "Default";
            this.chart.ChartAreas.Add(chartArea);
            this.chart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart.Name = "chart";

            // FinanceiroUC
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "FinanceiroUC";
            this.Size = new System.Drawing.Size(1300, 750);
            this.Controls.Add(this.chart);
            this.Controls.Add(this.cardsPanel);
            this.Controls.Add(this.filterPanel);
            this.Controls.Add(this.headerPanel);
            this.headerPanel.ResumeLayout(false);
            this.filterPanel.ResumeLayout(false);
            this.cardsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.ResumeLayout(false);
        }

        private void CriarCard(System.Windows.Forms.Panel card, System.Windows.Forms.Label lblTitulo,
            string titulo, System.Windows.Forms.Label lblValor, string valorInicial, int x)
        {
            card.Location = new System.Drawing.Point(x, 10);
            card.Size     = new System.Drawing.Size(225, 110);
            card.Name     = card.Name;

            lblTitulo.Text     = titulo;
            lblTitulo.Location = new System.Drawing.Point(15, 14);
            lblTitulo.Size     = new System.Drawing.Size(200, 20);
            lblTitulo.Name     = lblTitulo.Name;

            lblValor.Text     = valorInicial;
            lblValor.Location = new System.Drawing.Point(10, 38);
            lblValor.Size     = new System.Drawing.Size(210, 60);
            lblValor.AutoSize = false;
            lblValor.Name     = lblValor.Name;

            card.Controls.Add(lblTitulo);
            card.Controls.Add(lblValor);
        }

        private System.Windows.Forms.Panel          headerPanel;
        private System.Windows.Forms.Label          tituloLabel;
        private System.Windows.Forms.Label          subLabel;
        private System.Windows.Forms.Panel          accentLine;
        private System.Windows.Forms.Panel          filterPanel;
        private System.Windows.Forms.Label          lblDe;
        private System.Windows.Forms.DateTimePicker dtpInicio;
        private System.Windows.Forms.Label          lblAte;
        private System.Windows.Forms.DateTimePicker dtpFim;
        private System.Windows.Forms.Button         btnCalcular;
        private System.Windows.Forms.Panel          cardsPanel;
        private System.Windows.Forms.Panel          cardVendido;
        private System.Windows.Forms.Label          lblVendido;
        private System.Windows.Forms.Label          lblTotalVendido;
        private System.Windows.Forms.Panel          cardTaxas;
        private System.Windows.Forms.Label          lblTaxas;
        private System.Windows.Forms.Label          lblTotalTaxas;
        private System.Windows.Forms.Panel          cardLucro;
        private System.Windows.Forms.Label          lblLucroTit;
        private System.Windows.Forms.Label          lblLucro;
        private System.Windows.Forms.Panel          cardPedidos;
        private System.Windows.Forms.Label          lblPedidos;
        private System.Windows.Forms.Label          lblQtdPedidos;
        private Chart                               chart;
    }
}
