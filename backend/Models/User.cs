namespace backend.Models;

public class User
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public List<UsersYarn> UsersYarns { get; set; } = new List<UsersYarn>();
}

public class UserReadDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public List<UsersYarn> UsersYarns { get; set; } = new List<UsersYarn>();
}

public class UserCreateDto
{
    public required string Name { get; set; }
}

public class UserUpdateDto
{
    public required string Name { get; set; }
}