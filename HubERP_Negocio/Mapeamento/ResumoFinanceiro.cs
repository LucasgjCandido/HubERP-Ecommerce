namespace HubERP_Negocio.Mapeamento
{
    public class ResumoFinanceiro
    {
        public decimal TotalVendido  { get; set; }
        public decimal TotalTaxas    { get; set; }
        public decimal LucroEstimado { get; set; }
        public int     QtdPedidos    { get; set; }
    }

    public class ResumoMarketplace
    {
        public string  Marketplace { get; set; }
        public decimal Total       { get; set; }
        public int     QtdPedidos  { get; set; }
    }
}
