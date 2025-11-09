using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


public class CrewMember
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("job")]
    public string Job { get; set; }

    [JsonPropertyName("department")]
    public string Department { get; set; }

    [JsonIgnore]
    [JsonPropertyName("credit_id")]
    public string CreditId { get; set; }
}