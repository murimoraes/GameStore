using System;
using System.Data.Common;
using Npgsql;
//using System.Data.SqlClient;

namespace GameStoreMVC.DAO
{
    public static class ConexaoBD
    {
        // POSTGRES (testes em casa)
        private static readonly string StrCon = Environment.GetEnvironmentVariable("GAMESTORE_CONNECTION_STRING")
            ?? throw new InvalidOperationException("Defina GAMESTORE_CONNECTION_STRING antes de iniciar o projeto.");
        public static readonly DbProviderFactory Fabrica = NpgsqlFactory.Instance;

        // SQL SERVER (apresentação) - altere apenas a fábrica; defina a string na variável de ambiente.
        //public static readonly DbProviderFactory Fabrica = SqlClientFactory.Instance;

        // retorna uma conexão aberta com o BD
        public static DbConnection GetConexao()
        {
            DbConnection conexao = Fabrica.CreateConnection();
            conexao.ConnectionString = StrCon;
            conexao.Open();
            return conexao;
        }
    }
}
