namespace HubERP_Win.Controles
{
    partial class VendasUC
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.headerPanel = new System.Windows.Forms.Panel();
            this.tituloLabel = new System.Windows.Forms.Label();
            this.subLabel    = new System.Windows.Forms.Label();
            this.accentLine  = new System.Windows.Forms.Panel();
            this.cardsPanel  = new System.Windows.Forms.Panel();
            this.grid        = new System.Windows.Forms.DataGridView();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.totalLabel  = new System.Windows.Forms.Label();
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.Dock   = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Height = 88;
            this.headerPanel.Name   = "headerPanel";
            this.headerPanel.Controls.Add(this.tituloLabel);
            this.headerPanel.Controls.Add(this.subLabel);
            this.headerPanel.Controls.Add(this.accentLine);

            this.tituloLabel.Text     = "Vendas por Marketplace";
            this.tituloLabel.Location = new System.Drawing.Point(30, 14);
            this.tituloLabel.Size     = new System.Drawing.Size(700, 40);
            this.tituloLabel.Name     = "tituloLabel";

            this.subLabel.Text     = "Clique em um marketplace para filtrar os pedidos";
            this.subLabel.Location = new System.Drawing.Point(33, 56);
            this.subLabel.Size     = new System.Drawing.Size(700, 18);
            this.subLabel.Name     = "subLabel";

            this.accentLine.Dock   = System.Windows.Forms.DockStyle.Bottom;
            this.accentLine.Height = 3;
            this.accentLine.Name   = "accentLine";

            // cardsPanel
            this.cardsPanel.Dock   = System.Windows.Forms.DockStyle.Top;
            this.cardsPanel.Height = 96;
            this.cardsPanel.Name   = "cardsPanel";

            // grid
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Name = "grid";

            // footerPanel
            this.footerPanel.Dock   = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Height = 48;
            this.footerPanel.Name   = "footerPanel";
            this.footerPanel.Controls.Add(this.totalLabel);

            this.totalLabel.Text      = "  0 pedido(s)";
            this.totalLabel.Location  = new System.Drawing.Point(20, 12);
            this.totalLabel.Size      = new System.Drawing.Size(700, 24);
            this.totalLabel.Name      = "totalLabel";
            this.totalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // VendasUC
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "VendasUC";
            this.Size = new System.Drawing.Size(1300, 750);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.footerPanel);
            this.Controls.Add(this.cardsPanel);
            this.Controls.Add(this.headerPanel);
            this.headerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.footerPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel       headerPanel;
        private System.Windows.Forms.Label       tituloLabel;
        private System.Windows.Forms.Label       subLabel;
        private System.Windows.Forms.Panel       accentLine;
        private System.Windows.Forms.Panel       cardsPanel;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel       footerPanel;
        private System.Windows.Forms.Label       totalLabel;
    }
}
