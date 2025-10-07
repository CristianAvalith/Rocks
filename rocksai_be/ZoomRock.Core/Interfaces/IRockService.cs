using Microsoft.AspNetCore.Http;
using ZoomRock.Core.DTOs;
namespace ZoomRock.Core.Interfaces;

public interface IRockService
{
    Task AddDetailToMarkAsync(int markId, string note, IFormFile file);
    Task DeleteDetailAsync(int detailId);
    Task DeleteMarkAsync(int markId);
    public Task GenerateTilesAsync();
    public Task<string> GetDziFileAsync(string fileName, string wellName);
    Task<string> GetImageDetailAsync(string fileName);
    public Task<string> GetTilePathAsync(string wellName, string fileName, int level, int x, int y);
    Task<List<MarkDetailData>> ListDetailsByMarkAsync(int markId);
    Task<List<MarkData>> ListMarksAsync(string rockName);
    public Task<List<RockData>> ListRocksByWellAsync(int wellId);
    public Task<List<WellData>> ListWellsAsync();
    public Task<MarkData> SaveMarkAsync(string rockName, string title, float x, float y);
    Task UpdateDetailAsync(int detailId, string note);
    Task<MarkData> UpdateMarkAsync(int markId, string title, float x, float y);
}
