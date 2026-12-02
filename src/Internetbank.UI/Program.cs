namespace Internetbank.UI;
using MySql.Data.MySqlClient;
//using Dapper;
using System.Data;

class Program
{
    static void Main(string[] args)
    {
        string connectionString = File.ReadLines("../connectionString.txt").First();
        using IDbConnection connection = new MySqlConnection(connectionString);
    }
}
