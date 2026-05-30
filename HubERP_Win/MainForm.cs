using HubERP_Win.Controles;
using HubERP_Win.Tema;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HubERP_Win
{
    public partial class MainForm : Form
    {
        private Button _navAtivo;
        private string _usuarioLogado;

        public MainForm(string nomeUsuario = "")
        {
            InitializeComponent();
            _usuarioLogado = nomeUsuario;
            AplicarTema();
            SetNavAtivo(navProdutosBtn);
            CarregarPagina(new ProdutosUC());
        }

        private void CarregarPagina(UserControl uc)
        {
            contentPanel.SuspendLayout();
            contentPanel.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(uc);
            contentPanel.ResumeLayout();
        }

        private void SetNavAtivo(Button btn)
        {
            foreach (Control c in sidebarPanel.Controls)
                if (c is Button b) { b.BackColor = Cores.FundoSidebar; b.ForeColor = Cores.TextoSecundario; }

            btn.BackColor = Cores.AzulEscuro;
            btn.ForeColor = Cores.AzulClaro;
            _navAtivo = btn;
        }

        private void navProdutosBtn_Click(object sender, EventArgs e)
        {
            if (_navAtivo == navProdutosBtn) return;
            SetNavAtivo(navProdutosBtn);
            CarregarPagina(new ProdutosUC());
        }

        private void navPedidosBtn_Click(object sender, EventArgs e)
        {
            if (_navAtivo == navPedidosBtn) return;
            SetNavAtivo(navPedidosBtn);
            CarregarPagina(new PedidosUC());
        }

        private void navVendasBtn_Click(object sender, EventArgs e)
        {
            if (_navAtivo == navVendasBtn) return;
            SetNavAtivo(navVendasBtn);
            CarregarPagina(new VendasUC());
        }

        private void navFinanceiroBtn_Click(object sender, EventArgs e)
        {
            if (_navAtivo == navFinanceiroBtn) return;
            SetNavAtivo(navFinanceiroBtn);
            CarregarPagina(new FinanceiroUC());
        }

        private void AplicarTema()
        {
            BackColor              = Cores.Fundo;
            sidebarPanel.BackColor = Cores.FundoSidebar;
            contentPanel.BackColor = Cores.Fundo;

            logoLabel.ForeColor    = Cores.Azul;
            logoLabel.Font         = new Font("Segoe UI", 16, FontStyle.Bold);
            logoSubLabel.ForeColor = Cores.TextoSecundario;
            logoSubLabel.Font      = new Font("Segoe UI", 8);
            separadorPanel.BackColor = Cores.Azul;

            Cores.AplicarTemaBotao(navProdutosBtn,   Cores.FundoSidebar, Cores.TextoSecundario);
            Cores.AplicarTemaBotao(navPedidosBtn,    Cores.FundoSidebar, Cores.TextoSecundario);
            Cores.AplicarTemaBotao(navVendasBtn,     Cores.FundoSidebar, Cores.TextoSecundario);
            Cores.AplicarTemaBotao(navFinanceiroBtn, Cores.FundoSidebar, Cores.TextoSecundario);

            navProdutosBtn.Font   = Cores.FonteNav;
            navPedidosBtn.Font    = Cores.FonteNav;
            navVendasBtn.Font     = Cores.FonteNav;
            navFinanceiroBtn.Font = Cores.FonteNav;

            versaoLabel.ForeColor = Cores.TextoSecundario;
            versaoLabel.Font      = new Font("Segoe UI", 8);

            if (!string.IsNullOrEmpty(_usuarioLogado))
            {
                versaoLabel.Text = $"  {_usuarioLogado}";
                this.Text        = $"Hub ERP Ecommerce  —  {_usuarioLogado}";
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Deseja sair do sistema?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) == DialogResult.No)
                e.Cancel = true;
        }
    }
}
