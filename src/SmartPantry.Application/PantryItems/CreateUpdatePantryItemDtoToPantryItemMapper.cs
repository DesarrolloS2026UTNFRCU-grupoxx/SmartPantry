using System;
using SmartPantry.PantryItems;
using SmartPantryApp.Entities;
using Volo.Abp.Mapperly;

namespace SmartPantry.Application.PantryItems; // Ajustá al namespace de tu capa Application

public class CreateUpdatePantryItemDtoToPantryItemMapper
    : MapperBase<CreateUpdatePantryItemDto, PantryItem>
{
    public override PantryItem Map(CreateUpdatePantryItemDto source)
    {
        if (!Enum.TryParse<ItemStatus>(source.Status, ignoreCase: true, out var status)
            || !Enum.IsDefined(status))
        {
            throw new ArgumentException("El estado del ítem no es válido.", nameof(source.Status));
        }

        return new PantryItem
        {
            Name = source.Name,
            PantryId = source.PantryId,
            Barcode = source.Barcode,
            Expiration = source.Expiration,
            Status = status,
            Note = source.Note
        };
    }

    public override void Map(CreateUpdatePantryItemDto source, PantryItem destination)
    {
        if (!Enum.TryParse<ItemStatus>(source.Status, ignoreCase: true, out var status)
            || !Enum.IsDefined(status))
        {
            throw new ArgumentException("El estado del ítem no es válido.", nameof(source.Status));
        }

        destination.Name = source.Name;
        destination.PantryId = source.PantryId;
        destination.Barcode = source.Barcode;
        destination.Expiration = source.Expiration;
        destination.Status = status;
        destination.Note = source.Note;
    }
}