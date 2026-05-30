using HubERP_Negocio.DAO;
using HubERP_Negocio.Mapeamento;
using HubERP_Negocio.Servicos;
using HubERP_Win.Formularios;
using HubERP_Win.Tema;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HubERP_Win.Controles
{
    public partial class PedidosUC : UserControl
    {
        private List<Pedido> _pedidosCarregados = new List<Pedido>();

        public PedidosUC()
        {
            InitializeComponent();
            AplicarTema();
            Listar();
        }

        private void Listar()
        {
            try
            {
                _pedidosCarregados = new PedidoDAO().Listar();
                grid.DataSource = null;

                var vista = _pedidosCarregados.ConvertAll(d => new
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

                grid.DataSource = vista;

                // Oculta ID e coluna Status (texto)
                if (grid.Columns["ID"]     != null) grid.Columns["ID"].Visible     = false;
                if (grid.Columns["Status"] != null) grid.Columns["Status"].Visible = false;

                // Adiciona ComboBox de Status apenas uma vez
                if (!grid.Columns.Contains("StatusEdit"))
                {
                    var col = new DataGridViewComboBoxColumn
                    {
                        Name         = "StatusEdit",
                        HeaderText   = "Status",
                        DataSource   = Pedido.StatusOpcoes,
                        DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton
                    };
                    grid.Columns.Add(col);
                }

                // Larguras proporcionais
                if (grid.Columns["Numero"]      != null) grid.Columns["Numero"].FillWeight      = 11;
                if (grid.Columns["Cliente"]     != null) grid.Columns["Cliente"].FillWeight     = 16;
                if (grid.Columns["Produto"]     != null) grid.Columns["Produto"].FillWeight     = 18;
                if (grid.Columns["Valor"]       != null) grid.Columns["Valor"].FillWeight       = 11;
                if (grid.Columns["Marketplace"] != null) grid.Columns["Marketplace"].FillWeight = 14;
                if (grid.Columns["Data"]        != null) grid.Columns["Data"].FillWeight        = 10;
                if (grid.Columns["StatusEdit"]  != null) grid.Columns["StatusEdit"].FillWeight  = 20;

                // Trava todas as colunas exceto StatusEdit
                foreach (DataGridViewColumn col in grid.Columns)
                    col.ReadOnly = col.Name != "StatusEdit";

                // Preenche combo de cada linha com o status atual
                for (int i = 0; i < grid.Rows.Count; i++)
                    grid.Rows[i].Cells["StatusEdit"].Value = _pedidosCarregados[i].Status;

                totalLabel.Text = $"  {_pedidosCarregados.Count} pedido(s) sincronizados dos marketplaces";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar pedidos:\n\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalvarStatus_Click(object sender, EventArgs e)
        {
            try
            {
                var dao = new PedidoDAO();
                int atualizados = 0;

                for (int i = 0; i < grid.Rows.Count; i++)
                {
                    int    id        = (int)grid.Rows[i].Cells["ID"].Value;
                    string novoStatus = grid.Rows[i].Cells["StatusEdit"].Value?.ToString();

                    if (string.IsNullOrEmpty(novoStatus)) continue;
                    if (novoStatus != _pedidosCarregados[i].Status)
                        if (dao.AtualizarStatus(id, novoStatus)) atualizados++;
                }

                MessageBox.Show($"Status atualizado em {atualizados} pedido(s).",
                    "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar:\n\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnListar_Click(object sender, EventArgs e) => Listar();

        private void btnRelatorio_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime ate = DateTime.Now.Date;
                DateTime de  = ate.AddDays(-6); // últimos 7 dias

                var todos   = new PedidoDAO().Listar();
                var semana  = todos
                    .Where(p => p.DataPedido.Date >= de && p.DataPedido.Date <= ate)
                    .ToList();

                string caminho = RelatorioService.GerarEAbrir(semana, de, ate);
                Process.Start(caminho);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gerar relatório:\n\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConfigurarML_Click(object sender, EventArgs e)
        {
            new MLConfigForm().ShowDialog(this);
        }

        private void btnSincronizarML_Click(object sender, EventArgs e)
        {
            var cfg = new ConfigDAO();
            string clientId     = cfg.Get("ClientId")     ?? "";
            string clientSecret = cfg.Get("ClientSecret") ?? "";
            string accessToken  = cfg.Get("AccessToken")  ?? "";
            string refreshToken = cfg.Get("RefreshToken") ?? "";
            string sellerId     = cfg.Get("SellerId")     ?? "";

            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(sellerId))
            {
                MessageBox.Show("Configure a integração com o Mercado Livre primeiro.\n\nClique em CONFIGURAR ML.",
                    "Não configurado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                btnSincronizarML.Enabled = false;

                var svc = new MercadoLivreService(clientId, clientSecret, accessToken);

                // Busca pedidos dos últimos 60 dias
                DateTime de  = DateTime.Now.AddDays(-60).Date;
                DateTime ate = DateTime.Now.Date;

                List<Pedido> pedidos;
                try
                {
                    pedidos = svc.BuscarPedidos(sellerId, de, ate);
                }
                catch
                {
                    // Token pode ter expirado — tenta renovar
                    if (!string.IsNullOrEmpty(refreshToken))
                    {
                        string novoToken = svc.RenovarToken(refreshToken);
                        cfg.Set("AccessToken", novoToken);
                        pedidos = svc.BuscarPedidos(sellerId, de, ate);
                    }
                    else throw;
                }

                var dao       = new PedidoDAO();
                int inseridos = 0;
                foreach (var p in pedidos)
                    if (dao.InserirSe(p)) inseridos++;

                MessageBox.Show(
                    $"{pedidos.Count} pedido(s) recebido(s) do Mercado Livre.\n{inseridos} novo(s) inserido(s).",
                    "Sincronização concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro na sincronização:\n\n" + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnSincronizarML.Enabled = true;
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
            accentLine.BackColor  = Cores.Verde;

            filterPanel.BackColor = Cores.FundoCard;
            Cores.AplicarTemaBotao(btnRelatorio,     Cores.Roxo,     Color.White);
            Cores.AplicarTemaBotao(btnListar,        Cores.Azul,     Color.White);
            Cores.AplicarTemaBotao(btnSalvarStatus,  Cores.Verde,    Color.Black);
            Cores.AplicarTemaBotao(btnSincronizarML, Cores.Amarelo,  Color.Black);
            Cores.AplicarTemaBotao(btnConfigurarML,  Cores.FundoCard, Cores.TextoSecundario);

            Cores.AplicarTemaGrid(grid);
            grid.ReadOnly  = false; // precisa ser editável para alterar o status
            grid.EditMode  = DataGridViewEditMode.EditOnEnter;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Cores.Verde;

            footerPanel.BackColor = Cores.FundoCard;
            totalLabel.ForeColor  = Cores.TextoSecundario;
            totalLabel.Font       = Cores.FonteLabel;
        }
    }
}
