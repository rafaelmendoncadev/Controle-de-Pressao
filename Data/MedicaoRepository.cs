using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using Controle_de_Pressão.Models;

namespace Controle_de_Pressão.Data
{
    public class MedicaoRepository
    {
        private readonly string _connectionString;
        private readonly string _databasePath;

        public MedicaoRepository()
        {
            _databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
                                        "ControlePressao", "medicoes.db");
            _connectionString = $"Data Source={_databasePath}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                // Criar diretório se não existir
                var directory = Path.GetDirectoryName(_databasePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                // Verificar se a tabela existe e tem a estrutura antiga
                string checkTableSql = "SELECT name FROM sqlite_master WHERE type='table' AND name='Medicoes'";
                using var checkCommand = new SQLiteCommand(checkTableSql, connection);
                var tableExists = checkCommand.ExecuteScalar() != null;

                if (tableExists)
                {
                    // Verificar se a coluna UsuarioId existe
                    string checkColumnSql = "PRAGMA table_info(Medicoes)";
                    using var columnCommand = new SQLiteCommand(checkColumnSql, connection);
                    using var reader = columnCommand.ExecuteReader();
                    
                    bool hasUsuarioId = false;
                    bool hasTipo = false;
                    
                    while (reader.Read())
                    {
                        var columnName = reader["name"].ToString();
                        if (columnName == "UsuarioId") hasUsuarioId = true;
                        if (columnName == "Tipo") hasTipo = true;
                    }
                    
                    reader.Close();

                    if (!hasUsuarioId || !hasTipo)
                    {
                        // Migrar tabela existente
                        MigrarTabela(connection);
                    }
                }
                else
                {
                    // Criar nova tabela
                    CriarTabela(connection);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao inicializar banco de dados: {ex.Message}", ex);
            }
        }

        private void CriarTabela(SQLiteConnection connection)
        {
            string createTableSql = @"
                CREATE TABLE Medicoes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UsuarioId INTEGER NOT NULL,
                    Tipo INTEGER NOT NULL,
                    PressaoSistolica INTEGER,
                    PressaoDiastolica INTEGER,
                    ValorGlicose DECIMAL,
                    Peso DECIMAL,
                    Altura DECIMAL,
                    DataHora TEXT NOT NULL,
                    Observacoes TEXT
                )";

            using var command = new SQLiteCommand(createTableSql, connection);
            command.ExecuteNonQuery();
        }

        private void MigrarTabela(SQLiteConnection connection)
        {
            // Renomear tabela antiga
            string renameTableSql = "ALTER TABLE Medicoes RENAME TO Medicoes_Old";
            using var renameCommand = new SQLiteCommand(renameTableSql, connection);
            renameCommand.ExecuteNonQuery();

            // Criar nova tabela
            CriarTabela(connection);

            // Migrar dados (assumindo UsuarioId = 1 para dados existentes)
            string migrateSql = @"
                INSERT INTO Medicoes (UsuarioId, Tipo, PressaoSistolica, PressaoDiastolica, DataHora, Observacoes)
                SELECT 1, 0, PressaoSistolica, PressaoDiastolica, DataHora, Observacoes
                FROM Medicoes_Old";

            using var migrateCommand = new SQLiteCommand(migrateSql, connection);
            migrateCommand.ExecuteNonQuery();

            // Remover tabela antiga
            string dropOldTableSql = "DROP TABLE Medicoes_Old";
            using var dropCommand = new SQLiteCommand(dropOldTableSql, connection);
            dropCommand.ExecuteNonQuery();
        }

