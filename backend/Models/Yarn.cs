namespace backend.Models;

public class Yarn
{
    public Guid Id { get; set; }
    public required string Brand { get; set; }
    public required string YarnType { get; set; }
    public required string Color { get; set; }
    public required int Weight { get; set; }
    public required int Yards { get; set; } // in yard

}

public class YarnReadDto
{
    public Guid Id { get; set; }
    public required string Brand { get; set; }
    public required string YarnType { get; set; }
    public required string Color { get; set; }
    public required int Weight { get; set; }
    public required int Yards { get; set; }
}

public class YarnCreateDto
{
    public required string Brand { get; set; }
    public required string YarnType { get; set; }
    public required string Color { get; set; }
    public required int Weight { get; set; }
    public required int Yards { get; set; }
}

public class YarnUpdateDto
{
    public required string Brand { get; set; }
    public required string YarnType { get; set; }
    public required string Color { get; set; }
    public required int Weight { get; set; }
    public required int Yards { get; set; }
}