using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vue_spotify_app.Server.Data;
using vue_spotify_app.Server.Services;

namespace vue_spotify_app.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ExportController : ControllerBase
    {
        private readonly ExportService _exportService;
        private readonly DataContext _dataContext;

        public ExportController(ExportService exportService, DataContext dataContext)
        {
            _exportService = exportService;
            _dataContext = dataContext;
        }

        [HttpPost("exportuserlist")]
        public async Task<IActionResult> ExportUserLists([FromBody] List<Guid> listIDs)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier").Value;
                var user = await _dataContext.Users.FirstOrDefaultAsync(u => u.ID.ToString() == userId);

                var data = await _exportService.CreateTrackListSpreadsheet(user, listIDs);
                var fileName = $"Spotify track lists {DateTime.UtcNow:yyyy:MMM:dd}";

                return File(
                    data,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("exporttracksbyid")]
        public async Task<IActionResult> ExportTracksByID([FromBody] List<string> trackIds)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier").Value;
                var user = await _dataContext.Users.FirstOrDefaultAsync(u => u.ID.ToString() == userId);

                var data = await _exportService.GetListsOfTracksByID(user, trackIds);
                var fileName = $"Spotify tracks {DateTime.UtcNow:yyyy:MMM:dd}";

                return File(
                    data,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
