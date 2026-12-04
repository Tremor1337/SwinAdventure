namespace Iteration
{
    public interface IHaveInventory
    {
        GameObject Locate(string id);
        string Name { get; }
    }
}