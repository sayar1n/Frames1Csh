using Frames1.Models;

namespace Frames1.Services
{
    public interface ItemStore
    {
        IEnumerable<Item> GetAll();
        Item Get(int id);
        Item Add(Item item);
    }
}
