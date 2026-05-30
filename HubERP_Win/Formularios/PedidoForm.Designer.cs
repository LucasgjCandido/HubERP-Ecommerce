namespace HubERP_Win.Formularios
{
    partial class PedidoForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo      = new System.Windows.Forms.Label();
            this.accentLine     = new System.Windows.Forms.Panel();
            this.lblNumero      = new System.Windows.Forms.Label();
            this.txtNumero      = new System.Windows.Forms.TextBox();
            this.lblCliente     = new System.Windows.Forms.Label();
            this.txtCliente     = new System.Windows.Forms.TextBox();
            this.lblProduto     = new System.Windows.Forms.Label();
            this.cmbProduto     = new System.Windows.Forms.ComboBox();
            this.lblValor       = new System.Windows.Forms.Label();
            this.txtValor       = new System.Windows.Forms.TextBox();
            this.lblMarketplace = new System.Windows.Forms.Label();
            this.cmbMarketplace = new System.Windows.Forms.ComboBox();
            this.lblStatus      = new System.Windows.Forms.Label();
            this.cmbStatus      = new System.Windows.Forms.ComboBox();
            this.lblData        = new System.Windows.Forms.Label();
            this.dtpData        = new System.Windows.Forms.DateTimePicker();
            this.btnSalvar      = new System.Windows.Forms.Button();
            this.btnCancelar    = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Text     = "Novo Pedido";
            this.lblTitulo.Location = new System.Drawing.Point(30, 20);
            this.lblTitulo.Size     = new System.Drawing.Size(440, 34);
            this.lblTitulo.Name     = "lblTitulo";

            // accentLine
            this.accentLine.Location = new System.Drawing.Point(30, 58);
            this.accentLine.Size     = new System.Drawing.Size(440, 2);
            this.accentLine.Name     = "accentLine";

            // Nº Pedido
            this.lblNumero.Text     = "Nº PEDIDO";
            this.lblNumero.Location = new System.Drawing.Point(30, 76);
            this.lblNumero.Size     = new System.Drawing.Size(200, 18);
            this.lblNumero.Name     = "lblNumero";

            this.txtNumero.Location = new System.Drawing.Point(30, 98);
            this.txtNumero.Size     = new System.Drawing.Size(200, 32);
            this.txtNumero.Name     = "txtNumero";

            // Cliente
            this.lblCliente.Text     = "CLIENTE";
            this.lblCliente.Location = new System.Drawing.Point(245, 76);
            this.lblCliente.Size     = new System.Drawing.Size(225, 18);
            this.lblCliente.Name     = "lblCliente";

            this.txtCliente.Location = new System.Drawing.Point(245, 98);
            this.txtCliente.Size     = new System.Drawing.Size(225, 32);
            this.txtCliente.Name     = "txtCliente";

            // Produto
            this.lblProduto.Text     = "PRODUTO";
            this.lblProduto.Location = new System.Drawing.Point(30, 148);
            this.lblProduto.Size     = new System.Drawing.Size(440, 18);
            this.lblProduto.Name     = "lblProduto";

            this.cmbProduto.Location              = new System.Drawing.Point(30, 170);
            this.cmbProduto.Size                  = new System.Drawing.Size(440, 32);
            this.cmbProduto.Name                  = "cmbProduto";
            this.cmbProduto.DropDownStyle         = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduto.SelectedIndexChanged += new System.EventHandler(this.cmbProduto_SelectedIndexChanged);

            // Valor
            this.lblValor.Text     = "VALOR (R$)";
            this.lblValor.Location = new System.Drawing.Point(30, 220);
            this.lblValor.Size     = new System.Drawing.Size(200, 18);
            this.lblValor.Name     = "lblValor";

            this.txtValor.Location = new System.Drawing.Point(30, 242);
            this.txtValor.Size     = new System.Drawing.Size(200, 32);
            this.txtValor.Text     = "0,00";
            this.txtValor.Name     = "txtValor";

            // Marketplace
            this.lblMarketplace.Text     = "MARKETPLACE";
            this.lblMarketplace.Location = new System.Drawing.Point(245, 220);
            this.lblMarketplace.Size     = new System.Drawing.Size(225, 18);
            this.lblMarketplace.Name     = "lblMarketplace";

            this.cmbMarketplace.Location      = new System.Drawing.Point(245, 242);
            this.cmbMarketplace.Size          = new System.Drawing.Size(225, 32);
            this.cmbMarketplace.Name          = "cmbMarketplace";
            this.cmbMarketplace.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Status
            this.lblStatus.Text     = "STATUS";
            this.lblStatus.Location = new System.Drawing.Point(30, 292);
            this.lblStatus.Size     = new System.Drawing.Size(200, 18);
            this.lblStatus.Name     = "lblStatus";

            this.cmbStatus.Location      = new System.Drawing.Point(30, 314);
            this.cmbStatus.Size          = new System.Drawing.Size(200, 32);
            this.cmbStatus.Name          = "cmbStatus";
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Data
            this.lblData.Text     = "DATA DO PEDIDO";
            this.lblData.Location = new System.Drawing.Point(245, 292);
            this.lblData.Size     = new System.Drawing.Size(225, 18);
            this.lblData.Name     = "lblData";

            this.dtpData.Location = new System.Drawing.Point(245, 314);
            this.dtpData.Size     = new System.Drawing.Size(225, 32);
            this.dtpData.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpData.Name     = "dtpData";

            // Botões
            this.btnSalvar.Text     = "SALVAR PEDIDO";
            this.btnSalvar.Location = new System.Drawing.Point(30, 374);
            this.btnSalvar.Size     = new System.Drawing.Size(200, 48);
            this.btnSalvar.Name     = "btnSalvar";
            this.btnSalvar.Click   += new System.EventHandler(this.btnSalvar_Click);

            this.btnCancelar.Text     = "CANCELAR";
            this.btnCancelar.Location = new System.Drawing.Point(245, 374);
            this.btnCancelar.Size     = new System.Drawing.Size(225, 48);
            this.btnCancelar.Name     = "btnCancelar";
            this.btnCancelar.Click   += new System.EventHandler(this.btnCancelar_Click);

            // PedidoForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(500, 442);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name                = "PedidoForm";
            this.Text                = "Hub ERP — Pedido";
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.accentLine);
            this.Controls.Add(this.lblNumero);
            this.Controls.Add(this.txtNumero);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.txtCliente);
            this.Controls.Add(this.lblProduto);
            this.Controls.Add(this.cmbProduto);
            this.Controls.Add(this.lblValor);
            this.Controls.Add(this.txtValor);
            this.Controls.Add(this.lblMarketplace);
            this.Controls.Add(this.cmbMarketplace);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.lblData);
            this.Controls.Add(this.dtpData);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnCancelar);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label          lblTitulo;
        private System.Windows.Forms.Panel          accentLine;
        private System.Windows.Forms.Label          lblNumero;
        private System.Windows.Forms.TextBox        txtNumero;
        private System.Windows.Forms.Label          lblCliente;
        private System.Windows.Forms.TextBox        txtCliente;
        private System.Windows.Forms.Label          lblProduto;
        private System.Windows.Forms.ComboBox       cmbProduto;
        private System.Windows.Forms.Label          lblValor;
        private System.Windows.Forms.TextBox        txtValor;
        private System.Windows.Forms.Label          lblMarketplace;
        private System.Windows.Forms.ComboBox       cmbMarketplace;
        private System.Windows.Forms.Label          lblStatus;
        private System.Windows.Forms.ComboBox       cmbStatus;
        private System.Windows.Forms.Label          lblData;
        private System.Windows.Forms.DateTimePicker dtpData;
        private System.Windows.Forms.Button         btnSalvar;
        private System.Windows.Forms.Button         btnCancelar;
    }
}
