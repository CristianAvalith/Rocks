using Microsoft.EntityFrameworkCore;
using ZoomRock.CrossCutting.Exceptions;
using ZoomRock.Persistance.Data;
using ZoomRock.Persistance.Data.Tables;
using ZoomRock.Persistance.Interfaces;
namespace ZoomRock.Persistance;

public class RockRepository : IRockRepository
{
    private readonly MyDbContext _context;

    public RockRepository(MyDbContext context)
    {
        _context = context;
    }

    public async Task SaveRockInformationAsync(string dziFile, string wellName, float depthStart, float depthEnd)
    {
        var well = await _context.Set<Well>().Where(w => w.Name == wellName).SingleOrDefaultAsync() ?? throw new WellNotFoundException();

        if (!await _context.Set<Rock>().AnyAsync(r => r.Name == dziFile && r.WellId == well.Id))
        {
            _context.Set<Rock>().Add(new Rock
            {
                Name = dziFile,
                Well = well,
                DepthStart = depthStart,
                DepthEnd = depthEnd,
                CreationDate = DateTime.UtcNow,
            });

            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Well>> ListWellsAsync()
    {
        return await _context.Set<Well>().ToListAsync();
    }

    public async Task<List<Rock>> ListRocksByWell(int wellId)
    {
        return await _context.Set<Rock>().Where(r => r.WellId == wellId).Include(r => r.Well).ToListAsync();
    }

    public async Task<Mark> SaveMarkAsync(string rockName, string title, float x, float y)
    {
        var rock = await _context.Set<Rock>().Where(r => r.Name == rockName).SingleOrDefaultAsync() ?? throw new RockNotFoundException();

        var mark = new Mark
        {
            Rock = rock,
            Title = title,
            X = x,
            Y = y,
            CreationDate = DateTime.UtcNow
        };

        _context.Set<Mark>().Add(mark);
        await _context.SaveChangesAsync();

        return mark;
    }

    public async Task<List<Mark>> ListMarksAsync(string rockName)
    {
        var rock = await _context.Set<Rock>().Where(r => r.Name == rockName).SingleOrDefaultAsync() ?? throw new RockNotFoundException();
        return await _context.Set<Mark>().Where(r => r.RockId == rock.Id).Include(m => m.Rock).ToListAsync();
    }

    public Task AddDetailToMarkAsync(int markId, string note, string fileName)
    {

        MarkDetail markDetail = new()
        {
            MarkId = markId,
            Note = note,
            CreationDate = DateTime.UtcNow
        };

        if (fileName == string.Empty)
        {
            markDetail.Url = null;
        }
        else
        {
            markDetail.Url = "http://localhost:5411/api/v1/rock/get-image-detail/" + fileName;
        }

        _context.Set<MarkDetail>().Add(markDetail);
        return _context.SaveChangesAsync();
    }

    public async Task<bool> VerifyMarkAsync(int markId)
    {
        return await _context.Set<Mark>().AnyAsync(m => m.Id == markId);
    }

    public async Task<Mark> UpdateMarkAsync(int markId, string title, float x, float y)
    {
        Mark mark = await _context.Set<Mark>().Where(m => m.Id == markId).SingleOrDefaultAsync() ?? throw new MarkNotFoundException();

        mark.Title = title;
        mark.X = x;
        mark.Y = y;

        await _context.SaveChangesAsync();
        return mark;
    }

    public async Task<ICollection<MarkDetail>> DeleteMarkAsync(int markId)
    {
        Mark mark = await _context.Set<Mark>().Where(m => m.Id == markId).Include(m => m.Details).SingleOrDefaultAsync() ?? throw new MarkNotFoundException();
        _context.Set<Mark>().Remove(mark);
        await _context.SaveChangesAsync();
        return mark.Details;
    }

    public async Task<string> DeleteDetailAsync(int detailId)
    {
        MarkDetail detail = await _context.Set<MarkDetail>().Where(m => m.Id == detailId).SingleOrDefaultAsync() ?? throw new DetailNotFoundException();
        _context.Set<MarkDetail>().Remove(detail);
        await _context.SaveChangesAsync();
        return detail.Url;
    }

    public async Task UpdateDetailAsync(int detailId, string note)
    {
        MarkDetail detail = await _context.Set<MarkDetail>().Where(m => m.Id == detailId).SingleOrDefaultAsync() ?? throw new DetailNotFoundException();
        detail.Note = note;
        await _context.SaveChangesAsync();
    }

    public async Task<List<MarkDetail>> ListDetailsByMarkAsync(int markId)
    {
         return await _context.Set<MarkDetail>().Where(m => m.MarkId == markId).ToListAsync();
    }
}
