using Frames1.Models;
using Frames1.Services;
using Microsoft.AspNetCore.Mvc;
using Frames1.Exceptions;

namespace Frames1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly ItemStore _itemStore;

    public ItemsController(ItemStore itemStore)
    {
        _itemStore = itemStore;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Item>> GetItems()
    {
        return Ok(_itemStore.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Item> GetItem(int id)
    {
        var item = _itemStore.Get(id);
        return Ok(item);
    }

    [HttpPost]
    public ActionResult<Item> CreateItem([FromBody] CreateItemDto createDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = string.Join("; ", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage));
            throw new ValidationException(errors);
        }

        var item = new Item
        {
            Name = createDto.Name,
            Price = createDto.Price
        };
        var created = _itemStore.Add(item);
        return CreatedAtAction(nameof(GetItem), new { id = created.Id }, created);
    }
}