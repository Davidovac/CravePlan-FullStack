namespace CravePlan.Domain.Entities;

public sealed class Allergen
{
    public string Name { get; private set; } = string.Empty;

    public string Ingredient { get; private set; } = string.Empty;

    private Allergen()
    {
    }

    public Allergen(string name, string ingredient)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(ingredient);

        Name = name;
        Ingredient = ingredient;
    }
}