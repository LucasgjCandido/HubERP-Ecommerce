namespace HubERP_Win.Formularios
{
    partial class ProdutoForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo          = new System.Windows.Forms.Label();
            this.accentLine         = new System.Windows.Forms.Panel();
            this.lblNome            = new System.Windows.Forms.Label();
            this.txtNome            = new System.Windows.Forms.TextBox();
            this.lblCusto           = new System.Windows.Forms.Label();
            this.txtCusto           = new System.Windows.Forms.TextBox();
            this.lblTaxaMkt         = new System.Windows.Forms.Label();
            this.txtTaxaMarketplace = new System.Windows.Forms.TextBox();
            this.lblTaxaFrete       = new System.Windows.Forms.Label();
            this.txtTaxaFrete       = new System.Windows.Forms.TextBox();
            this.lblMargemLbl       = new System.Windows.Forms.Label();
            this.txtMargem          = new System.Windows.Forms.TextBox();
            this.cardPreco          = new System.Windows.Forms.Panel();
            this.lblPrecoLabel      = new System.Windows.Forms.Label();
            this.lblPrecoFinal      = new System.Windows.Forms.Label();
            this.btnSalvar          = new System.Windows.Forms.Button();
            this.btnCancelar        = new System.Windows.Forms.Button();
            this.cardPreco.SuspendLayout();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Text      = "Cadastrar Produto";
            this.lblTitulo.Location  = new System.Drawing.Point(30, 22);
            this.lblTitulo.Size      = new System.Drawing.Size(440, 34);
            this.lblTitulo.Name      = "lblTitulo";

            // accentLine
            this.accentLine.Location = new System.Drawing.Point(30, 60);
            this.accentLine.Size     = new System.Drawing.Size(440, 2);
            this.accentLine.Name     = "accentLine";

            // Nome
            this.lblNome.Text     = "NOME DO PRODUTO";
            this.lblNome.Location = new System.Drawing.Point(30, 80);
            this.lblNome.Size     = new System.Drawing.Size(440, 18);
            this.lblNome.Name     = "lblNome";

            this.txtNome.Location = new System.Drawing.Point(30, 102);
            this.txtNome.Size     = new System.Drawing.Size(440, 32);
            this.txtNome.Name     = "txtNome";

            // Custo
            this.lblCusto.Text     = "CUSTO (R$)";
            this.lblCusto.Location = new System.Drawing.Point(30, 150);
            this.lblCusto.Size     = new System.Drawing.Size(200, 18);
            this.lblCusto.Name     = "lblCusto";

            this.txtCusto.Location = new System.Drawing.Point(30, 172);
            this.txtCusto.Size     = new System.Drawing.Size(200, 32);
            this.txtCusto.Text     = "0,00";
            this.txtCusto.Name     = "txtCusto";

            // Taxa Marketplace
            this.lblTaxaMkt.Text     = "TAXA MARKETPLACE (%)";
            this.lblTaxaMkt.Location = new System.Drawing.Point(245, 150);
            this.lblTaxaMkt.Size     = new System.Drawing.Size(225, 18);
            this.lblTaxaMkt.Name     = "lblTaxaMkt";

            this.txtTaxaMarketplace.Location = new System.Drawing.Point(245, 172);
            this.txtTaxaMarketplace.Size     = new System.Drawing.Size(225, 32);
            this.txtTaxaMarketplace.Text     = "0,00";
            this.txtTaxaMarketplace.Name     = "txtTaxaMarketplace";

            // Taxa Frete
            this.lblTaxaFrete.Text     = "TAXA FRETE (%)";
            this.lblTaxaFrete.Location = new System.Drawing.Point(30, 222);
            this.lblTaxaFrete.Size     = new System.Drawing.Size(200, 18);
            this.lblTaxaFrete.Name     = "lblTaxaFrete";

            this.txtTaxaFrete.Location = new System.Drawing.Point(30, 244);
            this.txtTaxaFrete.Size     = new System.Drawing.Size(200, 32);
            this.txtTaxaFrete.Text     = "0,00";
            this.txtTaxaFrete.Name     = "txtTaxaFrete";

            // Margem
            this.lblMargemLbl.Text     = "MARGEM DESEJADA (%)";
            this.lblMargemLbl.Location = new System.Drawing.Point(245, 222);
            this.lblMargemLbl.Size     = new System.Drawing.Size(225, 18);
            this.lblMargemLbl.Name     = "lblMargemLbl";

            this.txtMargem.Location = new System.Drawing.Point(245, 244);
            this.txtMargem.Size     = new System.Drawing.Size(225, 32);
            this.txtMargem.Text     = "0,00";
            this.txtMargem.Name     = "txtMargem";

            // cardPreco
            this.cardPreco.Location = new System.Drawing.Point(30, 298);
            this.cardPreco.Size     = new System.Drawing.Size(440, 100);
            this.cardPreco.Name     = "cardPreco";
            this.cardPreco.Controls.Add(this.lblPrecoLabel);
            this.cardPreco.Controls.Add(this.lblPrecoFinal);

            this.lblPrecoLabel.Text     = "PREÇO FINAL CALCULADO";
            this.lblPrecoLabel.Location = new System.Drawing.Point(20, 14);
            this.lblPrecoLabel.Size     = new System.Drawing.Size(400, 18);
            this.lblPrecoLabel.Name     = "lblPrecoLabel";

            this.lblPrecoFinal.Text      = "R$ 0,00";
            this.lblPrecoFinal.Location  = new System.Drawing.Point(14, 36);
            this.lblPrecoFinal.Size      = new System.Drawing.Size(410, 54);
            this.lblPrecoFinal.Name      = "lblPrecoFinal";
            this.lblPrecoFinal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Botões
            this.btnSalvar.Text     = "SALVAR";
            this.btnSalvar.Location = new System.Drawing.Point(30, 420);
            this.btnSalvar.Size     = new System.Drawing.Size(200, 48);
            this.btnSalvar.Name     = "btnSalvar";
            this.btnSalvar.Click   += new System.EventHandler(this.btnSalvar_Click);

            this.btnCancelar.Text     = "CANCELAR";
            this.btnCancelar.Location = new System.Drawing.Point(245, 420);
            this.btnCancelar.Size     = new System.Drawing.Size(225, 48);
            this.btnCancelar.Name     = "btnCancelar";
            this.btnCancelar.Click   += new System.EventHandler(this.btnCancelar_Click);

            // ProdutoForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(500, 490);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name                = "ProdutoForm";
            this.Text                = "Hub ERP — Produto";
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.accentLine);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblCusto);
            this.Controls.Add(this.txtCusto);
            this.Controls.Add(this.lblTaxaMkt);
            this.Controls.Add(this.txtTaxaMarketplace);
            this.Controls.Add(this.lblTaxaFrete);
            this.Controls.Add(this.txtTaxaFrete);
            this.Controls.Add(this.lblMargemLbl);
            this.Controls.Add(this.txtMargem);
            this.Controls.Add(this.cardPreco);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnCancelar);
            this.cardPreco.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label   lblTitulo;
        private System.Windows.Forms.Panel   accentLine;
        private System.Windows.Forms.Label   lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label   lblCusto;
        private System.Windows.Forms.TextBox txtCusto;
        private System.Windows.Forms.Label   lblTaxaMkt;
        private System.Windows.Forms.TextBox txtTaxaMarketplace;
        private System.Windows.Forms.Label   lblTaxaFrete;
        private System.Windows.Forms.TextBox txtTaxaFrete;
        private System.Windows.Forms.Label   lblMargemLbl;
        private System.Windows.Forms.TextBox txtMargem;
        private System.Windows.Forms.Panel   cardPreco;
        private System.Windows.Forms.Label   lblPrecoLabel;
        private System.Windows.Forms.Label   lblPrecoFinal;
        private System.Windows.Forms.Button  btnSalvar;
        private System.Windows.Forms.Button  btnCancelar;
    }
}
