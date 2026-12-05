using System;
using System.Collections.Generic;
using System.Text;

namespace vue_spotify_app.Classes
{
    public class AudiobookViewModel
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public List<string> Authors { get; set; }
        public List<string> Narrators { get; set; }
        public string Description { get; set; }
        public string ImageLink { get; set; }
    }
}
