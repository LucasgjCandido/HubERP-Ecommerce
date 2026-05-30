using System;
using System.Windows.Forms;

namespace HubERP_Win.Formularios
{
    public partial class MLAuthForm : Form
    {
        public string Codigo { get; private set; }

        private readonly string _urlInicial;

        public MLAuthForm(string urlAutorizacao)
        {
            InitializeComponent();
            _urlInicial = urlAutorizacao;
        }

        private void MLAuthForm_Load(object sender, EventArgs e)
        {
            browser.Navigate(_urlInicial);
        }

        private void browser_Navigating(object sender, WebBrowserNavigatingEventArgs e)
        {
            string url = e.Url?.ToString() ?? "";

            // ML redireciona para o RedirectUri com ?code=XXX após o usuário autorizar
            if (url.StartsWith("https://www.mercadolivre.com.br") && url.Contains("code="))
            {
                e.Cancel = true;
                Codigo = ExtrairParametro(url, "code");

                if (!string.IsNullOrEmpty(Codigo))
                    DialogResult = DialogResult.OK;
                else
                    DialogResult = DialogResult.Cancel;

                Close();
            }
        }

        private static string ExtrairParametro(string url, string nome)
        {
            int idx = url.IndexOf(nome + "=", StringComparison.Ordinal);
            if (idx < 0) return null;
            int start = idx + nome.Length + 1;
            int end   = url.IndexOf('&', start);
            return end < 0 ? url.Substring(start) : url.Substring(start, end - start);
        }
    }
}
