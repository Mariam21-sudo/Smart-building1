namespace Smart_Building.Models;

public class Floor
{
    public int Id { get; set; }
    public int BuildingId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }

    public Building Building { get; set; } = null!;
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}