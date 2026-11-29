namespace Domain.Categories;

public class Category
{
    private Category()
    {
        Id = CategoryId.Empty();
        Name = string.Empty;
        CreatedAt = DateTime.UtcNow;
    }

    private Category(CategoryId id, string name)
    {
        Id = id;
        Name = name;
        CreatedAt = DateTime.UtcNow;
    }

    public CategoryId Id { get; private set; }

    public string Name { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    public static Category New(CategoryId id, string name)
    {
        return new Category(id, name);
    }

    public void UpdateDetails(string name)
    {
        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }
}