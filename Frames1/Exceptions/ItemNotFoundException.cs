namespace Frames1.Exceptions;

public class ItemNotFoundException : Exception
{
    public ItemNotFoundException(int id) : base($"Ёлемент с id {id} не найден!") { }
}