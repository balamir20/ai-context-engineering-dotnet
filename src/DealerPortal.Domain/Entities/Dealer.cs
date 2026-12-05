namespace DealerPortal.Domain.Entities;
public sealed class Dealer
{
    private Dealer() { }
    public Dealer(int id, string name) { Id = id; Name = name; }
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
}
