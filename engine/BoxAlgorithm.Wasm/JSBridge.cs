using System.Runtime.Versioning;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Runtime.InteropServices.JavaScript;
using Packing;

[SupportedOSPlatform("browser")]
public static partial class JSBridge
{
    [JSExport]
    public static string Pack(string inputJson)
    {
        var request = JsonSerializer.Deserialize(inputJson, PackJsonSerializerContext.Default.PackRequest)
            ?? throw new ArgumentException("Packing input must be a JSON object.");

        if (request.Box is null)
        {
            throw new ArgumentException("Packing input must include a box.");
        }

        if (request.Items is null)
        {
            throw new ArgumentException("Packing input must include an items array.");
        }

        var items = request.Items.Select((item, index) =>
        {
            if (string.IsNullOrWhiteSpace(item.Id))
            {
                throw new ArgumentException($"Item at index {index} must include a non-empty id.");
            }

            return new PackingItem(item.Id, new Dimensions(item.X, item.Y, item.Z));
        }).ToList();

        var algorithm = new BoxAlgorithm(
            new Dimensions(request.Box.X, request.Box.Y, request.Box.Z),
            items);
        var success = algorithm.RunPack();
        var path = success ? algorithm.GetPackingPath() : Array.Empty<PackingPathStep>();

        return JsonSerializer.Serialize(
            new PackResponse(success, path),
            PackJsonSerializerContext.Default.PackResponse);
    }
}

internal sealed record PackRequest(BoxInput? Box, List<ItemInput>? Items);
internal sealed record BoxInput(double X, double Y, double Z);
internal sealed record ItemInput(double X, double Y, double Z, string? Id);
internal sealed record PackResponse(bool Success, IReadOnlyList<PackingPathStep> Path);

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(PackRequest))]
[JsonSerializable(typeof(PackResponse))]
internal partial class PackJsonSerializerContext : JsonSerializerContext
{
}
