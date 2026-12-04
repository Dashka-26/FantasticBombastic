using Application.Categories.Exceptions;
using Application.Common.Interfaces.Services;
using Application.LoreRecords.Exceptions;
using Application.Realms.Exceptions;
using Application.Creatures.Exceptions;
using Application.CreatureImages.Exceptions;
using Domain.CreatureImages;
using Domain.Categories;
using Domain.Creatures;
using Domain.LoreRecords;
using Domain.Realms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Infrastructure.Services;

public sealed class WriteFailureHandler(
    ILogger<WriteFailureHandler> logger)
    : IWriteFailureHandler
{
    public CategoryException ForCategory(
        Exception exception,
        CategoryId categoryId,
        string? name = null)
    {
        if (exception is DbUpdateException
            {
                InnerException: PostgresException postgres
            })
        {
            if (postgres.SqlState == PostgresErrorCodes.UniqueViolation
                && postgres.ConstraintName == "ix_categories_name"
                && name is not null)
            {
                return new CategoryAlreadyExistsException(name);
            }

            if (postgres.SqlState == PostgresErrorCodes.ForeignKeyViolation
                && postgres.ConstraintName ==
                    "fk_creature_categories_categories_category_id"
                && categoryId != CategoryId.Empty())
            {
                return new CategoryHasCreaturesException(categoryId);
            }
        }

        if (exception is DbUpdateConcurrencyException
            && categoryId != CategoryId.Empty())
        {
            return new CategoryNotFoundException(categoryId);
        }

        logger.LogError(
            exception,
            "Unexpected failure while writing category {CategoryId}.",
            categoryId.Value);

        return new CategoryUnhandledException(exception);
    }

    public RealmException ForRealm(
        Exception exception,
        RealmId realmId,
        string? name = null)
    {
        if (exception is DbUpdateException
            {
                InnerException: PostgresException postgres
            })
        {
            if (postgres.SqlState == PostgresErrorCodes.UniqueViolation
                && postgres.ConstraintName == "ix_realms_name"
                && name is not null)
            {
                return new RealmAlreadyExistsException(name);
            }

            if (postgres.SqlState == PostgresErrorCodes.ForeignKeyViolation
                && postgres.ConstraintName == "fk_creatures_realms_realm_id"
                && realmId != RealmId.Empty())
            {
                return new RealmHasCreaturesException(realmId);
            }
        }

        if (exception is DbUpdateConcurrencyException
            && realmId != RealmId.Empty())
        {
            return new RealmNotFoundException(realmId);
        }

        logger.LogError(
            exception,
            "Unexpected failure while writing realm {RealmId}.",
            realmId.Value);

        return new RealmUnhandledException(exception);
    }

    public LoreRecordException ForLoreRecord(
        Exception exception,
        CreatureId creatureId,
        LoreRecordId recordId)
    {
        if (exception is DbUpdateException
            {
                InnerException: PostgresException postgres
            }
            && postgres.SqlState == PostgresErrorCodes.ForeignKeyViolation
            && postgres.ConstraintName ==
                "fk_lore_records_creatures_creature_id")
        {
            return new LoreRecordCreatureNotFoundException(creatureId);
        }

        if (exception is DbUpdateConcurrencyException
            && recordId != LoreRecordId.Empty())
        {
            return new LoreRecordNotFoundException(
                creatureId,
                recordId);
        }

        logger.LogError(
            exception,
            "Unexpected failure while writing lore record {RecordId} " +
            "for creature {CreatureId}.",
            recordId.Value,
            creatureId.Value);

        return new LoreRecordUnhandledException(exception);
    }
    public CreatureException ForCreature(
        Exception exception,
        CreatureId creatureId,
        string? title = null,
        RealmId? realmId = null)
    {
        if (exception is DbUpdateException
            {
                InnerException: PostgresException postgres
            })
        {
            if (postgres.SqlState == PostgresErrorCodes.UniqueViolation
                && postgres.ConstraintName == "ix_creatures_title"
                && title is not null)
            {
                return new CreatureAlreadyExistsException(title);
            }

            if (postgres.SqlState == PostgresErrorCodes.ForeignKeyViolation
                && postgres.ConstraintName == "fk_creatures_realms_realm_id"
                && realmId is not null)
            {
                return new CreatureRealmNotFoundException(realmId);
            }

            if (postgres.SqlState == PostgresErrorCodes.ForeignKeyViolation
                && postgres.ConstraintName == "fk_creature_categories_categories_category_id")
            {
                return new CreatureCategoriesNotFoundException(Array.Empty<CategoryId>());
            }
        }

        if (exception is DbUpdateConcurrencyException
            && creatureId != CreatureId.Empty())
        {
            return new CreatureNotFoundException(creatureId);
        }

        logger.LogError(
            exception,
            "Unexpected failure while writing creature {CreatureId}.",
            creatureId.Value);

        return new CreatureUnhandledException(exception);
    }
    
    public CreatureImageException ForCreatureImage(
        Exception exception,
        CreatureId creatureId,
        CreatureImageId imageId)
    {
        if (exception is DbUpdateException
            {
                InnerException: PostgresException postgres
            }
            && postgres.SqlState == PostgresErrorCodes.ForeignKeyViolation
            && postgres.ConstraintName == "fk_creature_images_creatures_creature_id")
        {
            return new CreatureImageCreatureNotFoundException(creatureId);
        }

        if (exception is DbUpdateConcurrencyException
            && imageId != CreatureImageId.Empty())
        {
            return new CreatureImageNotFoundException(creatureId, imageId);
        }

        logger.LogError(
            exception,
            "Unexpected failure while writing image {ImageId} for creature {CreatureId}.",
            imageId.Value,
            creatureId.Value);

        return new CreatureImageUnhandledException(exception);
    }
}