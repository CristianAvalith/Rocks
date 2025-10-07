using ZoomRock.Persistance.Data.Tables;
namespace ZoomRock.Persistance.Interfaces;

public interface IRockRepository
{
    Task AddDetailToMarkAsync(int markId, string note, string fileName);
    Task<List<Mark>> ListMarksAsync(string rockName);
    Task<List<Rock>> ListRocksByWell(int wellId);
    Task<List<Well>> ListWellsAsync();
    Task<Mark> SaveMarkAsync(string rockName, string title, float x, float y);
    Task<Mark> UpdateMarkAsync(int markId, string title, float x, float y);
    Task SaveRockInformationAsync(string dziFile, string wellName, float depthStart, float depthEnd);
    Task<bool> VerifyMarkAsync(int markId);
    Task<ICollection<MarkDetail>> DeleteMarkAsync(int markId);
    Task<string> DeleteDetailAsync(int detailId);
    Task UpdateDetailAsync(int detailId, string note);
    Task<List<MarkDetail>> ListDetailsByMarkAsync(int markId);
}
