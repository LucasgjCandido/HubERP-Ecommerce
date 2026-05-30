using HubERP_Negocio.DAO;
using HubERP_Win.Tema;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HubERP_Win.Controles
{
    public partial class VendasUC : UserControl
    {
        private readonly string[] _marketplaces = { "Mercado Livre", "Shopee", "Amazon", "Shein" };

        public VendasUC()
        {
            InitializeComponent();
            AplicarTema();
            CriarCards();
            Listar(null);
        }

        private void CriarCards()
        {
            Color[] cores = { Cores.Amarelo, Cores.Vermelho, Cores.AzulClaro, Cores.Roxo };
            int x = 10;

            for (int i = 0; i < _marketplaces.Length; i++)
            {
                string mkt = _marketplaces[i];
                Color  cor = cores[i];

                var btn = new Button
                {
                    Text      = mkt,
                    Location  = new System.Drawing.Point(x, 10),
                    Size      = new System.Drawing.Size(200, 70),
                    Tag       = mkt,
                    BackColor = Cores.FundoCard,
                    ForeColor = cor,
                    FlatStyle = FlatStyle.Flat,
                    Font      = new Font("Segoe UI", 11, FontStyle.Bold),
                    Cursor    = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = cor;
                btn.FlatAppearance.BorderSize  = 2;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, cor.R, cor.G, cor.B);
                btn.Click += (s, e) => Listar(((Button)s).Tag?.ToString());

                cardsPanel.Controls.Add(btn);
                x += 215;
            }

            var btnTodos = new Button
            {
                Text      = "TODOS",
                Location  = new System.Drawing.Point(x, 10),
                Size      = new System.Drawing.Size(130, 70),
                BackColor = Cores.AzulEscuro,
                ForeColor = Cores.AzulClaro,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnTodos.FlatAppearance.BorderSize = 0;
            btnTodos.Click += (s, e) => Listar(null);
            cardsPanel.Controls.Add(btnTodos);
        }

        private void Listar(string marketplace)
        {
            try
            {
                var dados = new PedidoDAO().Listar(marketplace);

                grid.DataSource = null;
                grid.DataSource = dados.ConvertAll(d => new
                {
                    d.ID,
                    Numero      = d.NumeroPedido,
                    Cliente     = d.Cliente,
                    Produto     = d.NomeProduto,
                    Valor       = d.Valor.ToString("C2"),
                    Marketplace = d.Marketplace,
                    Status      = d.Status,
                    Data        = d.DataPedido.ToString("dd/MM/yyyy")
                });

                if (grid.Columns["ID"] != null)
                    grid.Columns["ID"].Visible = false;

                string filtro = string.IsNullOrEmpty(marketplace) ? "todos os marketplaces" : marketplace;
                totalLabel.Text = $"  {dados.Count} pedido(s) — {filtro}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar vendas:\n\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AplicarTema()
        {
            BackColor = Cores.Fundo;

            headerPanel.BackColor = Cores.FundoHeader;
            tituloLabel.ForeColor = Cores.TextoPrimario;
            tituloLabel.Font      = Cores.FonteTitulo;
            subLabel.ForeColor    = Cores.TextoSecundario;
            subLabel.Font         = Cores.FonteSubtitulo;
            accentLine.BackColor  = Cores.Amarelo;

            cardsPanel.BackColor = Cores.FundoCard;

            Cores.AplicarTemaGrid(grid);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Cores.Amarelo;

            footerPanel.BackColor = Cores.FundoCard;
            totalLabel.ForeColor  = Cores.TextoSecundario;
            totalLabel.Font       = Cores.FonteLabel;
        }
    }
}