        public void Insert(Medicao medicao)
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = @"
                    INSERT INTO Medicoes (UsuarioId, Tipo, PressaoSistolica, PressaoDiastolica, ValorGlicose, Peso, Altura, DataHora, Observacoes)
                    VALUES (@usuarioId, @tipo, @sistolica, @diastolica, @glicose, @peso, @altura, @dataHora, @observacoes)";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@usuarioId", medicao.UsuarioId);
                command.Parameters.AddWithValue("@tipo", (int)medicao.Tipo);
                command.Parameters.AddWithValue("@sistolica", medicao.PressaoSistolica?.ToString() ?? DBNull.Value.ToString());
                command.Parameters.AddWithValue("@diastolica", medicao.PressaoDiastolica?.ToString() ?? DBNull.Value.ToString());
                command.Parameters.AddWithValue("@glicose", medicao.ValorGlicose?.ToString() ?? DBNull.Value.ToString());
                command.Parameters.AddWithValue("@peso", medicao.Peso?.ToString() ?? DBNull.Value.ToString());
                command.Parameters.AddWithValue("@altura", medicao.Altura?.ToString() ?? DBNull.Value.ToString());
                command.Parameters.AddWithValue("@dataHora", medicao.DataHora.ToString("yyyy-MM-dd HH:mm:ss"));
                command.Parameters.AddWithValue("@observacoes", medicao.Observacoes ?? string.Empty);

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao salvar medição: {ex.Message}", ex);
            }
        }

        public void Update(Medicao medicao)
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = @"
                    UPDATE Medicoes 
                    SET Tipo = @tipo, PressaoSistolica = @sistolica, PressaoDiastolica = @diastolica, 
                        ValorGlicose = @glicose, Peso = @peso, Altura = @altura, 
                        DataHora = @dataHora, Observacoes = @observacoes
                    WHERE Id = @id AND UsuarioId = @usuarioId";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@id", medicao.Id);
                command.Parameters.AddWithValue("@usuarioId", medicao.UsuarioId);
                command.Parameters.AddWithValue("@tipo", (int)medicao.Tipo);
                command.Parameters.AddWithValue("@sistolica", medicao.PressaoSistolica?.ToString() ?? DBNull.Value.ToString());
                command.Parameters.AddWithValue("@diastolica", medicao.PressaoDiastolica?.ToString() ?? DBNull.Value.ToString());
                command.Parameters.AddWithValue("@glicose", medicao.ValorGlicose?.ToString() ?? DBNull.Value.ToString());
                command.Parameters.AddWithValue("@peso", medicao.Peso?.ToString() ?? DBNull.Value.ToString());
                command.Parameters.AddWithValue("@altura", medicao.Altura?.ToString() ?? DBNull.Value.ToString());
                command.Parameters.AddWithValue("@dataHora", medicao.DataHora.ToString("yyyy-MM-dd HH:mm:ss"));
                command.Parameters.AddWithValue("@observacoes", medicao.Observacoes ?? string.Empty);

                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected == 0)
                {
                    throw new Exception("Registro não encontrado ou você não tem permissão para editá-lo.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao atualizar medição: {ex.Message}", ex);
            }
        }

        public void Delete(int id, int usuarioId)
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "DELETE FROM Medicoes WHERE Id = @id AND UsuarioId = @usuarioId";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@usuarioId", usuarioId);

                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected == 0)
                {
                    throw new Exception("Registro não encontrado ou você não tem permissão para excluí-lo.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao excluir medição: {ex.Message}", ex);
            }
        }

        public Medicao? GetById(int id, int usuarioId)
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT * FROM Medicoes WHERE Id = @id AND UsuarioId = @usuarioId";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@usuarioId", usuarioId);
                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return MapearMedicao(reader);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao consultar medição: {ex.Message}", ex);
            }

            return null;
        }

        public List<Medicao> GetByUsuario(int usuarioId)
        {
            var medicoes = new List<Medicao>();

            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT * FROM Medicoes WHERE UsuarioId = @usuarioId ORDER BY DataHora DESC";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@usuarioId", usuarioId);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    medicoes.Add(MapearMedicao(reader));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao consultar medições: {ex.Message}", ex);
            }

            return medicoes;
        }

        public List<Medicao> GetByUsuarioETipo(int usuarioId, TipoMedicao tipo)
        {
            var medicoes = new List<Medicao>();

            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT * FROM Medicoes WHERE UsuarioId = @usuarioId AND Tipo = @tipo ORDER BY DataHora DESC";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@usuarioId", usuarioId);
                command.Parameters.AddWithValue("@tipo", (int)tipo);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    medicoes.Add(MapearMedicao(reader));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao consultar medições por tipo: {ex.Message}", ex);
            }

            return medicoes;
        }

        public Medicao? GetUltimaPorTipo(int usuarioId, TipoMedicao tipo)
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT * FROM Medicoes WHERE UsuarioId = @usuarioId AND Tipo = @tipo ORDER BY DataHora DESC LIMIT 1";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@usuarioId", usuarioId);
                command.Parameters.AddWithValue("@tipo", (int)tipo);
                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return MapearMedicao(reader);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao consultar última medição: {ex.Message}", ex);
            }

            return null;
        }

        public List<Medicao> GetAll()
        {
            var medicoes = new List<Medicao>();

            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT * FROM Medicoes ORDER BY DataHora DESC";

                using var command = new SQLiteCommand(sql, connection);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    medicoes.Add(MapearMedicao(reader));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao consultar medições: {ex.Message}", ex);
            }

            return medicoes;
        }

        public Medicao? GetUltima()
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT * FROM Medicoes ORDER BY DataHora DESC LIMIT 1";

                using var command = new SQLiteCommand(sql, connection);
                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return MapearMedicao(reader);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao consultar última medição: {ex.Message}", ex);
            }

            return null;
        }

        public int GetTotalMedicoes()
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT COUNT(*) FROM Medicoes";

                using var command = new SQLiteCommand(sql, connection);
                return Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao contar medições: {ex.Message}", ex);
            }
        }

        public int GetTotalMedicoesPorUsuario(int usuarioId)
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT COUNT(*) FROM Medicoes WHERE UsuarioId = @usuarioId";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@usuarioId", usuarioId);
                return Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao contar medições do usuário: {ex.Message}", ex);
            }
        }

        private Medicao MapearMedicao(SQLiteDataReader reader)
        {
            return new Medicao
            {
                Id = Convert.ToInt32(reader["Id"]),
                UsuarioId = Convert.ToInt32(reader["UsuarioId"]),
                Tipo = (TipoMedicao)Convert.ToInt32(reader["Tipo"]),
                PressaoSistolica = reader["PressaoSistolica"] == DBNull.Value ? null : Convert.ToInt32(reader["PressaoSistolica"]),
                PressaoDiastolica = reader["PressaoDiastolica"] == DBNull.Value ? null : Convert.ToInt32(reader["PressaoDiastolica"]),
                ValorGlicose = reader["ValorGlicose"] == DBNull.Value ? null : Convert.ToDecimal(reader["ValorGlicose"]),
                Peso = reader["Peso"] == DBNull.Value ? null : Convert.ToDecimal(reader["Peso"]),
                Altura = reader["Altura"] == DBNull.Value ? null : Convert.ToDecimal(reader["Altura"]),
                DataHora = DateTime.Parse(reader["DataHora"].ToString() ?? DateTime.Now.ToString()),
                Observacoes = reader["Observacoes"] == DBNull.Value ? null : reader["Observacoes"].ToString()
            };
        }
    }
}