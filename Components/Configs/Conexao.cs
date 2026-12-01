
using MySql.Data.MySqlClient;

namespace AppWebDouglas.Components.Configs
{
    public class Conexao
    {
        private readonly string _connectionString;

        public Conexao(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("MySqlConnection")
                ?? throw new Exception(
                    "Conexão MySqlConnection não encontrada no appsettings.json."
                );
        }

        // Cria e abre uma conexão com o banco
        public MySqlConnection GetConnection()
        {
            try
            {
                MySqlConnection conn =
                    new MySqlConnection(_connectionString);

                conn.Open();

                return conn;
            }
            catch (MySqlException ex)
            {
                throw new Exception(
                    "Erro ao conectar ao banco de dados MySQL: "
                    + ex.Message, ex);
            }
        }

        // Cria um comando SQL
        public MySqlCommand CreateCommand(
            string query,
            MySqlConnection? conn = null)
        {
            bool novaConexao = conn == null;

            conn ??= GetConnection();

            MySqlCommand comando =
                new MySqlCommand(query, conn);

            return comando;
        }
    }
}
