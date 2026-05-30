namespace HubERP_Win.Controles
{
    partial class ProdutosUC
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
            this.filterPanel = new System.Windows.Forms.Panel();
            this.btnListar   = new System.Windows.Forms.Button();
            this.grid        = new System.Windows.Forms.DataGridView();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.totalLabel  = new System.Windows.Forms.Label();
            this.btnPanel    = new System.Windows.Forms.Panel();
            this.btnIncluir  = new System.Windows.Forms.Button();
            this.btnEditar   = new System.Windows.Forms.Button();
            this.btnExcluir  = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.filterPanel.SuspendLayout();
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

            this.tituloLabel.Text     = "Produtos";
            this.tituloLabel.Location = new System.Drawing.Point(30, 14);
            this.tituloLabel.Size     = new System.Drawing.Size(700, 40);
            this.tituloLabel.Name     = "tituloLabel";

            this.subLabel.Text     = "Cadastre produtos com custo, taxas e cálculo automático de preço final";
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
            this.filterPanel.Controls.Add(this.btnListar);

            this.btnListar.Text      = "  ATUALIZAR";
            this.btnListar.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnListar.Location  = new System.Drawing.Point(900, 12);
            this.btnListar.Size      = new System.Drawing.Size(160, 40);
            this.btnListar.Name      = "btnListar";
            this.btnListar.Click    += new System.EventHandler(this.btnListar_Click);

            // grid
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Name = "grid";

            // footerPanel
            this.footerPanel.Dock   = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Height = 62;
            this.footerPanel.Name   = "footerPanel";
            this.footerPanel.Controls.Add(this.totalLabel);
            this.footerPanel.Controls.Add(this.btnPanel);

            this.totalLabel.Text      = "  0 produto(s)";
            this.totalLabel.Location  = new System.Drawing.Point(20, 18);
            this.totalLabel.Size      = new System.Drawing.Size(400, 28);
            this.totalLabel.Name      = "totalLabel";
            this.totalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnPanel.Dock  = System.Windows.Forms.DockStyle.Right;
            this.btnPanel.Width = 420;
            this.btnPanel.Name  = "btnPanel";
            this.btnPanel.Controls.Add(this.btnEditar);
            this.btnPanel.Controls.Add(this.btnExcluir);
            this.btnPanel.Controls.Add(this.btnIncluir);

            this.btnEditar.Text     = "EDITAR";
            this.btnEditar.Location = new System.Drawing.Point(10, 11);
            this.btnEditar.Size     = new System.Drawing.Size(120, 40);
            this.btnEditar.Name     = "btnEditar";

            this.btnExcluir.Text     = "EXCLUIR";
            this.btnExcluir.Location = new System.Drawing.Point(140, 11);
            this.btnExcluir.Size     = new System.Drawing.Size(120, 40);
            this.btnExcluir.Name     = "btnExcluir";

            this.btnIncluir.Text     = "INCLUIR";
            this.btnIncluir.Location = new System.Drawing.Point(270, 11);
            this.btnIncluir.Size     = new System.Drawing.Size(130, 40);
            this.btnIncluir.Name     = "btnIncluir";

            // ProdutosUC
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "ProdutosUC";
            this.Size = new System.Drawing.Size(1300, 750);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.footerPanel);
            this.Controls.Add(this.filterPanel);
            this.Controls.Add(this.headerPanel);
            this.headerPanel.ResumeLayout(false);
            this.filterPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.footerPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel       headerPanel;
        private System.Windows.Forms.Label       tituloLabel;
        private System.Windows.Forms.Label       subLabel;
        private System.Windows.Forms.Panel       accentLine;
        private System.Windows.Forms.Panel       filterPanel;
        private System.Windows.Forms.Button      btnListar;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel       footerPanel;
        private System.Windows.Forms.Panel       btnPanel;
        private System.Windows.Forms.Label       totalLabel;
        private System.Windows.Forms.Button      btnIncluir;
        private System.Windows.Forms.Button      btnEditar;
        private System.Windows.Forms.Button      btnExcluir;
    }
}
