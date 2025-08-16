
using Microsoft.Data.SqlClient;

public class Conexao

{

    public SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\raul.oliveira1\\Documents\\banco de dados no visual stuios\\meu banco.mdf\";Integrated Security=True;Connect Timeout=30;Encrypt=True");

    public void Conectar()

    {

        conn.Open();

    }

    public void Desconectar()

    {

        conn.Close();

    }

}
