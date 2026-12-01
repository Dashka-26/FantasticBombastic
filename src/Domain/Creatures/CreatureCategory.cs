using Domain.Categories;

namespace Domain.Creatures;

public class CreatureCategory
{
    public CreatureId CreatureId { get; private set; }
    public Creature? Creature { get; private set; }
    public CategoryId CategoryId { get; private set; }
    public Category? Category { get; private set; }

    private CreatureCategory(CreatureId creatureId, CategoryId categoryId)
    {
        CreatureId = creatureId;
        CategoryId = categoryId;
    }

    public static CreatureCategory New(CreatureId creatureId, CategoryId categoryId)
        => new(creatureId, categoryId);
}