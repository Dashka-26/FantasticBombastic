using Domain.Realms;

namespace Tests.Data;

public static class RealmsTestData
{
    public static Realm FirstTestRealm()
        => Realm.New(
            RealmId.New(),
            "Test Ember World",
            "A volcanic world used for integration tests.",
            RealmAttributes.New("Hot", 75, false));

    public static Realm SecondTestRealm()
        => Realm.New(
            RealmId.New(),
            "Test Forest World",
            "A forest world used for integration tests.",
            RealmAttributes.New("Temperate", 30, true));
}