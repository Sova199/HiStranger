namespace Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Информация о пользователе
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public string? FullName { get; set; }
    public string? Bio { get; set; }

    // Информация об адресе пользователя
    public required string Settlement { get; set; }
    public required string PostalAddress { get; set; }
    public required string PostalCode { get; set; }
}
