using SistemaPresenca.Domain.Enums;

namespace SistemaPresenca.Domain.Entities;

public class User : BaseEntity, IEquatable<User>
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string RegistrationId { get; set; }
    public string Cpf { get; set; }
    public string? TagId { get; set; }
    public UserRole Role { get; set; }
    public List<RoomAccessPermission> RoomAccessPermissions { get; set; }

    private User() : base()
    {
    }

    public User(string name, string email, string registrationId, string cpf, UserRole role, Guid? createdById) : base(createdById)
    {
        Name = name;
        Email = email;
        Password = string.Empty;
        RegistrationId = registrationId;
        Cpf = cpf;
        TagId = null;
        Role = role;
        RoomAccessPermissions = [];
    }

    public bool Equals(User? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id == other.Id;
    }

    public override bool Equals(object? obj) => Equals(obj as User);

    public override int GetHashCode() => Id.GetHashCode();
}
