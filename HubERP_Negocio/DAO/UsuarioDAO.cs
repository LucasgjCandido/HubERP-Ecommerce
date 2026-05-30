using HubERP_Negocio.Mapeamento;

namespace HubERP_Negocio.DAO
{
    public class UsuarioDAO : Conexao
    {
        public Usuario Autenticar(string login, string senha)
        {
            using (var cmd = banco.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Usuarios WHERE Login=@login AND Senha=@senha";
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@senha", senha);

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return new Usuario
                    {
                        ID    = r.GetInt32(0),
                        Login = r.GetString(1),
                        Senha = r.GetString(2),
                        Nome  = r.GetString(3)
                    };
                }
            }
        }
    }
}
