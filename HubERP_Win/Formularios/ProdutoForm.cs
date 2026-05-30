using HubERP_Negocio.DAO;
using HubERP_Negocio.Mapeamento;
using HubERP_Win.Tema;
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace HubERP_Win.Formularios
{
    public partial class ProdutoForm : Form
    {
        private readonly Produto _produto;

        public ProdutoForm(Produto produto = null)
        {
            InitializeComponent();
            AplicarTema();

            _produto = produto ?? new Produto();

            if (produto != null) PreencherCampos();

            txtCusto.TextChanged           += (s, e) => RecalcularPreco();
            txtTaxaMarketplace.TextChanged += (s, e) => RecalcularPreco();
            txtTaxaFrete.TextChanged       += (s, e) => RecalcularPreco();
            txtMargem.TextChanged          += (s, e) => RecalcularPreco();
        }

        private void PreencherCampos()
        {
            txtNome.Text            = _produto.Nome;
            txtCusto.Text           = _produto.Custo.ToString("0.00");
            txtTaxaMarketplace.Text = _produto.TaxaMarketplace.ToString("0.00");
            txtTaxaFrete.Text       = _produto.TaxaFrete.ToString("0.00");
            txtMargem.Text          = _produto.MargemDesejada.ToString("0.00");
            RecalcularPreco();
        }

        private void RecalcularPreco()
        {
            decimal Parse(string s)
            {
                decimal.TryParse(s.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal v);
                return v;
            }

            decimal preco = Produto.CalcularPreco(
                Parse(txtCusto.Text),
                Parse(txtTaxaMarketplace.Text),
                Parse(txtTaxaFrete.Text),
                Parse(txtMargem.Text));

            lblPrecoFinal.Text      = preco.ToString("C2");
            lblPrecoFinal.ForeColor = preco > 0 ? Cores.Verde : Cores.TextoSecundario;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text.Trim().Length == 0)
            {
                MessageBox.Show("Informe o nome do produto.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal Parse(string s)
            {
                decimal.TryParse(s.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal v);
                return v;
            }

            _produto.Nome            = txtNome.Text.Trim();
            _produto.Custo           = Parse(txtCusto.Text);
            _produto.TaxaMarketplace = Parse(txtTaxaMarketplace.Text);
            _produto.TaxaFrete       = Parse(txtTaxaFrete.Text);
            _produto.MargemDesejada  = Parse(txtMargem.Text);
            _produto.PrecoFinal      = Produto.CalcularPreco(_produto.Custo, _produto.TaxaMarketplace, _produto.TaxaFrete, _produto.MargemDesejada);

            try
            {
                if (new ProdutoDAO().Salvar(_produto))
                    DialogResult = DialogResult.OK;
                else
                    MessageBox.Show("Não foi possível salvar o produto.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar:\n\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => DialogResult = DialogResult.Cancel;

        private void AplicarTema()
        {
            BackColor            = Cores.Fundo;
            lblTitulo.ForeColor  = Cores.TextoPrimario;
            lblTitulo.Font       = new Font("Segoe UI", 16, FontStyle.Bold);
            accentLine.BackColor = Cores.Azul;

            foreach (Label lbl in new[] { lblNome, lblCusto, lblTaxaMkt, lblTaxaFrete, lblMargemLbl, lblPrecoLabel })
            {
                lbl.ForeColor = Cores.TextoSecundario;
                lbl.Font      = Cores.FonteLabel;
            }

            Cores.AplicarTemaTextBox(txtNome);
            Cores.AplicarTemaTextBox(txtCusto);
            Cores.AplicarTemaTextBox(txtTaxaMarketplace);
            Cores.AplicarTemaTextBox(txtTaxaFrete);
            Cores.AplicarTemaTextBox(txtMargem);

            cardPreco.BackColor     = Cores.FundoCard;
            lblPrecoLabel.ForeColor = Cores.TextoSecundario;
            lblPrecoFinal.ForeColor = Cores.Verde;
            lblPrecoFinal.Font      = new Font("Segoe UI", 26, FontStyle.Bold);

            Cores.AplicarTemaBotao(btnSalvar,   Cores.Verde,     Color.Black);
            Cores.AplicarTemaBotao(btnCancelar, Cores.FundoCard, Cores.TextoSecundario);
        }
    }
}
