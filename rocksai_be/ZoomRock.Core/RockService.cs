using AutoMapper;
using Microsoft.AspNetCore.Http;
using NetVips;
using System;
using System.Xml.Linq;
using ZoomRock.Core.DTOs;
using ZoomRock.Core.Interfaces;
using ZoomRock.CrossCutting.Exceptions;
using ZoomRock.Persistance.Data.Tables;
using ZoomRock.Persistance.Interfaces;
namespace ZoomRock.Core;
public class RockService : IRockService
{
    private readonly IRockRepository _rockRepository;
    private readonly IMapper _mapper;
    public RockService(IRockRepository rockRepository, IMapper mapper)
    {
        _rockRepository = rockRepository;
        _mapper = mapper;
    }

    #region GENERATE TILES
    public async Task GenerateTilesAsync()
    {
        string tileFolder = CreateTileFolder();
        string wellFolder = GetWellFolderPath();

        string[] wells = Directory.GetDirectories(wellFolder);

        foreach (var well in wells)
        {
            string wellName = Path.GetFileNameWithoutExtension(well);
            string wellRockTile = Path.Combine(tileFolder, wellName);

            if (!Directory.Exists(wellRockTile))
            {
                Directory.CreateDirectory(wellRockTile);
            }

            string[] rocks = Directory.GetFiles(well, "*", SearchOption.TopDirectoryOnly).ToArray();

            float depthStart = 2500.0f;

            foreach (var rock in rocks)
            {
                float depthEnd = depthStart + 1.0f;

                GenerateDziFile(wellRockTile, rock, out string dziPath);
                InsertUrlGetTiles(dziPath, wellName);
                var dziName = Path.GetFileNameWithoutExtension(dziPath);
                await _rockRepository.SaveRockInformationAsync(dziName, wellName, depthStart, depthEnd);
                depthStart++;
            }
        }
    }

    private static void GenerateDziFile(string tilesFolder, string image, out string dziPath)
    {
        string imageName = Path.GetFileNameWithoutExtension(image);
        var tiles = Image.NewFromFile(image);
        dziPath = Path.Combine(tilesFolder, imageName);
        Console.WriteLine(dziPath);
        tiles.Dzsave(dziPath, suffix: ".jpg");
    }
    private static void InsertUrlGetTiles(string dziPath, string wellName)
    {
        string imageName = Path.GetFileNameWithoutExtension(dziPath);
        string fullDziPath = dziPath + ".dzi";

        XDocument xml = XDocument.Load(fullDziPath);
        XNamespace ns = "http://schemas.microsoft.com/deepzoom/2008";
        XElement imageElement = xml.Element(ns + "Image");

        if (imageElement != null)
        {
            imageElement.SetAttributeValue("Url", $"http://localhost:5411/api/v1/rock/get-tile/{Uri.EscapeDataString(wellName)}/{imageName}/");
            using (var writer = new StreamWriter(fullDziPath, false, new System.Text.UTF8Encoding(false)))
            {
                xml.Save(writer);
            }
        }

    }
    #endregion

    #region LIST WELLS
    public async Task<List<WellData>> ListWellsAsync()
    {
        return _mapper.Map<List<WellData>>(await _rockRepository.ListWellsAsync());
    }
    #endregion

    #region LIST ROCKS BY WELL
    public async Task<List<RockData>> ListRocksByWellAsync(int wellId)
    {
        return _mapper.Map<List<RockData>>(await _rockRepository.ListRocksByWell(wellId));
    }
    #endregion

    #region GET DZI FILE
    public Task<string> GetDziFileAsync(string fileName, string wellName)
    {
        string dziPath = Path.Combine(Directory.GetCurrentDirectory(), "Tile", wellName, fileName + ".dzi");
        Console.WriteLine(dziPath);
        if (!System.IO.File.Exists(dziPath)) { throw new DziNotFoundException(); }
        return Task.FromResult(dziPath);
    }
    #endregion

    #region GET TILE
    public Task<string> GetTilePathAsync(string wellName, string fileName, int level, int x, int y)
    {
        string tilePath = Path.Combine(Directory.GetCurrentDirectory(), "Tile", wellName, fileName + "_files", level.ToString(), $"{x}_{y}.jpg");
        if (!System.IO.File.Exists(tilePath)) { throw new TileNotFoundException(); }
        return Task.FromResult(tilePath);
    }
    #endregion

    #region PRIVATE METHODS
    private static string GetWellFolderPath()
    {
        string wellsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Wells");

        if (!Directory.Exists(wellsFolder))
        {
            throw new WellsFolderNotExistException();
        }

        return wellsFolder;
    }
    private static string CreateTileFolder()
    {
        string tileFolder = Path.Combine(Directory.GetCurrentDirectory(), "Tile");
        Console.WriteLine(tileFolder);
        if (!Directory.Exists(tileFolder))
        {
            Directory.CreateDirectory(tileFolder);
        }

        return tileFolder;
    }
    #endregion

    #region SAVE MARK
    public async Task<MarkData> SaveMarkAsync(string rockName, string title, float x, float y)
    {
        return _mapper.Map<MarkData>(await _rockRepository.SaveMarkAsync(rockName, title, x, y));
    }
    #endregion

    #region ADD DETAIL
    public async Task AddDetailToMarkAsync(int markId, string note, IFormFile file)
    {
        string detailPath = Path.Combine(Directory.GetCurrentDirectory(), "Detail");
        string filePath = string.Empty;
        string fileName = string.Empty;
        if (await _rockRepository.VerifyMarkAsync(markId))
        {
            if (!File.Exists(detailPath))
            {
                Directory.CreateDirectory(detailPath);
            }

            if (file != null && file.Length > 0)
            {
                fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                filePath = Path.Combine(detailPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
            }
            await _rockRepository.AddDetailToMarkAsync(markId, note, fileName);
        }
        else
        {
            throw new MarkNotFoundException();
        }

    }
    #endregion

    #region LIST MARKS
    public async Task<List<MarkData>> ListMarksAsync(string rockName)
    {
        return _mapper.Map<List<MarkData>>(await _rockRepository.ListMarksAsync(rockName));
    }

    #endregion

    #region UPDATE MARK
    public async Task<MarkData> UpdateMarkAsync(int markId, string title, float x, float y)
    {
        return _mapper.Map<MarkData>(await _rockRepository.UpdateMarkAsync(markId, title, x, y));
    }
    public async Task DeleteMarkAsync(int markId)
    {
        ICollection<MarkDetail> marks = await _rockRepository.DeleteMarkAsync(markId);

        foreach (var mark in marks)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Detail", Path.GetFileName(mark.Url));
            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
    #endregion

    #region UPDATE DETAIL
    public async Task UpdateDetailAsync(int detailId, string note)
    {
        await _rockRepository.UpdateDetailAsync(detailId, note);
    }

    #endregion

    #region DELETE DETAIL
    public async Task DeleteDetailAsync(int detailId)
    {
       var url = await _rockRepository.DeleteDetailAsync(detailId);
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Detail", Path.GetFileName(url));
        if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
    #endregion

    #region LIST DETAILS BY MARK
    public async Task<List<MarkDetailData>> ListDetailsByMarkAsync(int markId)
    {
        return _mapper.Map<List<MarkDetailData>>(await _rockRepository.ListDetailsByMarkAsync(markId));
    }
    #endregion

    #region GET IMAGE DETAIL
    public Task<string> GetImageDetailAsync(string fileName)
    {
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Detail", fileName);

        if (!System.IO.File.Exists(filePath))
        {
            throw new ImageDetailNotFoundException();
        }

        return Task.FromResult(filePath);
    }
    #endregion
}
