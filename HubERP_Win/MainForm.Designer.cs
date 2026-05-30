namespace HubERP_Win
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.sidebarPanel    = new System.Windows.Forms.Panel();
            this.logoLabel       = new System.Windows.Forms.Label();
            this.logoSubLabel    = new System.Windows.Forms.Label();
            this.separadorPanel  = new System.Windows.Forms.Panel();
            this.navProdutosBtn  = new System.Windows.Forms.Button();
            this.navPedidosBtn   = new System.Windows.Forms.Button();
            this.navVendasBtn    = new System.Windows.Forms.Button();
            this.navFinanceiroBtn= new System.Windows.Forms.Button();
            this.versaoLabel     = new System.Windows.Forms.Label();
            this.contentPanel    = new System.Windows.Forms.Panel();
            this.sidebarPanel.SuspendLayout();
            this.SuspendLayout();

            // ── sidebarPanel ──────────────────────────────────
            this.sidebarPanel.Dock  = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.Width = 220;
            this.sidebarPanel.Name  = "sidebarPanel";
            this.sidebarPanel.Controls.Add(this.logoLabel);
            this.sidebarPanel.Controls.Add(this.logoSubLabel);
            this.sidebarPanel.Controls.Add(this.separadorPanel);
            this.sidebarPanel.Controls.Add(this.navProdutosBtn);
            this.sidebarPanel.Controls.Add(this.navPedidosBtn);
            this.sidebarPanel.Controls.Add(this.navVendasBtn);
            this.sidebarPanel.Controls.Add(this.navFinanceiroBtn);
            this.sidebarPanel.Controls.Add(this.versaoLabel);

            // logoLabel
            this.logoLabel.Text      = "  HUB ERP";
            this.logoLabel.Location  = new System.Drawing.Point(0, 20);
            this.logoLabel.Size      = new System.Drawing.Size(220, 36);
            this.logoLabel.Name      = "logoLabel";

            // logoSubLabel
            this.logoSubLabel.Text     = "  Sistema de Ecommerce";
            this.logoSubLabel.Location = new System.Drawing.Point(0, 58);
            this.logoSubLabel.Size     = new System.Drawing.Size(220, 18);
            this.logoSubLabel.Name     = "logoSubLabel";

            // separadorPanel
            this.separadorPanel.Location = new System.Drawing.Point(20, 86);
            this.separadorPanel.Size     = new System.Drawing.Size(180, 2);
            this.separadorPanel.Name     = "separadorPanel";

            // navProdutosBtn
            this.navProdutosBtn.Text      = "  PRODUTOS";
            this.navProdutosBtn.Location  = new System.Drawing.Point(0, 104);
            this.navProdutosBtn.Size      = new System.Drawing.Size(220, 50);
            this.navProdutosBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.navProdutosBtn.Name      = "navProdutosBtn";
            this.navProdutosBtn.Click    += new System.EventHandler(this.navProdutosBtn_Click);

            // navPedidosBtn
            this.navPedidosBtn.Text      = "  PEDIDOS";
            this.navPedidosBtn.Location  = new System.Drawing.Point(0, 154);
            this.navPedidosBtn.Size      = new System.Drawing.Size(220, 50);
            this.navPedidosBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.navPedidosBtn.Name      = "navPedidosBtn";
            this.navPedidosBtn.Click    += new System.EventHandler(this.navPedidosBtn_Click);

            // navVendasBtn
            this.navVendasBtn.Text      = "  VENDAS";
            this.navVendasBtn.Location  = new System.Drawing.Point(0, 204);
            this.navVendasBtn.Size      = new System.Drawing.Size(220, 50);
            this.navVendasBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.navVendasBtn.Name      = "navVendasBtn";
            this.navVendasBtn.Click    += new System.EventHandler(this.navVendasBtn_Click);

            // navFinanceiroBtn
            this.navFinanceiroBtn.Text      = "  FINANCEIRO";
            this.navFinanceiroBtn.Location  = new System.Drawing.Point(0, 254);
            this.navFinanceiroBtn.Size      = new System.Drawing.Size(220, 50);
            this.navFinanceiroBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.navFinanceiroBtn.Name      = "navFinanceiroBtn";
            this.navFinanceiroBtn.Click    += new System.EventHandler(this.navFinanceiroBtn_Click);

            // versaoLabel
            this.versaoLabel.Text      = "  v1.0.0";
            this.versaoLabel.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.versaoLabel.Height    = 36;
            this.versaoLabel.Name      = "versaoLabel";
            this.versaoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ── contentPanel ──────────────────────────────────
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Name = "contentPanel";

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(1280, 780);
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MinimumSize         = new System.Drawing.Size(1000, 620);
            this.Name                = "MainForm";
            this.Text                = "Hub ERP Ecommerce";
            this.FormClosing        += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.sidebarPanel);
            this.sidebarPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel  sidebarPanel;
        private System.Windows.Forms.Label  logoLabel;
        private System.Windows.Forms.Label  logoSubLabel;
        private System.Windows.Forms.Panel  separadorPanel;
        private System.Windows.Forms.Button navProdutosBtn;
        private System.Windows.Forms.Button navPedidosBtn;
        private System.Windows.Forms.Button navVendasBtn;
        private System.Windows.Forms.Button navFinanceiroBtn;
        private System.Windows.Forms.Label  versaoLabel;
        private System.Windows.Forms.Panel  contentPanel;
    }
}
