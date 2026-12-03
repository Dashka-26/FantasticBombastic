using Domain.Realms;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IRealmQueries
{
    Task<IReadOnlyList<Realm>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<Option<Realm>> GetByIdAsync(
        RealmId id,
        CancellationToken cancellationToken);
}