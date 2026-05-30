namespace HubERP_Win.Formularios
{
    partial class MLAuthForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.browser = new System.Windows.Forms.WebBrowser();
            this.SuspendLayout();

            this.browser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.browser.Name = "browser";
            this.browser.ScriptErrorsSuppressed = true;
            this.browser.Navigating += new System.Windows.Forms.WebBrowserNavigatingEventHandler(this.browser_Navigating);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(900, 650);
            this.Name                = "MLAuthForm";
            this.Text                = "Autorizar Mercado Livre";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load               += new System.EventHandler(this.MLAuthForm_Load);
            this.Controls.Add(this.browser);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.WebBrowser browser;
    }
}
