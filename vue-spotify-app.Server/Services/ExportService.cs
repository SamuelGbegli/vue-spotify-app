using ClosedXML.Excel;
using Microsoft.IdentityModel.Tokens;
using vue_spotify_app.Classes;
using vue_spotify_app.Server.Data;

namespace vue_spotify_app.Server.Services
{
    public class ExportService
    {
        private readonly TrackService _trackService;
        private readonly DataContext _dataContext;

        public ExportService(TrackService trackService, DataContext dataContext)
        {
            _trackService = trackService;
            _dataContext = dataContext;
        }

        public async Task<byte[]> CreateTrackListSpreadsheet(User user, List<Guid> listIDs)
        {
            var workbook = new XLWorkbook();
            string[] headers =
            {
                "ID",
                "Track",
                "Artist(s)",
                "Album",
                "Length",
                "Date saved",
                "Last recorded play date",
                "In Liked Songs?"
            };

            foreach (var id in listIDs)
            {

                try
                {
                    var list = await _dataContext.TrackLists.FindAsync(id);
                    if (list != null && list.UserID == user.SpotifyUserID)
                    {
                        var worksheet = workbook.Worksheets.Add(list.Name);
                        WriteHeaders(worksheet, headers);
                        worksheet.Style.Alignment.WrapText = true;

                        worksheet.Column("A").Width = 32;
                        worksheet.Columns("B:D").Width = 40;
                        worksheet.Column("E").Width = 10;
                        worksheet.Columns("F:H").Width = 18;
                        worksheet.Column("E").Style.NumberFormat.Format = "m:ss";

                        var endReached = false;
                        int offset = 0;
                        int total = 0;

                        while (!endReached)
                        {
                            var tracks = await _trackService.GetTracksNew(
                                user.SpotifyUserID,
                                new TrackFilter(),
                                new List<int> { offset },
                                id,
                                200
                                );

                            if (tracks.Item2[0].TrackViewModels.IsNullOrEmpty())
                            {
                                total = tracks.Item1;
                                endReached = true;
                            }

                            else
                            {
                                for(int i = 1; i <= tracks.Item2[0].TrackViewModels.Count; i++)
                                {
                                    var track = tracks.Item2[0].TrackViewModels[i - 1];

                                    worksheet.Cell(i + offset + 1, 1).Value = track.ID;
                                    worksheet.Cell(i + offset + 1, 2).Value = track.Name;
                                    worksheet.Cell(i + offset + 1, 3).Value = string.Join(", ", track.Artists.Select(a => a.Name));
                                    worksheet.Cell(i + offset + 1, 4).Value = track.AlbumName;
                                    worksheet.Cell(i + offset + 1, 5).Value = TimeSpan.FromMilliseconds(track.Length).TotalDays;
                                    worksheet.Cell(i + offset + 1, 6).Value = track.DateSaved;
                                    worksheet.Cell(i + offset + 1, 7).Value = track.DateLastPlayed;
                                    worksheet.Cell(i + offset + 1, 8).Value = track.IsInLikedSongs;
                                }
                                offset += 200;
                            }
                        }

                        FormatSheet(worksheet, total + 1, headers.Length);
                    }

                }
                catch (Exception ex)
                {

                }

            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public async Task<byte[]> GetListsOfTracksByID(User user, List<string> trackIds, string listName = "List of tracks")
        {
            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(listName);
            string[] headers =
            {
                "#",
                "ID",
                "Name",
                "Artists",
                "Album",
                "Length"
            };
            WriteHeaders(worksheet, headers);
            worksheet.Style.Alignment.WrapText = true;

            worksheet.Column("A").Width = 10;
            worksheet.Column("B").Width = 32;
            worksheet.Columns("C:E").Width = 40;
            worksheet.Column("F").Width = 10;
            worksheet.Column("F").Style.NumberFormat.Format = "m:ss";

            for (int i = 0; i < trackIds.Count; i++)
            {
                var trackId = trackIds[i];
                if (trackId.StartsWith("https://open.spotify.com/track/"))
                {
                    trackId = trackId.Substring("https://open.spotify.com/track/".Length);
                    trackId = trackId.Split('?')[0];
                }
                if (trackId.StartsWith("spotify:track:"))
                {
                    trackId = trackId.Substring("spotify:track:".Length);
                }

                try
                {
                    var track = await _trackService.GetTrack(user.ID, trackId);
                    if (track != null)
                    {
                        worksheet.Cell(i + 2, 1).Value = i + 1;
                        worksheet.Cell(i + 2, 2).Value = track.ID;
                        worksheet.Cell(i + 2, 3).Value = track.Name;
                        worksheet.Cell(i + 2, 4).Value = string.Join(", ", track.Artists.Select(a => a.Name));
                        worksheet.Cell(i + 2, 5).Value = track.AlbumName;
                        worksheet.Cell(i + 2, 6).Value = TimeSpan.FromMilliseconds(track.Length).TotalDays;
                    }
                }
                catch (Exception ex)
                {
                    worksheet.Cell(i + 2, 1).Value = i + 1;
                    worksheet.Cell(i + 2, 2).Value = trackId;
                    worksheet.Cell(i + 2, 3).Value = "Track not found";
                    worksheet.Cell(i + 2, 4).Value = "";
                    worksheet.Cell(i + 2, 5).Value = "";
                    worksheet.Cell(i + 2, 6).Value = "";
                }
            }
            FormatSheet(worksheet, trackIds.Count + 1, headers.Length);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private void WriteHeaders(IXLWorksheet worksheet, string[] headers)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(1, i + 1).Value = headers[i];
            }
            worksheet.Row(1).Style.Font.Bold = true;
        }

        private void FormatSheet(IXLWorksheet worksheet, int lastRow, int lastColumn)
        {
            if (lastRow >= 2)
            {
                var table = worksheet
                    .Range(1, 1, lastRow, lastColumn)
                    .CreateTable();

                table.Theme = XLTableTheme.TableStyleMedium1;
            }

            worksheet.SheetView.FreezeRows(1);

            /*for (int column = 1; column <= lastColumn; column++)
            {
                worksheet.Column(column).AdjustToContents();
                worksheet.Column(column).Width = Math.Min(
                    worksheet.Column(column).Width + 2,
                    60);
            }*/
        }
    }
}
