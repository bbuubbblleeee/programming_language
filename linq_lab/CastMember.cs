using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


public class CastMember
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("character")]
    public string Character { get; set; }

    [JsonIgnore]
    [JsonPropertyName("cast_id")]
    public int CastId { get; set; }

    [JsonIgnore]
    [JsonPropertyName("credit_id")]
    public string CreditId { get; set; }
}