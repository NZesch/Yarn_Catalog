namespace backend.Models;

public class Yarn
{
    public Guid Id { get; set; }
    public required string Color { get; set; }
    public required int Amount { get; set; } // TODO: what is amount? # of skeins, # yards, user's choice? (probably do a calculation on site)

}

public class YarnReadDto
{
    public Guid Id { get; set; }
    public required string Color { get; set; }
    public required int Amount { get; set; }
}

public class YarnCreateDto
{
    public required string Color { get; set; }
    public required int Amount { get; set; }
}

public class YarnUpdateDto
{
    public required string Color { get; set; }
    public required int Amount { get; set; }
}