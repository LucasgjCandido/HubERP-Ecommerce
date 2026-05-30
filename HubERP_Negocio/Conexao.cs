using System;
using System.Data.SQLite;
using System.IO;

namespace HubERP_Negocio
{
    public class Conexao
    {
        private static readonly string CaminhoDb =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HubERP.db");

        public SQLiteConnection banco;

        public Conexao()
        {
            banco = new SQLiteConnection($"Data Source={CaminhoDb};Version=3;");
            banco.Open();
        }

        public static void InicializarBanco()
        {
            string caminho = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HubERP.db");
            bool novo = !File.Exists(caminho);

            using (var conn = new SQLiteConnection($"Data Source={caminho};Version=3;"))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = ScriptCriacao;
                    cmd.ExecuteNonQuery();
                }

                if (novo)
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = ScriptDadosIniciais;
                        cmd.ExecuteNonQuery();
                    }
                }

                // Migrações incrementais — erros ignorados se já existir
                foreach (string sql in ScriptsMigracao)
                {
                    try
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = sql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch { }
                }
            }
        }

        private static readonly string[] ScriptsMigracao =
        {
            // Adiciona coluna para nome do produto vindo do marketplace
            "ALTER TABLE Pedidos ADD COLUMN NomeProduto TEXT NOT NULL DEFAULT ''",
            // Índice único para evitar duplicatas na sincronização
            "CREATE UNIQUE INDEX idx_pedido_mkt ON Pedidos(NumeroPedido, Marketplace)",
            // Tabela de configuração da integração Mercado Livre
            "CREATE TABLE IF NOT EXISTS ConfigML (Chave TEXT PRIMARY KEY, Valor TEXT NOT NULL DEFAULT '')"
        };

        private const string ScriptCriacao = @"
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Usuarios (
    ID      INTEGER PRIMARY KEY AUTOINCREMENT,
    Login   TEXT NOT NULL UNIQUE,
    Senha   TEXT NOT NULL,
    Nome    TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Produtos (
    ID               INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome             TEXT NOT NULL,
    Custo            REAL NOT NULL DEFAULT 0,
    TaxaMarketplace  REAL NOT NULL DEFAULT 0,
    TaxaFrete        REAL NOT NULL DEFAULT 0,
    MargemDesejada   REAL NOT NULL DEFAULT 0,
    PrecoFinal       REAL NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS Pedidos (
    ID            INTEGER PRIMARY KEY AUTOINCREMENT,
    NumeroPedido  TEXT NOT NULL,
    Cliente       TEXT NOT NULL,
    IDProduto     INTEGER NOT NULL,
    Valor         REAL NOT NULL DEFAULT 0,
    Marketplace   TEXT NOT NULL,
    Status        TEXT NOT NULL DEFAULT 'Aguardando',
    DataPedido    TEXT NOT NULL,
    FOREIGN KEY (IDProduto) REFERENCES Produtos(ID)
);
";

        private const string ScriptDadosIniciais = @"
INSERT INTO Usuarios (Login, Senha, Nome) VALUES ('admin', '1234', 'Administrador');

INSERT INTO Produtos (Nome, Custo, TaxaMarketplace, TaxaFrete, MargemDesejada, PrecoFinal)
VALUES
    ('Smartphone Galaxy X10', 1500.00, 12.00, 5.00, 30.00, 2318.18),
    ('Fone Bluetooth Pro',     350.00, 14.00, 3.00, 25.00,  517.24),
    ('Carregador Turbo 65W',   120.00, 12.00, 4.00, 40.00,  210.53),
    ('Tablet Ultra 10',       2200.00, 15.00, 5.00, 35.00, 3875.00);

INSERT INTO Pedidos (NumeroPedido, Cliente, IDProduto, Valor, Marketplace, Status, DataPedido)
VALUES
    ('ML-00001', 'João Silva',    1, 2318.18, 'Mercado Livre', 'Entregue',          '2026-05-10'),
    ('SH-00023', 'Maria Souza',   2,  517.24, 'Shopee',        'Enviado',           '2026-05-15'),
    ('AM-00005', 'Carlos Lima',   3,  210.53, 'Amazon',        'Pronto para Envio', '2026-05-20'),
    ('SH-00031', 'Ana Pereira',   1, 2318.18, 'Shopee',        'Em Processo',       '2026-05-22'),
    ('ML-00010', 'Pedro Rocha',   4, 3875.00, 'Mercado Livre', 'Aguardando',        '2026-05-25'),
    ('SN-00002', 'Julia Moreira', 2,  517.24, 'Shein',         'Cancelado',         '2026-05-18'),
    ('AM-00012', 'Lucas Faria',   4, 3875.00, 'Amazon',        'Enviado',           '2026-05-23'),
    ('SN-00008', 'Beatriz Costa', 3,  210.53, 'Shein',         'Entregue',          '2026-05-12');
";
    }
}
