using Lab4.Core.Domain;
using Lab4.Core.Exceptions;

namespace Lab4.Core.Services;

public static class OrderValidator
{
    public static void Validate(Order order)
    {
        if (order.Items.Count == 0)
        {
            throw new OrderValidationException("Заказ должен содержать хотя бы одну позицию.");
        }

        for (var i = 0; i < order.Items.Count; i++)
        {
            var item = order.Items[i];

            if (string.IsNullOrWhiteSpace(item.Name))
            {
                throw new OrderValidationException($"Позиция #{i + 1}: наименование обязательно.");
            }

            if (item.Quantity <= 0)
            {
                throw new OrderValidationException($"Позиция '{item.Name}': количество должно быть больше нуля.");
            }

            if (item.UnitPriceRub < 0m)
            {
                throw new OrderValidationException($"Позиция '{item.Name}': цена не может быть отрицательной.");
            }
        }
    }
}
