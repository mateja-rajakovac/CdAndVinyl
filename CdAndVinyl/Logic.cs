using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.IO;

namespace CdAndVinyl
{
    public class Logic
    {
        public static List<Medium> collection = new List<Medium>();
        public static string folder_path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files");
        public static string file_path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "jsonSaved.json");


        public static bool check_space(string type, string artist, string title)
        {
            List<string> user_input = new List<string>() {type, artist, title};

            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(artist) || string.IsNullOrWhiteSpace(title))
                {
                    return true;
                }

            if (user_input.Any(s => s.Length >= 50))
                {
                    return true;
                }

            else
            {
                return false;
            }
        }

        public static bool check_mediumtype(string type)
        {
            List<string> medium_type = new List<string>() { "cd", "vinyl" };
            string type_lower = type.ToLower();

            if (medium_type.Contains(type_lower))
            {
                return true;
            }

            else
            {
                return false;
            }

        }

        public static void new_medium(Medium m)
        {
            collection.Add(m);
            json_serialize();
        }

        private static void json_serialize()
        {
            Directory.CreateDirectory(folder_path);
            var options = new JsonSerializerOptions();
            options.WriteIndented = true;
            string json = JsonSerializer.Serialize(collection, options);
            File.WriteAllText(file_path, json);
        }

        public static List<Medium> json_deserialize()
        {
            List<Medium> default_value = new List<Medium>();

            if (!File.Exists(file_path))
            {
                return default_value;
            }

            string collection_json = File.ReadAllText(file_path);

            if (File.Exists(file_path))
            {
                return JsonSerializer.Deserialize<List<Medium>>(collection_json) ?? new List<Medium>();
            }

            if (string.IsNullOrWhiteSpace(collection_json))
            {
                return default_value;
            }
            else
            {
                return default_value;
            }

        }

        public static void delete_file()
        {
            if (File.Exists(file_path))
            {
                File.Delete(file_path);
            }

        }





    }
}
