using HubERP_Negocio.Mapeamento;
using System;
using System.Collections.Generic;

namespace HubERP_Negocio.DAO
{
    public class PedidoDAO : Conexao
    {
        public List<Pedido> Listar(string marketplace = null)
        {
            var lista = new List<Pedido>();
            using (var cmd = banco.CreateCommand())
            {
                // LEFT JOIN: pedidos do marketplace têm IDProduto=0, sem linha em Produtos
                // COALESCE prioriza NomeProduto (preenchido pela API) sobre pr.Nome
                string sql =
                    "SELECT p.ID, p.NumeroPedido, p.Cliente, p.IDProduto, " +
                    "COALESCE(NULLIF(TRIM(p.NomeProduto),''), pr.Nome, '—'), " +
                    "p.Valor, p.Marketplace, p.Status, p.DataPedido " +
                    "FROM Pedidos p LEFT JOIN Produtos pr ON pr.ID = p.IDProduto " +
                    "WHERE 1=1 ";

                if (!string.IsNullOrEmpty(marketplace))
                    sql += "AND p.Marketplace = @mkt ";

                sql += "ORDER BY p.DataPedido DESC";
                cmd.CommandText = sql;

                if (!string.IsNullOrEmpty(marketplace))
                    cmd.Parameters.AddWithValue("@mkt", marketplace);

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        lista.Add(new Pedido
                        {
                            ID           = r.GetInt32(0),
                            NumeroPedido = r.GetString(1),
                            Cliente      = r.GetString(2),
                            IDProduto    = r.GetInt32(3),
                            NomeProduto  = r.IsDBNull(4) ? "—" : r.GetString(4),
                            Valor        = r.GetDecimal(5),
                            Marketplace  = r.GetString(6),
                            Status       = r.GetString(7),
                            DataPedido   = DateTime.Parse(r.GetString(8))
                        });
                }
            }
            return lista;
        }

        // Insere pedido vindo da API; ignora se NumeroPedido+Marketplace já existir
        public bool InserirSe(Pedido p)
        {
            using (var cmd = banco.CreateCommand())
            {
                // PRAGMA para ignorar FK check (IDProduto=0 não existe em Produtos)
                cmd.CommandText = "PRAGMA foreign_keys = OFF";
                cmd.ExecuteNonQuery();
            }
            using (var cmd = banco.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT OR IGNORE INTO Pedidos " +
                    "(NumeroPedido, Cliente, IDProduto, NomeProduto, Valor, Marketplace, Status, DataPedido) " +
                    "VALUES (@num, @cli, 0, @nome, @valor, @mkt, @status, @data)";
                cmd.Parameters.AddWithValue("@num",    p.NumeroPedido);
                cmd.Parameters.AddWithValue("@cli",    p.Cliente);
                cmd.Parameters.AddWithValue("@nome",   p.NomeProduto);
                cmd.Parameters.AddWithValue("@valor",  p.Valor);
                cmd.Parameters.AddWithValue("@mkt",    p.Marketplace);
                cmd.Parameters.AddWithValue("@status", p.Status);
                cmd.Parameters.AddWithValue("@data",   p.DataPedido.ToString("yyyy-MM-dd"));
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public bool AtualizarStatus(int id, string novoStatus)
        {
            using (var cmd = banco.CreateCommand())
            {
                cmd.CommandText = "UPDATE Pedidos SET Status=@status WHERE ID=@id";
                cmd.Parameters.AddWithValue("@status", novoStatus);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() == 1;
            }
        }
    }
}
