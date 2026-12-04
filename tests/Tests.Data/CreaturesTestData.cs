using Domain.Categories;
using Domain.Creatures;
using Domain.Realms;

namespace Tests.Data;

public static class CreaturesTestData
{
    public static Realm FirstTestRealm()
        => Realm.New(
            RealmId.New(),
            "Ember Peaks",
            "Volcanic mountain range inhabited by ancient fire-breathing drakes.",
            RealmAttributes.Empty());

    public static Realm SecondTestRealm()
        => Realm.New(
            RealmId.New(),
            "Whispering Canopy",
            "Bioluminescent primeval forest veiled in perpetual mist.",
            RealmAttributes.Empty());

    public static Category FirstTestCategory()
        => Category.New(CategoryId.New(), "Dragons");

    public static Category SecondTestCategory()
        => Category.New(CategoryId.New(), "Forest Spirits");

    public static Category ThirdTestCategory()
        => Category.New(CategoryId.New(), "Aquatic Beasts");

    public static Creature FirstTestCreature(RealmId realmId)
        => Creature.New(
            CreatureId.New(),
            "Ignis Wyvern",
            "A crimson winged wyvern that nests inside active calderas.",
            realmId,
            new CreatureAttributes
            {
                DangerLevel = 9,
                AverageLifespanYears = 450,
                WeightKg = 3200.5m,
                IsMagical = true,
                HabitatNotes = "High-altitude obsidian ledges"
            });

    public static Creature SecondTestCreature(RealmId realmId)
        => Creature.New(
            CreatureId.New(),
            "Sylvan Stag",
            "A peaceful woodland guardian with antlers of living moss.",
            realmId,
            new CreatureAttributes
            {
                DangerLevel = 2,
                AverageLifespanYears = 120,
                WeightKg = 190.0m,
                IsMagical = false,
                HabitatNotes = "Deep mossy clearings"
            });
}