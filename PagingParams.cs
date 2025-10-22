using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TestCommonAPI
{
    public class PagingParams
    {
        [MaxLength(16384)]
        [JsonPropertyName("x-sc-continuation")] //change value to replicate the issue.
        [FromHeader(Name = "x-sc-continuation")]
        public string? ContinuationTokenHeader { get; init; } = null;
    }
}
