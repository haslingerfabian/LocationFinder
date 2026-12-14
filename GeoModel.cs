using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LocationFinder
{
    public class GeoModel
    {
        [JsonPropertyName("city")]
        public string City { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("ip")]
        public string Ip { get; set; }

        [JsonPropertyName("timezone")]
        public string Timezone { get; set; }

        [JsonPropertyName("country_code")]
        public string Country_code { get; set; }

        [JsonPropertyName("latitude")]
        public string latitude { get; set; }

        [JsonPropertyName("longitude")]
        public string longitude { get; set; }

    }
}
