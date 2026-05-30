using HubERP_Negocio.DAO;
using HubERP_Win.Formularios;
using HubERP_Win.Tema;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HubERP_Win.Controles
{
    public partial class ProdutosUC : UserControl
    {
        public ProdutosUC()
        {
            InitializeComponent();
            AplicarTema();
            Listar();
        }

        private void Listar()
        {
            try
            {
                var dados = new ProdutoDAO().Listar();

                grid.DataSource = null;
                grid.DataSource = dados.ConvertAll(d => new
                {
                    d.ID,
                    Nome             = d.Nome,
                    Custo            = d.Custo.ToString("C2"),
                    Taxa_Marketplace = d.TaxaMarketplace.ToString("0.00") + " %",
                    Taxa_Frete       = d.TaxaFrete.ToString("0.00") + " %",
                    Margem           = d.MargemDesejada.ToString("0.00") + " %",
                    Preco_Final      = d.PrecoFinal.ToString("C2")
                });

                if (grid.Columns["ID"] != null)
                    grid.Columns["ID"].Visible = false;

                totalLabel.Text = $"  {dados.Count} produto(s) cadastrado(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar produtos:\n\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetIdSelecionado()
        {
            if (grid.CurrentRow == null) return 0;
            return (int)grid.CurrentRow.Cells["ID"].Value;
        }

        private void btnListar_Click(object sender, EventArgs e) => Listar();

        private void btnIncluir_Click(object sender, EventArgs e)
        {
            if (new ProdutoForm().ShowDialog(this) == DialogResult.OK)
                Listar();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            int id = GetIdSelecionado();
            if (id == 0)
            {
                MessageBox.Show("Selecione um produto na lista.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var produto = new ProdutoDAO().Buscar(id);
            if (produto == null) return;

            if (new ProdutoForm(produto).ShowDialog(this) == DialogResult.OK)
                Listar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            int id = GetIdSelecionado();
            if (id == 0)
            {
                MessageBox.Show("Selecione um produto na lista.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nome = grid.CurrentRow.Cells["Nome"].Value?.ToString();
            if (MessageBox.Show($"Excluir o produto:\n\n  {nome}?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            if (!new ProdutoDAO().Excluir(id))
                MessageBox.Show("Não foi possível excluir o produto.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
                Listar();
        }

        private void AplicarTema()
        {
            BackColor = Cores.Fundo;

            headerPanel.BackColor = Cores.FundoHeader;
            tituloLabel.ForeColor = Cores.TextoPrimario;
            tituloLabel.Font      = Cores.FonteTitulo;
            subLabel.ForeColor    = Cores.TextoSecundario;
            subLabel.Font         = Cores.FonteSubtitulo;
            accentLine.BackColor  = Cores.Azul;

            filterPanel.BackColor = Cores.FundoCard;
            Cores.AplicarTemaBotao(btnListar, Cores.Azul, Color.White);

            Cores.AplicarTemaGrid(grid);

            footerPanel.BackColor = Cores.FundoCard;
            totalLabel.ForeColor  = Cores.TextoSecundario;
            totalLabel.Font       = Cores.FonteLabel;

            Cores.AplicarTemaBotao(btnIncluir, Cores.Verde,    Color.Black);
            Cores.AplicarTemaBotao(btnEditar,  Cores.Amarelo,  Color.Black);
            Cores.AplicarTemaBotao(btnExcluir, Cores.Vermelho, Color.White);

            btnIncluir.Click += new System.EventHandler(btnIncluir_Click);
            btnEditar.Click  += new System.EventHandler(btnEditar_Click);
            btnExcluir.Click += new System.EventHandler(btnExcluir_Click);
        }
    }
}
