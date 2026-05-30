using HubERP_Negocio.Mapeamento;
using System;
using System.Collections.Generic;

namespace HubERP_Negocio.DAO
{
    public class FinanceiroDAO : Conexao
    {
        public ResumoFinanceiro ObterResumo(DateTime inicio, DateTime fim)
        {
            var resumo = new ResumoFinanceiro();

            using (var cmd = banco.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT p.Valor, pr.TaxaMarketplace, pr.TaxaFrete, pr.Custo " +
                    "FROM Pedidos p INNER JOIN Produtos pr ON pr.ID = p.IDProduto " +
                    "WHERE p.Status != 'Cancelado' " +
                    "AND p.DataPedido >= @inicio AND p.DataPedido <= @fim";

                cmd.Parameters.AddWithValue("@inicio", inicio.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@fim",    fim.ToString("yyyy-MM-dd"));

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        decimal valor     = r.GetDecimal(0);
                        decimal taxas     = valor * (r.GetDecimal(1) + r.GetDecimal(2)) / 100m;
                        decimal custo     = r.GetDecimal(3);

                        resumo.TotalVendido  += valor;
                        resumo.TotalTaxas    += taxas;
                        resumo.LucroEstimado += valor - taxas - custo;
                        resumo.QtdPedidos++;
                    }
                }
            }
            return resumo;
        }

        public List<ResumoMarketplace> ObterPorMarketplace(DateTime inicio, DateTime fim)
        {
            var lista = new List<ResumoMarketplace>();

            using (var cmd = banco.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT p.Marketplace, SUM(p.Valor), COUNT(p.ID) " +
                    "FROM Pedidos p " +
                    "WHERE p.Status != 'Cancelado' " +
                    "AND p.DataPedido >= @inicio AND p.DataPedido <= @fim " +
                    "GROUP BY p.Marketplace ORDER BY SUM(p.Valor) DESC";

                cmd.Parameters.AddWithValue("@inicio", inicio.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@fim",    fim.ToString("yyyy-MM-dd"));

                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new ResumoMarketplace
                        {
                            Marketplace = r.GetString(0),
                            Total       = r.GetDecimal(1),
                            QtdPedidos  = r.GetInt32(2)
                        });
            }
            return lista;
        }
    }
}
