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
        string jsontext = File.ReadAllText("appsettings.json");
        AppSettings data = JsonSerializer.Deserialize<AppSettings>(jsontext);

        string clientID = data.Spotify.clientID;
        string clientSecret = data.Spotify.clientSec;
        

    }

    public class AppSettings
    {
        string SpotifyData Spotify { get; set; }
    }

    public class SpotifyData
    {
        string clientID { get; set; };
        string clientSec { get; set; }
    }
}
