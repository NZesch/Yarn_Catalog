namespace backend.Models;

public class UsersYarn
{
    public Guid Id { get; set; }

    public Yarn Yarn { get; set; } = null!;
    public User User { get; set; } = null!;
    public required string Color { get; set; }
    public required int NumSkein { get; set; }
}

public class UsersYarnReadDto
{
    public Guid Id { get; set; }

    public Yarn Yarn { get; set; } = null!;
    public User User { get; set; } = null!;
    public required string Color { get; set; }
    public required int NumSkein { get; set; }
}

public class UsersYarnCreateDto
{
    public Yarn Yarn { get; set; } = null!;
    public User User { get; set; } = null!;
    public required string Color { get; set; }
    public required int NumSkein { get; set; }
}

public class UsersYarnUpdateDto
{
    public Yarn Yarn { get; set; } = null!;
    public User User { get; set; } = null!;
    public required string Color { get; set; }
    public required int NumSkein { get; set; }
}