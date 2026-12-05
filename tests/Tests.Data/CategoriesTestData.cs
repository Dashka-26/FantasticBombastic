using Domain.Categories;

namespace Tests.Data;

public static class CategoriesTestData
{
    public static Category FirstTestCategory()
        => Category.New(CategoryId.New(), "Test Dragons");

    public static Category SecondTestCategory()
        => Category.New(CategoryId.New(), "Test Spirits");
}