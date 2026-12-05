using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vue_spotify_app.Classes.APIData
{
    public class TrackQueryResult : QueryResult
    {
        public List<Track> items { get; set; } = new List<Track>();
    }
}
