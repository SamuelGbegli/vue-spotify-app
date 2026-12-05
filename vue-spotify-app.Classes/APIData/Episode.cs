using static System.Net.Mime.MediaTypeNames;

namespace vue_spotify_app.Classes.APIData
{
    public class Episode
    {
        public string audio_preview_url { get; set; }

        public string description { get; set; }

        public string html_description { get; set; }

        public int duration_ms { get; set; }

        public bool @explicit { get; set; }

        public ExternalUrls external_urls { get; set; }

        public string href { get; set; }

        public string id { get; set; }

        public List<Image> images { get; set; }

        public bool is_externally_hosted { get; set; }

        public bool is_playable { get; set; }

        public string language { get; set; }

        public List<string> languages { get; set; }

        public string name { get; set; }

        public string release_date { get; set; }

        public string release_date_precision { get; set; }

        public ResumePoint resume_point { get; set; }

        public string type { get; set; }

        public string uri { get; set; }

        public Restrictions restrictions { get; set; }
    }
}