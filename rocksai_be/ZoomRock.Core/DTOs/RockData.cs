namespace ZoomRock.Core.DTOs;

public class RockData
{
    public int Id { get; set; }
    public WellData Well { get; set; }
    public string Name { get; set; }
    public float DepthStart { get; set; }
    public float DepthEnd { get; set; }
}
