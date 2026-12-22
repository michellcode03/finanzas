using MongoDB.Driver;
using MongoDB.Bson;
using Finanzas.Domain;

namespace Finanzas.Infrastructure;

public class MongoDbContext
{
    //guardamo la conexion a la base de datos
    private string ConnectionString;
    //guardamos el nombre de la base de datos
    private string DatabaseName;
    //guardamos el cliente de la base de datos
    private MongoClient Client;


    //contructor de la class MongoDbContext
    public MongoDbContext(string connectionString, string databaseName)
    {
        ConnectionString = connectionString;
        DatabaseName = databaseName;
        //mandamos el cliente la conexion
        Client = new MongoClient(ConnectionString);

    }
}