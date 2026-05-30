namespace HubERP_Negocio.DAO
{
    public class ConfigDAO : Conexao
    {
        public string Get(string chave)
        {
            using (var cmd = banco.CreateCommand())
            {
                cmd.CommandText = "SELECT Valor FROM ConfigML WHERE Chave=@c";
                cmd.Parameters.AddWithValue("@c", chave);
                var resultado = cmd.ExecuteScalar();
                return resultado?.ToString();
            }
        }

        public void Set(string chave, string valor)
        {
            using (var cmd = banco.CreateCommand())
            {
                cmd.CommandText = "INSERT OR REPLACE INTO ConfigML (Chave, Valor) VALUES (@c, @v)";
                cmd.Parameters.AddWithValue("@c", chave);
                cmd.Parameters.AddWithValue("@v", valor ?? "");
                cmd.ExecuteNonQuery();
            }
        }
    }
}
