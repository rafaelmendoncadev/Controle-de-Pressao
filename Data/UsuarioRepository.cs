using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using Controle_de_Pressão.Models;
using BCrypt.Net;

namespace Controle_de_Pressão.Data
{
    public class UsuarioRepository
    {
        private readonly string _connectionString;
        private readonly string _databasePath;

        public UsuarioRepository()
        {
            _databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
                                        "ControlePressao", "usuarios.db");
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

                string createTableSql = @"
                    CREATE TABLE IF NOT EXISTS Usuarios (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nome TEXT NOT NULL,
                        Email TEXT NOT NULL UNIQUE,
                        Senha TEXT NOT NULL,
                        DataNascimento TEXT NOT NULL,
                        DataCadastro TEXT NOT NULL
                    )";

                using var command = new SQLiteCommand(createTableSql, connection);
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao inicializar banco de dados de usuários: {ex.Message}", ex);
            }
        }

        public void Insert(Usuario usuario)
        {
            try
            {
                // Verificar se email já existe
                if (EmailJaExiste(usuario.Email))
                {
                    throw new Exception("Este email já está cadastrado no sistema.");
                }

                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = @"
                    INSERT INTO Usuarios (Nome, Email, Senha, DataNascimento, DataCadastro)
                    VALUES (@nome, @email, @senha, @dataNascimento, @dataCadastro)";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@nome", usuario.Nome);
                command.Parameters.AddWithValue("@email", usuario.Email.ToLower());
                command.Parameters.AddWithValue("@senha", BCrypt.Net.BCrypt.HashPassword(usuario.Senha));
                command.Parameters.AddWithValue("@dataNascimento", usuario.DataNascimento.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@dataCadastro", usuario.DataCadastro.ToString("yyyy-MM-dd HH:mm:ss"));

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao cadastrar usuário: {ex.Message}", ex);
            }
        }

        public Usuario? Autenticar(string email, string senha)
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT * FROM Usuarios WHERE Email = @email";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@email", email.ToLower());
                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    var senhaHash = reader["Senha"].ToString();
                    if (BCrypt.Net.BCrypt.Verify(senha, senhaHash))
                    {
                        return MapearUsuario(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao autenticar usuário: {ex.Message}", ex);
            }

            return null;
        }

        public Usuario? GetById(int id)
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT * FROM Usuarios WHERE Id = @id";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);
                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return MapearUsuario(reader);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao consultar usuário: {ex.Message}", ex);
            }

            return null;
        }

        public List<Usuario> GetAll()
        {
            var usuarios = new List<Usuario>();

            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT * FROM Usuarios ORDER BY Nome";

                using var command = new SQLiteCommand(sql, connection);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    usuarios.Add(MapearUsuario(reader));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao consultar usuários: {ex.Message}", ex);
            }

            return usuarios;
        }

        public bool EmailJaExiste(string email)
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT COUNT(*) FROM Usuarios WHERE Email = @email";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@email", email.ToLower());
                var count = Convert.ToInt32(command.ExecuteScalar());
                
                return count > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao verificar email: {ex.Message}", ex);
            }
        }

        public void Update(Usuario usuario)
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = @"
                    UPDATE Usuarios 
                    SET Nome = @nome, Email = @email, DataNascimento = @dataNascimento
                    WHERE Id = @id";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@id", usuario.Id);
                command.Parameters.AddWithValue("@nome", usuario.Nome);
                command.Parameters.AddWithValue("@email", usuario.Email.ToLower());
                command.Parameters.AddWithValue("@dataNascimento", usuario.DataNascimento.ToString("yyyy-MM-dd"));

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao atualizar usuário: {ex.Message}", ex);
            }
        }

        public void AlterarSenha(int usuarioId, string novaSenha)
        {
            try
            {
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();

                string sql = "UPDATE Usuarios SET Senha = @senha WHERE Id = @id";

                using var command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@id", usuarioId);
                command.Parameters.AddWithValue("@senha", BCrypt.Net.BCrypt.HashPassword(novaSenha));

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao alterar senha: {ex.Message}", ex);
            }
        }

        private Usuario MapearUsuario(SQLiteDataReader reader)
        {
            return new Usuario
            {
                Id = Convert.ToInt32(reader["Id"]),
                Nome = reader["Nome"].ToString() ?? string.Empty,
                Email = reader["Email"].ToString() ?? string.Empty,
                Senha = reader["Senha"].ToString() ?? string.Empty,
                DataNascimento = DateTime.Parse(reader["DataNascimento"].ToString() ?? DateTime.Today.ToString()),
                DataCadastro = DateTime.Parse(reader["DataCadastro"].ToString() ?? DateTime.Now.ToString())
            };
        }
    }
}