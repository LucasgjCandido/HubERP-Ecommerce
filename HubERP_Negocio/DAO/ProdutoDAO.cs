using HubERP_Negocio.Mapeamento;
using System.Collections.Generic;
using System.Data.SQLite;

namespace HubERP_Negocio.DAO
{
    public class ProdutoDAO : Conexao
    {
        public List<Produto> Listar()
        {
            var lista = new List<Produto>();
            using (var cmd = banco.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Produtos ORDER BY Nome";
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) lista.Add(Mapear(r));
            }
            return lista;
        }

        public Produto Buscar(int id)
        {
            using (var cmd = banco.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Produtos WHERE ID=@id";
                cmd.Parameters.AddWithValue("@id", id);
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Mapear(r) : null;
            }
        }

        public bool Salvar(Produto p)
        {
            if (p == null || string.IsNullOrWhiteSpace(p.Nome)) return false;

            using (var cmd = banco.CreateCommand())
            {
                if (p.ID == 0)
                    cmd.CommandText =
                        "INSERT INTO Produtos (Nome, Custo, TaxaMarketplace, TaxaFrete, MargemDesejada, PrecoFinal) " +
                        "VALUES (@Nome, @Custo, @TaxaMkt, @TaxaFrete, @Margem, @Preco)";
                else
                {
                    cmd.CommandText =
                        "UPDATE Produtos SET Nome=@Nome, Custo=@Custo, TaxaMarketplace=@TaxaMkt, " +
                        "TaxaFrete=@TaxaFrete, MargemDesejada=@Margem, PrecoFinal=@Preco WHERE ID=@ID";
                    cmd.Parameters.AddWithValue("@ID", p.ID);
                }

                cmd.Parameters.AddWithValue("@Nome",      p.Nome);
                cmd.Parameters.AddWithValue("@Custo",     p.Custo);
                cmd.Parameters.AddWithValue("@TaxaMkt",   p.TaxaMarketplace);
                cmd.Parameters.AddWithValue("@TaxaFrete", p.TaxaFrete);
                cmd.Parameters.AddWithValue("@Margem",    p.MargemDesejada);
                cmd.Parameters.AddWithValue("@Preco",     p.PrecoFinal);
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public bool Excluir(int id)
        {
            using (var cmd = banco.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Produtos WHERE ID=@id";
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() >= 1;
            }
        }

        private Produto Mapear(SQLiteDataReader r) => new Produto
        {
            ID              = r.GetInt32(0),
            Nome            = r.GetString(1),
            Custo           = r.GetDecimal(2),
            TaxaMarketplace = r.GetDecimal(3),
            TaxaFrete       = r.GetDecimal(4),
            MargemDesejada  = r.GetDecimal(5),
            PrecoFinal      = r.GetDecimal(6)
        };
    }
}
