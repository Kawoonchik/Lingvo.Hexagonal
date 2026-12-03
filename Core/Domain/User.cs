namespace Lingvo.Hexagonal.Core.Domain;

public class User
{
    public Guid Id { get; }
    public string Username { get; }
    public string NativeLanguage { get; }

    public User(Guid id, string username, string nativeLanguage)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new DomainException("Ім'я користувача не може бути порожнім.");

        Id = id;
        Username = username.Trim();
        NativeLanguage = nativeLanguage.Trim();
    }
}