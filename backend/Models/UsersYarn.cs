namespace backend.Models;

public class UsersYarn
{
    public Guid Id { get; set; }

    public Yarn Yarn { get; set; } = null!;
    public Guid YarnId { get; set; }
    public User User { get; set; } = null!;
    public Guid UserId { get; set; } 
    public required string Color { get; set; }
    public required int NumSkein { get; set; }
}

public class UsersYarnReadDto
{
    public Guid Id { get; set; }

    public Guid YarnId { get; set; }
    public Guid UserId { get; set; } 
    public required string Color { get; set; }
    public required int NumSkein { get; set; }
}

public class UsersYarnCreateDto
{
    public Guid YarnId { get; set; }
    public Guid UserId { get; set; } 
    public required string Color { get; set; }
    public required int NumSkein { get; set; }
}

public class UsersYarnUpdateDto
{
    public Guid YarnId { get; set; }
    public Guid UserId { get; set; } 
    public required string Color { get; set; }
    public required int NumSkein { get; set; }
}