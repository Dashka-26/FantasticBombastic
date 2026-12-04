using Domain.CreatureImages;
using Domain.Creatures;

namespace Tests.Data;

public static class CreatureImagesTestData
{
    public static CreatureImage FirstTestImage(CreatureId creatureId)
        => CreatureImage.New(
            CreatureImageId.New(),
            "ignis-wyvern-portrait.png",
            creatureId);

    public static CreatureImage SecondTestImage(CreatureId creatureId)
        => CreatureImage.New(
            CreatureImageId.New(),
            "ignis-wyvern-flight.jpg",
            creatureId);
}