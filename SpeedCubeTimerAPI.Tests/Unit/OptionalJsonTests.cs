using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using SpeedCubeTimerAPI.Contracts.Enum;
using SpeedCubeTimerAPI.Contracts.Optional;
using SpeedCubeTimerAPI.Contracts.Session;
using SpeedCubeTimerAPI.Contracts.Time;

namespace SpeedCubeTimerAPI.Tests.Unit;

public sealed class OptionalJsonTests
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { OptionalJson.SkipAbsent }}
    };
    
    [Fact]
    public void Absent_null_and_value_survive_a_round_trip()
    {
        const string json = """{"solution":null,"multiSolved":3}""";
        var request = JsonSerializer.Deserialize<ResultUpdateRequest>(json, Options)!;
        
        Assert.False(request.MultiAttempted.IsPresent);
        Assert.Equal((true, null), (request.Solution.IsPresent, request.Solution.Value));
        Assert.Equal((true, 3), (request.MultiSolved.IsPresent, request.MultiSolved.Value));
        
        Assert.Equal(json, JsonSerializer.Serialize(request, Options));
        Assert.Equal(request, JsonSerializer.Deserialize<ResultUpdateRequest>(json, Options));
    }

    [Fact]
    public void Optional_uses_the_enum_naming_of_the_options()
    {
        var request = JsonSerializer.Deserialize<SessionUpdateRequest>("""{"event":"oneHanded"}""", Options)!;
        
        Assert.False(request.Name.IsPresent);
        Assert.Equal(SessionEventDto.OneHanded, request.Event.Value);
        Assert.Equal("""{"event":"oneHanded"}""", JsonSerializer.Serialize(request, Options));
    }
}