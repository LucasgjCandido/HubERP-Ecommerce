namespace HubERP_Win.Formularios
{
    partial class MLConfigForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo      = new System.Windows.Forms.Label();
            this.accentLine     = new System.Windows.Forms.Panel();
            this.lblInfo        = new System.Windows.Forms.Label();
            this.lblClientId    = new System.Windows.Forms.Label();
            this.txtClientId    = new System.Windows.Forms.TextBox();
            this.lblClientSecret = new System.Windows.Forms.Label();
            this.txtClientSecret = new System.Windows.Forms.TextBox();
            this.lblStatusTit   = new System.Windows.Forms.Label();
            this.lblStatus      = new System.Windows.Forms.Label();
            this.btnAutorizar   = new System.Windows.Forms.Button();
            this.btnFechar      = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Text     = "Integração — Mercado Livre";
            this.lblTitulo.Location = new System.Drawing.Point(24, 20);
            this.lblTitulo.Size     = new System.Drawing.Size(430, 32);
            this.lblTitulo.Name     = "lblTitulo";

            // accentLine
            this.accentLine.Location = new System.Drawing.Point(24, 56);
            this.accentLine.Size     = new System.Drawing.Size(430, 3);
            this.accentLine.Name     = "accentLine";

            // lblInfo
            this.lblInfo.Text =
                "1. Acesse developers.mercadolibre.com.br e crie um App.\r\n" +
                "2. Em Redirect URIs, adicione: https://www.mercadolivre.com.br\r\n" +
                "3. Cole o Client ID e Client Secret abaixo e clique em Autorizar.";
            this.lblInfo.Location  = new System.Drawing.Point(24, 72);
            this.lblInfo.Size      = new System.Drawing.Size(430, 72);
            this.lblInfo.Name      = "lblInfo";
            this.lblInfo.AutoSize  = false;

            // lblClientId
            this.lblClientId.Text     = "Client ID";
            this.lblClientId.Location = new System.Drawing.Point(24, 158);
            this.lblClientId.Size     = new System.Drawing.Size(200, 18);
            this.lblClientId.Name     = "lblClientId";

            // txtClientId
            this.txtClientId.Location = new System.Drawing.Point(24, 178);
            this.txtClientId.Size     = new System.Drawing.Size(430, 28);
            this.txtClientId.Name     = "txtClientId";

            // lblClientSecret
            this.lblClientSecret.Text     = "Client Secret";
            this.lblClientSecret.Location = new System.Drawing.Point(24, 222);
            this.lblClientSecret.Size     = new System.Drawing.Size(200, 18);
            this.lblClientSecret.Name     = "lblClientSecret";

            // txtClientSecret
            this.txtClientSecret.Location     = new System.Drawing.Point(24, 242);
            this.txtClientSecret.Size         = new System.Drawing.Size(430, 28);
            this.txtClientSecret.Name         = "txtClientSecret";
            this.txtClientSecret.PasswordChar = '*';

            // lblStatusTit
            this.lblStatusTit.Text     = "Status da autorização";
            this.lblStatusTit.Location = new System.Drawing.Point(24, 290);
            this.lblStatusTit.Size     = new System.Drawing.Size(200, 18);
            this.lblStatusTit.Name     = "lblStatusTit";

            // lblStatus
            this.lblStatus.Text     = "Não autorizado";
            this.lblStatus.Location = new System.Drawing.Point(24, 310);
            this.lblStatus.Size     = new System.Drawing.Size(430, 24);
            this.lblStatus.Name     = "lblStatus";

            // btnAutorizar
            this.btnAutorizar.Text     = "  AUTORIZAR";
            this.btnAutorizar.Location = new System.Drawing.Point(24, 356);
            this.btnAutorizar.Size     = new System.Drawing.Size(200, 42);
            this.btnAutorizar.Name     = "btnAutorizar";
            this.btnAutorizar.Click   += new System.EventHandler(this.btnAutorizar_Click);

            // btnFechar
            this.btnFechar.Text     = "  FECHAR";
            this.btnFechar.Location = new System.Drawing.Point(254, 356);
            this.btnFechar.Size     = new System.Drawing.Size(200, 42);
            this.btnFechar.Name     = "btnFechar";
            this.btnFechar.Click   += new System.EventHandler(this.btnFechar_Click);

            // MLConfigForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(482, 424);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.Name                = "MLConfigForm";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "Configurar Mercado Livre";
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.accentLine);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblClientId);
            this.Controls.Add(this.txtClientId);
            this.Controls.Add(this.lblClientSecret);
            this.Controls.Add(this.txtClientSecret);
            this.Controls.Add(this.lblStatusTit);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnAutorizar);
            this.Controls.Add(this.btnFechar);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label   lblTitulo;
        private System.Windows.Forms.Panel   accentLine;
        private System.Windows.Forms.Label   lblInfo;
        private System.Windows.Forms.Label   lblClientId;
        private System.Windows.Forms.TextBox txtClientId;
        private System.Windows.Forms.Label   lblClientSecret;
        private System.Windows.Forms.TextBox txtClientSecret;
        private System.Windows.Forms.Label   lblStatusTit;
        private System.Windows.Forms.Label   lblStatus;
        private System.Windows.Forms.Button  btnAutorizar;
        private System.Windows.Forms.Button  btnFechar;
    }
}
