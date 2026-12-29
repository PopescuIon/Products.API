using System.Text.Json.Serialization;

namespace BusinessLogicLayer.Enums;

/// <summary>
/// The allowed product categories. The names match the values stored in the MySQL Category column
/// and are sent as strings in JSON.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<CategoryOptions>))]
public enum CategoryOptions
{
    Electronics, 
    Furniture,
    HomeAppliances,
    Accessories,
}
