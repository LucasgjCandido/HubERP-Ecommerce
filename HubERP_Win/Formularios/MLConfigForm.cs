using HubERP_Negocio.DAO;
using HubERP_Negocio.Servicos;
using HubERP_Win.Tema;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HubERP_Win.Formularios
{
    public partial class MLConfigForm : Form
    {
        public MLConfigForm()
        {
            InitializeComponent();
            AplicarTema();
            CarregarConfig();
        }

        private void CarregarConfig()
        {
            var cfg = new ConfigDAO();
            txtClientId.Text     = cfg.Get("ClientId")     ?? "";
            txtClientSecret.Text = cfg.Get("ClientSecret") ?? "";

            string sellerId = cfg.Get("SellerId") ?? "";
            lblStatus.Text = string.IsNullOrEmpty(sellerId)
                ? "Não autorizado"
                : $"Autorizado — Seller ID: {sellerId}";
            lblStatus.ForeColor = string.IsNullOrEmpty(sellerId) ? Cores.Vermelho : Cores.Verde;
        }

        private void btnAutorizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientId.Text) || string.IsNullOrWhiteSpace(txtClientSecret.Text))
            {
                MessageBox.Show("Preencha o Client ID e o Client Secret.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var svc  = new MercadoLivreService(txtClientId.Text.Trim(), txtClientSecret.Text.Trim());
            var auth = new MLAuthForm(svc.UrlAutorizacao());

            if (auth.ShowDialog(this) != DialogResult.OK || string.IsNullOrEmpty(auth.Codigo))
            {
                MessageBox.Show("Autorização cancelada ou código não recebido.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                var (at, rt, uid) = svc.TrocarCodigo(auth.Codigo);

                var cfg = new ConfigDAO();
                cfg.Set("ClientId",     txtClientId.Text.Trim());
                cfg.Set("ClientSecret", txtClientSecret.Text.Trim());
                cfg.Set("AccessToken",  at  ?? "");
                cfg.Set("RefreshToken", rt  ?? "");
                cfg.Set("SellerId",     uid ?? "");

                lblStatus.Text      = $"Autorizado — Seller ID: {uid}";
                lblStatus.ForeColor = Cores.Verde;

                MessageBox.Show("Integração com Mercado Livre configurada com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao autorizar:\n\n" + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnFechar_Click(object sender, EventArgs e) => Close();

        private void AplicarTema()
        {
            BackColor = Cores.Fundo;

            lblTitulo.ForeColor  = Cores.TextoPrimario;
            lblTitulo.Font       = new Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            accentLine.BackColor = Cores.Amarelo;

            foreach (Label lbl in new[] { lblInfo, lblClientId, lblClientSecret, lblStatusTit })
            {
                lbl.ForeColor = Cores.TextoSecundario;
                lbl.Font      = Cores.FonteLabel;
            }

            Cores.AplicarTemaTextBox(txtClientId);
            Cores.AplicarTemaTextBox(txtClientSecret);

            lblStatus.ForeColor = Cores.Vermelho;
            lblStatus.Font      = new Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);

            Cores.AplicarTemaBotao(btnAutorizar, Cores.Amarelo, Color.Black);
            Cores.AplicarTemaBotao(btnFechar,    Cores.FundoCard, Cores.TextoSecundario);
        }
    }
}
