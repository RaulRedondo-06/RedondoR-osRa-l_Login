using System.Data;
using UnityEngine;
using Mono.Data.Sqlite;

public class SQLiteDB : MonoBehaviour
{
    private IDbConnection db;

    void Start()
    {
        string path = "URI=file:" + Application.persistentDataPath + "/Users.sqlite";
        db = new SqliteConnection(path);
        db.Open();

        IDbCommand cmd = db.CreateCommand();
        cmd.CommandText =
            "CREATE TABLE IF NOT EXISTS Users (" +
            "UserID INTEGER PRIMARY KEY AUTOINCREMENT, " +
            "Username TEXT UNIQUE, " +
            "Password TEXT)";
        cmd.ExecuteNonQuery();
    }

    void OnDestroy()
    {
        db.Close();
    }

    public string Register(string user, string pass)
    {
        if (pass.Length < 8)
            return "Password mínim 8 caràcters";

        try
        {
            IDbCommand cmd = db.CreateCommand();
            cmd.CommandText =
                "INSERT INTO Users (Username, Password) VALUES ('" + user + "','" + pass + "')";
            cmd.ExecuteNonQuery();

            return "Registre correcte";
        }
        catch
        {
            return "Usuari ja existeix";
        }
    }

    public string Login(string user, string pass)
    {
        IDbCommand cmd = db.CreateCommand();
        cmd.CommandText =
            "SELECT Password FROM Users WHERE Username='" + user + "'";

        IDataReader reader = cmd.ExecuteReader();

        if (!reader.Read())
            return "Usuari no trobat";

        if (reader.GetString(0) != pass)
            return "Contrasenya incorrecta";

        return "OK";
    }
}

