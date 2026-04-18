using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MovieCatalog_BackendTestAutomation_Exam.Models
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public required string Msg { get; set; }

        [JsonPropertyName("movie")]
        public MovieDTO? Movie { get; set; } = new MovieDTO();
    }
}
