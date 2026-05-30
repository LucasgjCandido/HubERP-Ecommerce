namespace HubERP_Win
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.logoLabel    = new System.Windows.Forms.Label();
            this.taglineLabel = new System.Windows.Forms.Label();
            this.accentBar    = new System.Windows.Forms.Panel();
            this.cardPanel    = new System.Windows.Forms.Panel();
            this.loginLabel   = new System.Windows.Forms.Label();
            this.txtLogin     = new System.Windows.Forms.TextBox();
            this.senhaLabel   = new System.Windows.Forms.Label();
            this.txtSenha     = new System.Windows.Forms.TextBox();
            this.btnEntrar    = new System.Windows.Forms.Button();
            this.lblErro      = new System.Windows.Forms.Label();
            this.versaoLabel  = new System.Windows.Forms.Label();
            this.cardPanel.SuspendLayout();
            this.SuspendLayout();

            // logoLabel
            this.logoLabel.Text      = "HUB ERP";
            this.logoLabel.Location  = new System.Drawing.Point(0, 52);
            this.logoLabel.Size      = new System.Drawing.Size(480, 50);
            this.logoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.logoLabel.Name      = "logoLabel";

            // taglineLabel
            this.taglineLabel.Text      = "Sistema de Gestão Ecommerce";
            this.taglineLabel.Location  = new System.Drawing.Point(0, 103);
            this.taglineLabel.Size      = new System.Drawing.Size(480, 22);
            this.taglineLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.taglineLabel.Name      = "taglineLabel";

            // accentBar
            this.accentBar.Location = new System.Drawing.Point(200, 140);
            this.accentBar.Size     = new System.Drawing.Size(80, 3);
            this.accentBar.Name     = "accentBar";

            // cardPanel
            this.cardPanel.Location = new System.Drawing.Point(40, 162);
            this.cardPanel.Size     = new System.Drawing.Size(400, 330);
            this.cardPanel.Name     = "cardPanel";
            this.cardPanel.Controls.Add(this.loginLabel);
            this.cardPanel.Controls.Add(this.txtLogin);
            this.cardPanel.Controls.Add(this.senhaLabel);
            this.cardPanel.Controls.Add(this.txtSenha);
            this.cardPanel.Controls.Add(this.btnEntrar);
            this.cardPanel.Controls.Add(this.lblErro);

            // loginLabel
            this.loginLabel.Text     = "USUÁRIO";
            this.loginLabel.Location = new System.Drawing.Point(30, 36);
            this.loginLabel.Size     = new System.Drawing.Size(340, 18);
            this.loginLabel.Name     = "loginLabel";

            // txtLogin
            this.txtLogin.Location = new System.Drawing.Point(30, 58);
            this.txtLogin.Size     = new System.Drawing.Size(340, 38);
            this.txtLogin.Name     = "txtLogin";
            this.txtLogin.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_KeyDown);

            // senhaLabel
            this.senhaLabel.Text     = "SENHA";
            this.senhaLabel.Location = new System.Drawing.Point(30, 120);
            this.senhaLabel.Size     = new System.Drawing.Size(340, 18);
            this.senhaLabel.Name     = "senhaLabel";

            // txtSenha
            this.txtSenha.Location     = new System.Drawing.Point(30, 142);
            this.txtSenha.Size         = new System.Drawing.Size(340, 38);
            this.txtSenha.PasswordChar = '●';
            this.txtSenha.Name         = "txtSenha";
            this.txtSenha.KeyDown     += new System.Windows.Forms.KeyEventHandler(this.txt_KeyDown);

            // btnEntrar
            this.btnEntrar.Text     = "ENTRAR";
            this.btnEntrar.Location = new System.Drawing.Point(30, 210);
            this.btnEntrar.Size     = new System.Drawing.Size(340, 48);
            this.btnEntrar.Name     = "btnEntrar";
            this.btnEntrar.Click   += new System.EventHandler(this.btnEntrar_Click);

            // lblErro
            this.lblErro.Text      = "";
            this.lblErro.Location  = new System.Drawing.Point(10, 272);
            this.lblErro.Size      = new System.Drawing.Size(380, 40);
            this.lblErro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblErro.Name      = "lblErro";
            this.lblErro.Visible   = false;

            // versaoLabel
            this.versaoLabel.Text      = "v1.0.0  ·  2026";
            this.versaoLabel.Location  = new System.Drawing.Point(0, 518);
            this.versaoLabel.Size      = new System.Drawing.Size(480, 24);
            this.versaoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.versaoLabel.Name      = "versaoLabel";

            // LoginForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(480, 560);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name                = "LoginForm";
            this.Text                = "Hub ERP Ecommerce — Login";
            this.Controls.Add(this.logoLabel);
            this.Controls.Add(this.taglineLabel);
            this.Controls.Add(this.accentBar);
            this.Controls.Add(this.cardPanel);
            this.Controls.Add(this.versaoLabel);
            this.cardPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label   logoLabel;
        private System.Windows.Forms.Label   taglineLabel;
        private System.Windows.Forms.Panel   accentBar;
        private System.Windows.Forms.Panel   cardPanel;
        private System.Windows.Forms.Label   loginLabel;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label   senhaLabel;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.Button  btnEntrar;
        private System.Windows.Forms.Label   lblErro;
        private System.Windows.Forms.Label   versaoLabel;
    }
}
