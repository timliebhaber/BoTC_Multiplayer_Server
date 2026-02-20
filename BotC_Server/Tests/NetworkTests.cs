using System.Numerics;
using BotC_Server.Assets.Enumerations;
using BotC_Server.Handlers;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using EventHandler = BotC_Server.Handlers.EventHandler;

namespace BotC_Server.Tests;
using Xunit;

public class NetworkTest
{
    public NetworkTest() {}
    [Fact]

    public void ConnectionTest()
    {
        // Arrange
        Guid socketId = Guid.NewGuid();
        var messageJSON = JObject.Parse(@"{
            ""data"": {
                ""role"": ""PLAYER"",
                ""name"": ""TestPlayer""
            }
        }");

        // Act
        ClientHandler.Login(socketId, messageJSON);

        // Assert
        // Überprüfe, ob der Client erfolgreich mit dem Server verbunden ist
        bool isConnected = ClientHandler.IsPlayer(socketId);
        Assert.True(isConnected, "Client konnte keine Verbindung zum Server herstellen.");
    }
    
    public void ValidationTest()
    {
        // Arrange
        Guid socketId = Guid.NewGuid();
        var messageJSON = JObject.Parse(@"{
            ""data"": {
                ""role"": ""PLAYER"",
                ""name"": ""TestPlayer""
            }
        }");

        // Act
        ClientHandler.Login(socketId, messageJSON);

        // Assert
        // Überprüfe, ob der Client erfolgreich mit dem Server verbunden ist
        bool isConnected = ClientHandler.IsPlayer(socketId);
        Assert.True(isConnected, "Client konnte keine Verbindung zum Server herstellen.");
    }

}

public class JsonValidationTests
{
    private readonly JSchema schema;

    public JsonValidationTests()
    {
        string schemaJson=File.ReadAllText("Assets/Schema/config/boardConfig.schema.json");

        schema = JSchema.Parse(schemaJson);
    }

    [Fact]
    public void ValidJson_ShouldPassValidation()
    {
        string validJson = File.ReadAllText("Assets/Configs/boardconfig.json");
        JObject jsonObject = JObject.Parse(validJson);

        bool isValid = jsonObject.IsValid(schema);

        Assert.True(isValid);
    }

    [Fact]
    public void InvalidJson_ShouldFailValidation()
    {
        string invalidJson = @"{ 'name': 'Jane', 'age': 'twenty' }";
        JObject jsonObject = JObject.Parse(invalidJson);

        bool isValid = jsonObject.IsValid(schema);

        Assert.False(isValid);
    }
}