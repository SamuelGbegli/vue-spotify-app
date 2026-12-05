namespace vue_spotify_app.Classes.APIData
{
    public class AlbumQueryResult : QueryResult
    {
        public List<Album> items { get; set; } = new List<Album>();
    }
}