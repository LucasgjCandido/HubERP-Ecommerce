using HubERP_Negocio.DAO;
using HubERP_Win.Tema;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HubERP_Win
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            AplicarTema();
        }

        private void btnEntrar_Click(object sender, EventArgs e) => Autenticar();

        private void txt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) Autenticar();
        }

        private void Autenticar()
        {
            lblErro.Visible = false;

            if (txtLogin.Text.Trim().Length == 0 || txtSenha.Text.Length == 0)
            {
                MostrarErro("Preencha o usuário e a senha.");
                return;
            }

            try
            {
                var usuario = new UsuarioDAO().Autenticar(txtLogin.Text.Trim(), txtSenha.Text);

                if (usuario == null)
                {
                    MostrarErro("Usuário ou senha incorretos.");
                    txtSenha.Clear();
                    txtSenha.Focus();
                    return;
                }

                var main = new MainForm(usuario.Nome);
                main.Show();
                this.Hide();
                main.FormClosed += (s, args) => this.Close();
            }
            catch (Exception ex)
            {
                MostrarErro("Erro ao conectar: " + ex.Message);
            }
        }

        private void MostrarErro(string msg)
        {
            lblErro.Text    = "  " + msg;
            lblErro.Visible = true;
        }

        private void AplicarTema()
        {
            BackColor = Cores.Fundo;

            logoLabel.ForeColor    = Cores.Azul;
            logoLabel.Font         = new Font("Segoe UI", 26, FontStyle.Bold);
            taglineLabel.ForeColor = Cores.TextoSecundario;
            taglineLabel.Font      = new Font("Segoe UI", 10);
            accentBar.BackColor    = Cores.Azul;
            cardPanel.BackColor    = Cores.FundoCard;

            loginLabel.ForeColor = Cores.TextoSecundario;
            loginLabel.Font      = Cores.FonteLabel;
            Cores.AplicarTemaTextBox(txtLogin);

            senhaLabel.ForeColor = Cores.TextoSecundario;
            senhaLabel.Font      = Cores.FonteLabel;
            Cores.AplicarTemaTextBox(txtSenha);

            Cores.AplicarTemaBotao(btnEntrar, Cores.Azul, Color.White);

            lblErro.ForeColor    = Cores.Vermelho;
            lblErro.Font         = new Font("Segoe UI", 9);
            versaoLabel.ForeColor = Cores.TextoSecundario;
            versaoLabel.Font      = new Font("Segoe UI", 8);
        }
    }
}
