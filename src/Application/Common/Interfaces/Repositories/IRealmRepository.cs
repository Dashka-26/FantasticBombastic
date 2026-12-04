using Domain.Realms;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IRealmRepository
{
    Task<Option<Realm>> GetByIdAsync(
        RealmId id,
        CancellationToken cancellationToken);

    Task<Option<Realm>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken);

    Task<bool> HasCreaturesAsync(
        RealmId id,
        CancellationToken cancellationToken);

    void Add(Realm realm);

    void Remove(Realm realm);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}