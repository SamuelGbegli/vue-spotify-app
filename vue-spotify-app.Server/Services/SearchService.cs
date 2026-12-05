using DocumentFormat.OpenXml.Bibliography;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using vue_spotify_app.Classes;
using vue_spotify_app.Classes.APIData;

namespace vue_spotify_app.Server.Services
{
    public class SearchService
    {
        private readonly SpotifyAPIWrapper _spotifyAPIWrapper;

        public SearchService(SpotifyAPIWrapper spotifyAPIWrapper)
        {
            _spotifyAPIWrapper = spotifyAPIWrapper;
        }

        /// <summary>
        /// Method to search for items with Spotify.
        /// </summary>
        /// <param name="userID">The ID of the user making the request.</param>
        /// <param name="searchDTO">A DTO containing the user's search query.</param>
        /// <returns></returns>
        public async Task<List<SearchResultViewModel>> Search(User user, SearchDTO searchDTO)
        {
            // Stores items to be returned to the client
            var results = new List<SearchResultViewModel>();
            var tracks = new List<TrackViewModel>();
            // Used to create the query sent to Spotify
            var query = new StringBuilder();

            // Adds query value if not empty
            if (!string.IsNullOrWhiteSpace(searchDTO.Query)) query.Append($"{searchDTO.Query} ");
            // Adds artist value if not empty
            if (!string.IsNullOrWhiteSpace(searchDTO.Artist)) query.Append($"artist:{searchDTO.Artist} ");
            // Adds album value if not empty
            if (!string.IsNullOrWhiteSpace(searchDTO.Album)) query.Append($"album:{searchDTO.Album} ");
            // Adds track value if not empty
            if (!string.IsNullOrWhiteSpace(searchDTO.Track)) query.Append($"track:{searchDTO.Track} ");
            // Adds year value if not empty
            if (!string.IsNullOrWhiteSpace(searchDTO.Year)) query.Append($"year:{searchDTO.Year} ");
            // Adds ISRC value if not empty
            if (!string.IsNullOrWhiteSpace(searchDTO.ISRC)) query.Append($"isrc:{searchDTO.ISRC} ");
            // Adds genre value if not empty
            if (!string.IsNullOrWhiteSpace(searchDTO.Genre)) query.Append($"genre:{searchDTO.Genre} ");

            // Section if the user specified returning an album
            if (searchDTO.ItemTypes.Contains("album") || searchDTO.ItemTypes.IsNullOrEmpty())
            {
                // Adds UPC value if not empty
                if (!string.IsNullOrWhiteSpace(searchDTO.UPC)) query.Append($"upc:{searchDTO.UPC} ");
                // Adds new tag if set to true
                if (searchDTO.NewAlbums) query.Append("tag:new ");
                // Adds hipster tag if set to true
                if (searchDTO.HipsterAlbums) query.Append("tag:hipster ");
            }
            // Removes trailing blank space from query
            if (query.Length > 0) query.Remove(query.Length - 1, 1);

            // Combines all selected items into a single string; set to all if none are specified
            var types = searchDTO.ItemTypes.Any() ? string.Join(",", searchDTO.ItemTypes) : "album,artist,playlist,track,audiobook,show,episode";

            // Sends response to Spotify API
            var response = await _spotifyAPIWrapper.GetAsync<SearchQueryResult>(user.ID, $"search?q={query}&type={types}&limit=10&offset={searchDTO.Offset}");

            // Section for returning track information
            if (searchDTO.ItemTypes.Contains("track") || searchDTO.ItemTypes.Count == 0)
            {
                // Creates new view model
                var trackResults = new SearchResultViewModel
                {
                    ItemType = "track",
                    TotalItems = response.Tracks.total,
                    Page = searchDTO.Offset / 10 + 1,
                    Items = new List<object>()
                };

                foreach (var item in response.Tracks.items)
                {
                    // Converts track API response into view model
                    var trackViewModel = new TrackViewModel
                    {
                        Name = item.name,
                        ExternalURL = item.external_urls.spotify,
                        AlbumName = item.album.name,
                        AlbumCover = item.album.images.FirstOrDefault()?.url ?? "",
                        AlbumExternalURL = item.album.external_urls.spotify,
                        Length = item.duration_ms,
                        ID = item.id,
                        Artists = item.artists.Select(a => new ArtistViewModel
                        {
                            ID = a.id,
                            Name = a.name,
                            ExternalURL = a.external_urls.spotify,
                            Index = item.artists.IndexOf(a)
                        }).ToList()
                    };

                   trackResults.Items.Add(trackViewModel);
                }
                // Adds view model to results
                results.Add(trackResults);
            }

            // Section for returning album information
            if (searchDTO.ItemTypes.Contains("album") || searchDTO.ItemTypes.Count == 0)
            {
                // Creates new view model
                var albumResults = new SearchResultViewModel
                {
                    ItemType = "album",
                    TotalItems = response.Albums.total,
                    Page = searchDTO.Offset / 10 + 1,
                    Items = new List<object>()
                };

                foreach(var item in response.Albums.items)
                {
                    // Converts track API response into view model
                    albumResults.Items.Add(new AlbumViewModel
                    {
                        ID = item.id,
                        Name = item.name,
                        AlbumType = item.album_type,
                        Artists = item.artists.Select(a => new ArtistViewModel
                        {
                            ID = a.id,
                            Name = a.name,
                            ExternalURL = a.external_urls.spotify,
                            Index = item.artists.IndexOf(a)
                        }).ToList(),
                        ExternalURL = item.external_urls.spotify,
                        ImageURL = item.images.FirstOrDefault()?.url ?? "",
                        NumberOfTracks = item.total_tracks,
                        ReleaseDate = item.release_date
                    });
                }
                // Adds view model to results
                results.Add(albumResults);
            }


            // Section for returning artist information
            if (searchDTO.ItemTypes.Contains("artist") || searchDTO.ItemTypes.Count == 0)
            {
                // Creates new view model
                var aritstResults = new SearchResultViewModel
                {
                    ItemType = "artist",
                    TotalItems = response.Artists.total,
                    Page = searchDTO.Offset / 10 + 1,
                    Items = new List<object>()
                };

                foreach (var item in response.Artists.items)
                {
                    // Converts track API response into view model
                    aritstResults.Items.Add(new ArtistViewModel
                    {
                        ID = item.id,
                        Name = item.name,
                        ExternalURL = item.external_urls.spotify,
                        ImageLink = item.images.FirstOrDefault()?.url ?? null
                    });
                }
                // Adds view model to results
                results.Add(aritstResults);
            }

            // Section for returning playlist information
            if (searchDTO.ItemTypes.Contains("playlist") || searchDTO.ItemTypes.Count == 0)
            {
                // Creates new view model
                var playlistResults = new SearchResultViewModel
                {
                    ItemType = "playlist",
                    TotalItems = response.Playlists.total,
                    Page = searchDTO.Offset / 10 + 1,
                    Items = new List<object>()
                };

                foreach (var item in response.Playlists.items)
                {
                    // Converts track API response into view model
                    if(item != null) playlistResults.Items.Add(new PlaylistViewModel
                    {
                        ID = item.id,
                        Name = item.name,
                        ExternalURL = item.external_urls.spotify,
                        ImageLink = item.images.FirstOrDefault()?.url ?? null,
                        NumberOfTracks = item.items.total,
                        OwnerLink = item.owner.external_urls.spotify,
                        OwnerName = item.owner.display_name,
                        IsUserMadePlaylist = item.owner.id == user.SpotifyUserID
                    });
                }
                // Adds view model to results
                results.Add(playlistResults);
            }

            // Section for returning show information
            if (searchDTO.ItemTypes.Contains("show") || searchDTO.ItemTypes.Count == 0)
            {
                // Creates new view model
                var showResults = new SearchResultViewModel
                {
                    ItemType = "show",
                    TotalItems = response.Shows.total,
                    Page = searchDTO.Offset / 10 + 1,
                    Items = new List<object>()
                };

                foreach (var item in response.Shows.items)
                {
                    // Converts track API response into view model
                    showResults.Items.Add(new ShowViewModel
                    {
                        ID = item.id,
                        Name = item.name,
                        TotalEpisodes = item.total_episodes,
                        Description = item.description,
                        ImageLink = item.images.FirstOrDefault()?.url ?? "",
                        Publisher = item.publisher
                    });
                }
                // Adds view model to results
                results.Add(showResults);
            }

            // Section for returning episode information
            if (searchDTO.ItemTypes.Contains("episode") || searchDTO.ItemTypes.Count == 0)
            {
                // Creates new view model
                var episodeResults = new SearchResultViewModel
                {
                    ItemType = "episode",
                    TotalItems = response.Episodes.total,
                    Page = searchDTO.Offset / 10 + 1,
                    Items = new List<object>()
                };

                foreach (var item in response.Episodes.items)
                {
                    // Converts track API response into view model
                    episodeResults.Items.Add(new EpisodeViewModel
                    {
                        ID = item.id,
                        Name = item.name,
                        Description = item.description,
                        ImageLink = item.images.FirstOrDefault()?.url ?? "",
                        Duration = item.duration_ms
                    });
                }
                // Adds view model to results
                results.Add(episodeResults);
            }

            // Section for returning audiobook information
            if (searchDTO.ItemTypes.Contains("audiobook") || searchDTO.ItemTypes.Count == 0)
            {
                // Creates new view model
                var audiobookReults = new SearchResultViewModel
                {
                    ItemType = "audiobook",
                    TotalItems = response.Audiobooks.total,
                    Page = searchDTO.Offset / 10 + 1,
                    Items = new List<object>()
                };

                foreach (var item in response.Audiobooks.items)
                {
                    // Converts track API response into view model
                    audiobookReults.Items.Add(new AudiobookViewModel
                    {
                        ID = item.id,
                        Name = item.name,
                        Authors = item.authors.Select(a => a.name).ToList(),
                        Narrators = item.narrators.Select(n => n.name).ToList(),
                        Description = item.description,
                        ImageLink = item.images.FirstOrDefault()?.url ?? ""
                    });
                }
                // Adds view model to results
                results.Add(audiobookReults);
            }
            return results;
        }
    }
}
