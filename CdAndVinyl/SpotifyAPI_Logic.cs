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
        SongData songData = new SongData();
        Logic Logic = new Logic();
        private string? user_choice_title = Logic.UserChoice;
        private static string? clientID;
        private static string? clientSecret;
        public SpotifService()
        {
            var options = new JsonSerializerOptions();
            options.PropertyNameCaseInsensitive = true;
            string jsontext = File.ReadAllText("appsettings.json");
            AppSettings? data = JsonSerializer.Deserialize<AppSettings>(jsontext);


            string clientID = data?.SpotifyAPI?.clientID ?? throw new InvalidOperationException("");
            string clientSecret = data?.SpotifyAPI?.clientSec ?? throw new InvalidOperationException("");
        }


         public async Task Auth()
        {
            var config = SpotifyClientConfig
                .CreateDefault()
                .WithAuthenticator(new ClientCredentialsAuthenticator(clientID, clientSecret));

            var Spotify = new SpotifyClient(config);
            await Get_Album(user_choice_title);
        }

        public async Task Get_Album(string album_choice)
        {
            var SearchReq = new SearchRequest(SearchRequest.Types.Album, album_choice);
        }



    }
    public class SongData
    {
        public string? first_album { get; set; }
        public string? first_album_artist { get; set; }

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
