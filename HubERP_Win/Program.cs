using HubERP_Negocio;
using System;
using System.Windows.Forms;

namespace HubERP_Win
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                Conexao.InicializarBanco();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao inicializar o banco de dados:\n\n" + ex.Message,
                    "Hub ERP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
