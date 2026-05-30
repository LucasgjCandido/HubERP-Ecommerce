namespace HubERP_Win.Controles
{
    partial class PedidosUC
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.headerPanel        = new System.Windows.Forms.Panel();
            this.tituloLabel        = new System.Windows.Forms.Label();
            this.subLabel           = new System.Windows.Forms.Label();
            this.accentLine         = new System.Windows.Forms.Panel();
            this.filterPanel        = new System.Windows.Forms.Panel();
            this.btnListar          = new System.Windows.Forms.Button();
            this.btnSalvarStatus    = new System.Windows.Forms.Button();
            this.btnSincronizarML   = new System.Windows.Forms.Button();
            this.btnConfigurarML    = new System.Windows.Forms.Button();
            this.btnRelatorio       = new System.Windows.Forms.Button();
            this.grid               = new System.Windows.Forms.DataGridView();
            this.footerPanel        = new System.Windows.Forms.Panel();
            this.totalLabel         = new System.Windows.Forms.Label();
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

            this.tituloLabel.Text     = "Pedidos";
            this.tituloLabel.Location = new System.Drawing.Point(30, 14);
            this.tituloLabel.Size     = new System.Drawing.Size(700, 40);
            this.tituloLabel.Name     = "tituloLabel";

            this.subLabel.Text     = "Pedidos sincronizados dos marketplaces — atualize o status de cada um";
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
            this.filterPanel.Controls.Add(this.btnRelatorio);
            this.filterPanel.Controls.Add(this.btnConfigurarML);
            this.filterPanel.Controls.Add(this.btnSincronizarML);
            this.filterPanel.Controls.Add(this.btnSalvarStatus);
            this.filterPanel.Controls.Add(this.btnListar);

            this.btnListar.Text     = "  ATUALIZAR";
            this.btnListar.Anchor   = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnListar.Location = new System.Drawing.Point(1080, 12);
            this.btnListar.Size     = new System.Drawing.Size(140, 40);
            this.btnListar.Name     = "btnListar";
            this.btnListar.Click   += new System.EventHandler(this.btnListar_Click);

            this.btnSalvarStatus.Text     = "  SALVAR STATUS";
            this.btnSalvarStatus.Anchor   = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSalvarStatus.Location = new System.Drawing.Point(928, 12);
            this.btnSalvarStatus.Size     = new System.Drawing.Size(144, 40);
            this.btnSalvarStatus.Name     = "btnSalvarStatus";
            this.btnSalvarStatus.Click   += new System.EventHandler(this.btnSalvarStatus_Click);

            this.btnSincronizarML.Text     = "  SINCRONIZAR ML";
            this.btnSincronizarML.Anchor   = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSincronizarML.Location = new System.Drawing.Point(762, 12);
            this.btnSincronizarML.Size     = new System.Drawing.Size(158, 40);
            this.btnSincronizarML.Name     = "btnSincronizarML";
            this.btnSincronizarML.Click   += new System.EventHandler(this.btnSincronizarML_Click);

            this.btnRelatorio.Text     = "  RELATÓRIO SEMANAL";
            this.btnRelatorio.Anchor   = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnRelatorio.Location = new System.Drawing.Point(12, 12);
            this.btnRelatorio.Size     = new System.Drawing.Size(180, 40);
            this.btnRelatorio.Name     = "btnRelatorio";
            this.btnRelatorio.Click   += new System.EventHandler(this.btnRelatorio_Click);

            this.btnConfigurarML.Text     = "  CONFIGURAR ML";
            this.btnConfigurarML.Anchor   = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnConfigurarML.Location = new System.Drawing.Point(596, 12);
            this.btnConfigurarML.Size     = new System.Drawing.Size(158, 40);
            this.btnConfigurarML.Name     = "btnConfigurarML";
            this.btnConfigurarML.Click   += new System.EventHandler(this.btnConfigurarML_Click);

            // grid
            this.grid.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.grid.Name     = "grid";
            this.grid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;

            // footerPanel
            this.footerPanel.Dock   = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Height = 48;
            this.footerPanel.Name   = "footerPanel";
            this.footerPanel.Controls.Add(this.totalLabel);

            this.totalLabel.Text      = "  0 pedido(s)";
            this.totalLabel.Location  = new System.Drawing.Point(20, 12);
            this.totalLabel.Size      = new System.Drawing.Size(800, 24);
            this.totalLabel.Name      = "totalLabel";
            this.totalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // PedidosUC
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "PedidosUC";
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

        private System.Windows.Forms.Panel        headerPanel;
        private System.Windows.Forms.Label        tituloLabel;
        private System.Windows.Forms.Label        subLabel;
        private System.Windows.Forms.Panel        accentLine;
        private System.Windows.Forms.Panel        filterPanel;
        private System.Windows.Forms.Button       btnListar;
        private System.Windows.Forms.Button       btnSalvarStatus;
        private System.Windows.Forms.Button       btnSincronizarML;
        private System.Windows.Forms.Button       btnConfigurarML;
        private System.Windows.Forms.Button       btnRelatorio;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel        footerPanel;
        private System.Windows.Forms.Label        totalLabel;
    }
}
