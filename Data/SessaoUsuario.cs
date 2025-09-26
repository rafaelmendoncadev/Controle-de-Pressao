using Controle_de_Pressão.Models;
using System;

namespace Controle_de_Pressão.Data
{
    public static class SessaoUsuario
    {
        // Inicializa com um usuário padrão para remover necessidade de login
        static SessaoUsuario()
        {
            UsuarioLogado = new Usuario
            {
                Id = 1,
                Nome = "Usuário",
                Email = string.Empty,
                Senha = string.Empty,
                DataNascimento = DateTime.Today,
                DataCadastro = DateTime.Now
            };
        }

        public static Usuario? UsuarioLogado { get; private set; }
        public static bool IsLogado => UsuarioLogado != null;

        public static void Login(Usuario usuario)
        {
            UsuarioLogado = usuario;
        }

        public static void Logout()
        {
            // Mantém comportamento: permite limpar sessão quando necessário
            UsuarioLogado = null;
        }

        public static int GetUsuarioId()
        {
            return UsuarioLogado?.Id ?? 1; // retorna 1 por padrão
        }

        public static string GetNomeUsuario()
        {
            return UsuarioLogado?.Nome ?? "Usuário";
        }
    }
}