using MySql.Data.MySqlClient;

public static class Db
{
    public static string str = "server=localhost;port=3306;database=mydb;user=root;password=root;";
    public static MySqlConnection Get() => new MySqlConnection(str);
}