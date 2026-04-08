using kt10_ado.Models;

namespace kt10_ado.Services;

public interface IUserStore
{
    IReadOnlyList<UserRecord> GetAll();
    UserRecord? GetById(int id);
    (bool Ok, UserRecord? Created, string? Error) TryAdd(string username, string email, string plainPassword);
    (bool Ok, string? Error) TryUpdate(int id, string username, string email, string plainPassword);
    bool TryDelete(int id);
    bool UsernameExists(string username, int? exceptId = null);
    bool EmailExists(string email, int? exceptId = null);
}
