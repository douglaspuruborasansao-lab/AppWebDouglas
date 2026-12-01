
using AppWebDouglas.Components.Configs;
using AppWebDouglas.Model;
using MySql.Data.MySqlClient;

namespace AppWebDouglas.DAO
{
    public class ProcessoDAO
    {
        private readonly Conexao _conexao;

        public ProcessoDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        // LISTAR PROCESSOS
        public List<Processo> Listar()
        {
            var lista = new List<Processo>();

            using var con = _conexao.GetConnection();

            const string sql = @"SELECT * FROM processos";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;

            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                lista.Add(MapearProcesso(leitor));
            }

            return lista;
        }

        // BUSCAR PROCESSO PELO ID
        public Processo? ObterPorId(int id)
        {
            using var con = _conexao.GetConnection();

            const string sql = @"SELECT id_pro, numero_pro,
                data_pro, interessado_pro, assunto_pro,
                descricao_pro, situacao_pro
                FROM processos
                WHERE id_pro = @id";

            using var comando = con.CreateCommand();

            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@id", id);

            using var leitor = comando.ExecuteReader();

            if (!leitor.Read())
            {
                return null;
            }

            return MapearProcesso(leitor);
        }

        // CADASTRAR PROCESSO
        public void Inserir(Processo processo)
        {
            using var con = _conexao.GetConnection();

            const string sql = @"INSERT INTO processos
                (numero_pro, data_pro, interessado_pro,
                assunto_pro, descricao_pro, situacao_pro)
                VALUES
                (@numero, @data, @interessado,
                @assunto, @descricao, @situacao)";

            using var comando = con.CreateCommand();

            comando.CommandText = sql;

            comando.Parameters.AddWithValue("@numero",
                processo.Numero);

            comando.Parameters.AddWithValue("@data",
                processo.Data.HasValue
                ? processo.Data.Value
                : DBNull.Value);

            comando.Parameters.AddWithValue("@interessado",
                processo.Interessado);

            comando.Parameters.AddWithValue("@assunto",
                processo.Assunto);

            comando.Parameters.AddWithValue("@descricao",
                processo.Descricao);

            comando.Parameters.AddWithValue("@situacao",
                processo.Situacao);

            comando.ExecuteNonQuery();
        }

        // ATUALIZAR PROCESSO
        public void Atualizar(Processo processo)
        {
            using var con = _conexao.GetConnection();

            const string sql = @"UPDATE processos
                SET numero_pro = @numero,
                    data_pro = @data,
                    interessado_pro = @interessado,
                    assunto_pro = @assunto,
                    descricao_pro = @descricao,
                    situacao_pro = @situacao
                WHERE id_pro = @id";

            using var comando = con.CreateCommand();

            comando.CommandText = sql;

            comando.Parameters.AddWithValue("@numero",
                processo.Numero);

            comando.Parameters.AddWithValue("@data",
                processo.Data.HasValue
                ? processo.Data.Value
                : DBNull.Value);

            comando.Parameters.AddWithValue("@interessado",
                processo.Interessado);

            comando.Parameters.AddWithValue("@assunto",
                processo.Assunto);

            comando.Parameters.AddWithValue("@descricao",
                processo.Descricao);

            comando.Parameters.AddWithValue("@situacao",
                processo.Situacao);

            comando.Parameters.AddWithValue("@id",
                processo.Id);

            comando.ExecuteNonQuery();
        }

        // EXCLUIR PROCESSO
        public void Excluir(int id)
        {
            using var con = _conexao.GetConnection();

            const string sql =
                "DELETE FROM processos WHERE id_pro = @id";

            using var comando = con.CreateCommand();

            comando.CommandText = sql;

            comando.Parameters.AddWithValue("@id", id);

            comando.ExecuteNonQuery();
        }

        // MAPEAR DADOS DO BANCO
        private static Processo MapearProcesso(
            MySqlDataReader leitor)
        {
            return new Processo
            {
                Id = leitor.GetInt32("id_pro"),

                Numero = DAOHelper.GetString(
                    leitor, "numero_pro"),

                Data = DAOHelper.GetDateTime(
                    leitor, "data_pro"),

                Interessado = DAOHelper.GetString(
                    leitor, "interessado_pro"),

                Assunto = DAOHelper.GetString(
                    leitor, "assunto_pro"),

                Descricao = DAOHelper.GetString(
                    leitor, "descricao_pro"),

                Situacao = DAOHelper.GetString(
                    leitor, "situacao_pro")
            };
        }
    }
}
