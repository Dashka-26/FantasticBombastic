using Application.Categories.Exceptions;
using Application.Creatures.Exceptions;
using Application.LoreRecords.Exceptions;
using Application.Realms.Exceptions;
using Application.CreatureImages.Exceptions;
using Domain.Categories;
using Domain.CreatureImages;
using Domain.Creatures;
using Domain.LoreRecords;
using Domain.Realms;

namespace Application.Common.Interfaces.Services;

public interface IWriteFailureHandler
{
    CategoryException ForCategory(
        Exception exception,
        CategoryId categoryId,
        string? name = null);

    RealmException ForRealm(
        Exception exception,
        RealmId realmId,
        string? name = null);

    LoreRecordException ForLoreRecord(
        Exception exception,
        CreatureId creatureId,
        LoreRecordId recordId);

    CreatureException ForCreature(
        Exception exception,
        CreatureId creatureId,
        string? title = null,
        RealmId? realmId = null);
    
    CreatureImageException ForCreatureImage(
        Exception exception,
        CreatureId creatureId,
        CreatureImageId imageId);
}