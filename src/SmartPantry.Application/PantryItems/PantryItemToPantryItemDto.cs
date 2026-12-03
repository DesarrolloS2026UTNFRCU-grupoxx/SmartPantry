using SmartPantry.PantryItems;
using SmartPantryApp.Entities;
using Volo.Abp.Mapperly;

namespace SmartPantry.Application.PantryItems; // Ajustá al namespace de tu capa Application

public class PantryItemToPantryItemDtoMapper
    : MapperBase<PantryItem, PantryItemDto>
{
    public override PantryItemDto Map(PantryItem source)
    {
        return new PantryItemDto
        {
            Id = source.Id,
            Name = source.Name,
            Barcode = source.Barcode,
            Expiration = source.Expiration,
            Status = source.Status,
            Added = source.Added, // Ajustá si PantryItem tiene propiedad Added o CreationTime
            Note = source.Note,
            PantryId = source.PantryId
        };
    }

    public override void Map(PantryItem source, PantryItemDto destination)
    {
        destination.Id = source.Id;
        destination.Name = source.Name;
        destination.Barcode = source.Barcode;
        destination.Expiration = source.Expiration;
        destination.Status = source.Status;
        destination.Added = source.Added; // Ajustá según corresponda
        destination.Note = source.Note;
        destination.PantryId = source.PantryId;
    }
}