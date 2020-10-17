using Newtonsoft.Json;

namespace ChuckNorris.Models
{
    public struct Joke
    {
        [JsonProperty("url")]
        public string Url { get; private set; }
        
        [JsonProperty("value")]
        public string Value { get; private set; }
    }
}