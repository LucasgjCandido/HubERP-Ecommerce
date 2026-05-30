using HubERP_Negocio.DAO;
using HubERP_Negocio.Mapeamento;
using HubERP_Win.Tema;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HubERP_Win.Formularios
{
    public partial class PedidoForm : Form
    {
        private readonly Pedido _pedido;
        private List<Produto>   _produtos;

        public PedidoForm(Pedido pedido = null)
        {
            InitializeComponent();
            AplicarTema();

            _pedido = pedido ?? new Pedido { DataPedido = DateTime.Today, Status = "Aguardando" };

            CarregarProdutos();
            CarregarMarketplaces();
            CarregarStatus();

            if (pedido != null) PreencherCampos();
        }

        // ── Carga de dados ────────────────────────────────────

        private void CarregarProdutos()
        {
            try
            {
                _produtos = new ProdutoDAO().Listar();
                cmbProduto.DataSource    = _produtos;
                cmbProduto.DisplayMember = "Nome";
                cmbProduto.ValueMember   = "ID";
                cmbProduto.SelectedIndex = -1;
            }
            catch { }
        }

        private void CarregarMarketplaces()
        {
            cmbMarketplace.Items.AddRange(new[] { "Mercado Livre", "Shopee", "Amazon", "Shein" });
            cmbMarketplace.SelectedIndex = 0;
        }

        private void CarregarStatus()
        {
            cmbStatus.Items.AddRange(Pedido.StatusOpcoes);
            cmbStatus.SelectedIndex = 0;
        }

        private void PreencherCampos()
        {
            txtNumero.Text          = _pedido.NumeroPedido;
            txtCliente.Text         = _pedido.Cliente;
            txtValor.Text           = _pedido.Valor.ToString("0.00");
            dtpData.Value           = _pedido.DataPedido;
            cmbMarketplace.Text     = _pedido.Marketplace;
            cmbStatus.Text          = _pedido.Status;

            // Seleciona o produto pelo ID
            foreach (Produto p in _produtos)
            {
                if (p.ID == _pedido.IDProduto)
                {
                    cmbProduto.SelectedItem = p;
                    break;
                }
            }
        }

        // ── Eventos ───────────────────────────────────────────

        private void cmbProduto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduto.SelectedItem is Produto p)
            {
                // Preenche o valor automaticamente com o PrecoFinal do produto
                txtValor.Text = p.PrecoFinal.ToString("0.00");
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (txtNumero.Text.Trim().Length == 0)
            { MessageBox.Show("Informe o número do pedido.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (txtCliente.Text.Trim().Length == 0)
            { MessageBox.Show("Informe o nome do cliente.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (cmbProduto.SelectedItem == null)
            { MessageBox.Show("Selecione um produto.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            _pedido.NumeroPedido = txtNumero.Text.Trim();
            _pedido.Cliente      = txtCliente.Text.Trim();
            _pedido.IDProduto    = ((Produto)cmbProduto.SelectedItem).ID;
            _pedido.Marketplace  = cmbMarketplace.Text;
            _pedido.Status       = cmbStatus.Text;
            _pedido.DataPedido   = dtpData.Value;

            decimal.TryParse(txtValor.Text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal valor);
            _pedido.Valor = valor;

            try
            {
                if (new PedidoDAO().Salvar(_pedido))
                    DialogResult = DialogResult.OK;
                else
                    MessageBox.Show("Não foi possível salvar o pedido.", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar:\n\n" + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => DialogResult = DialogResult.Cancel;

        // ── Tema ──────────────────────────────────────────────

        private void AplicarTema()
        {
            BackColor = Cores.Fundo;

            lblTitulo.ForeColor  = Cores.TextoPrimario;
            lblTitulo.Font       = new Font("Segoe UI", 16, FontStyle.Bold);
            accentLine.BackColor = Cores.Verde;

            foreach (Label lbl in new[] { lblNumero, lblCliente, lblProduto, lblValor, lblMarketplace, lblStatus, lblData })
            {
                lbl.ForeColor = Cores.TextoSecundario;
                lbl.Font      = Cores.FonteLabel;
            }

            Cores.AplicarTemaTextBox(txtNumero);
            Cores.AplicarTemaTextBox(txtCliente);
            Cores.AplicarTemaTextBox(txtValor);
            Cores.AplicarTemaComboBox(cmbProduto);
            Cores.AplicarTemaComboBox(cmbMarketplace);
            Cores.AplicarTemaComboBox(cmbStatus);
            Cores.AplicarTemaDatePicker(dtpData);

            Cores.AplicarTemaBotao(btnSalvar,   Cores.Verde, Color.Black);
            Cores.AplicarTemaBotao(btnCancelar, Cores.FundoCard, Cores.TextoSecundario);
        }
    }
}
