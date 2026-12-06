using System.Text.Json;
using System.Text.Json.Serialization;
using SpeedCubeTimerAPI.Contracts.Enum;
using SpeedCubeTimerAPI.Contracts.Session;
using SpeedCubeTimerAPI.Contracts.Time;

namespace SpeedCubeTimerAPI.Tests.Unit;

public sealed class OptionalJsonTests
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };
    
    private static T Read<T>(string json) => JsonSerializer.Deserialize<T>(json, Options)!;
    
    [Fact]
    public void Missing_key_is_absent()
    {
        var request = Read<ResultUpdateRequest>("{}");

        Assert.False(request.Solution.IsPresent);
        Assert.False(request.MultiSolved.IsPresent);
        Assert.False(request.MultiAttempted.IsPresent);
    }

    [Fact]
    public void Explicit_null_is_present_with_null()
    {
        var request = Read<ResultUpdateRequest>("""{"solution":null}""");

        Assert.Equal((true, (string?)null), (request.Solution.IsPresent, request.Solution.Value));
        Assert.False(request.MultiSolved.IsPresent);
    }

    [Fact]
    public void Value_is_present_with_the_value()
    {
        var request = Read<ResultUpdateRequest>("""{"solution":"R U","multiSolved":3}""");

        Assert.Equal((true, "R U"), (request.Solution.IsPresent, request.Solution.Value));
        Assert.Equal((true, (int?)3), (request.MultiSolved.IsPresent, request.MultiSolved.Value));
    }

    [Fact]
    public void Optional_uses_the_enum_naming_of_the_options()
    {
        var request = Read<SessionUpdateRequest>("""{"event":"oneHanded"}""");

        Assert.False(request.Name.IsPresent);
        Assert.Equal(SessionEventDto.OneHanded, request.Event.Value);
    }
}