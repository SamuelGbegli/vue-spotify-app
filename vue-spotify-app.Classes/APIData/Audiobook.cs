using static System.Net.Mime.MediaTypeNames;

namespace vue_spotify_app.Classes.APIData
{
    public class Audiobook
    {
        public List<Author> authors { get; set; }

        public List<string> available_markets { get; set; }

        public List<Copyright> copyrights { get; set; }

        public string description { get; set; }

        public string html_description { get; set; }

        public string edition { get; set; }

        public bool @explicit { get; set; }

        public ExternalUrls external_urls { get; set; }

        public string href { get; set; }

        public string id { get; set; }

        public List<Image> images { get; set; }

        public List<string> languages { get; set; }

        public string media_type { get; set; }

        public string name { get; set; }

        public List<Narrator> narrators { get; set; }

        public string publisher { get; set; }

        public string type { get; set; }

        public string uri { get; set; }

        public int total_chapters { get; set; }
    }
}