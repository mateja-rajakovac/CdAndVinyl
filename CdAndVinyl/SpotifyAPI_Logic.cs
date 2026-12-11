using SpotifyAPI.Web;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Text;

namespace CdAndVinyl
{
    public class SpotifService
    {
        public SpotifService()
        {
            var options = new JsonSerializerOptions();
            options.PropertyNameCaseInsensitive = true;
            string jsontext = File.ReadAllText("appsettings.json");
            AppSettings? data = JsonSerializer.Deserialize<AppSettings>(jsontext);
            

            string clientID = data?.SpotifyAPI?.clientID ?? throw new InvalidOperationException("");
            string clientSecret = data?.SpotifyAPI?.clientSec ?? throw new InvalidOperationException("");
        }


    }

    public class AppSettings
    {
        public SpotifyData? SpotifyAPI { get; set; }
    }

    public class SpotifyData
    {
        public string? clientID { get; set; }
        public string? clientSec { get; set; }
    }
}
