using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

public class MongoFixture
{
    public IMongoDatabase Database { get; }

    public MongoFixture()
    {
        var configuration =
            new ConfigurationBuilder()
                .AddJsonFile(
                    "appsettings.json")
                .Build();

        var connectionString =
            configuration[
                "MongoSettings:ConnectionString"];

        var databaseName =
            configuration[
                "MongoSettings:DatabaseName"];

        var client =
            new MongoClient(
                connectionString);

        Database =
            client.GetDatabase(
                databaseName);
    }
}