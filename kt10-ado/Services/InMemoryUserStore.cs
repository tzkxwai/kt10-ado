using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using kt10_ado.Models;

namespace kt10_ado.Services;

public sealed class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<int, UserRecord> _users = new();
    private int _nextId = 1;
    private readonly Lock _idLock = new();

    public IReadOnlyList<UserRecord> GetAll() => _users.Values.OrderBy(u => u.Id).ToList();

    public UserRecord? GetById(int id) => _users.GetValueOrDefault(id);

    public (bool Ok, UserRecord? Created, string? Error) TryAdd(string username, string email, string plainPassword)
    {
        if (UsernameExists(username))
            return (false, null, "Пользователь с таким именем уже существует.");
        if (EmailExists(email))
            return (false, null, "Пользователь с такой почтой уже зарегистрирован.");

        int id;
        lock (_idLock)
            id = _nextId++;

        var record = new UserRecord
        {
            Id = id,
            Username = username,
            Email = email,
            PasswordHash = HashPassword(plainPassword)
        };

        _users[id] = record;
        return (true, record, null);
    }

    public (bool Ok, string? Error) TryUpdate(int id, string username, string email, string plainPassword)
    {
        if (!_users.TryGetValue(id, out var existing))
            return (false, null);

        if (UsernameExists(username, id))
            return (false, "Пользователь с таким именем уже существует.");
        if (EmailExists(email, id))
            return (false, "Пользователь с такой почтой уже зарегистрирован.");

        var updated = existing with
        {
            Username = username,
            Email = email,
            PasswordHash = HashPassword(plainPassword)
        };

        _users[id] = updated;
        return (true, null);
    }

    public bool TryDelete(int id) => _users.TryRemove(id, out _);

    public bool UsernameExists(string username, int? exceptId = null)
    {
        foreach (var u in _users.Values)
        {
            if (exceptId.HasValue && u.Id == exceptId.Value)
                continue;
            if (string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    public bool EmailExists(string email, int? exceptId = null)
    {
        foreach (var u in _users.Values)
        {
            if (exceptId.HasValue && u.Id == exceptId.Value)
                continue;
            if (string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static string HashPassword(string plain)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plain));
        return Convert.ToHexString(bytes);
    }
}
