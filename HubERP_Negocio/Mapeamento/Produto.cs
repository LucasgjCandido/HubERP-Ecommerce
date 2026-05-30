namespace HubERP_Negocio.Mapeamento
{
    public class Produto
    {
        public int     ID              { get; set; }
        public string  Nome            { get; set; }
        public decimal Custo           { get; set; }
        public decimal TaxaMarketplace { get; set; }
        public decimal TaxaFrete       { get; set; }
        public decimal MargemDesejada  { get; set; }
        public decimal PrecoFinal      { get; set; }

        // Custo / (1 - soma das taxas / 100)
        public static decimal CalcularPreco(decimal custo, decimal taxaMkt, decimal taxaFrete, decimal margem)
        {
            decimal divisor = 1m - (taxaMkt + taxaFrete + margem) / 100m;
            if (divisor <= 0) return 0;
            return custo / divisor;
        }

        public override string ToString() => Nome;
    }
}
