using System;
using System.Collections.Generic;
using System.Text;

namespace vue_spotify_app.Classes.APIData
{
    public abstract class QueryResult
    {
        public string href { get; set; }
        public int limit { get; set; }
        public string next { get; set; }
        public int offset { get; set; }
        public string previous { get; set; }
        public int total { get; set; }
    }
}
