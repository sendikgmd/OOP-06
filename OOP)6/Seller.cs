using List;
using System;
using System.Collections.Generic;

public class Seller
{
    public string Name { get; }
    public Listf<Item> _inventory;

    public Seller(string name)
    {
        Name = name;
        _inventory = new Listf<Item>();
    }

    public void AddItem(Item item)
    {
        _inventory.Add(item);
    }

    public void ShowItems()
    {
        if (_inventory.Count == 0)
        {
            Console.WriteLine($"{Name}: У меня нет товаров для продажи.");
            return;
        }

        Console.WriteLine($"{Name}: Вот мои товары:");
        for (int i = 0; i < _inventory.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_inventory[i]}");
            if (!string.IsNullOrEmpty(_inventory[i].Description))
            {
                Console.WriteLine($"   Описание: {_inventory[i].Description}");
            }
        }
    }

    public Item SellItem(int index, Player player)
    {
        if (index < 0 || index >= _inventory.Count)
        {
            Console.WriteLine($"{Name}: У меня нет товара под таким номером.");
            return null;
        }

        var item = _inventory[index];

        if (player.Money >= item.Price)
        {
            player.Money -= item.Price;
            _inventory.RemoveAt(index);
            Console.WriteLine($"{Name}: Отличный выбор! Вы приобрели {item.Name}.");
            return item;
        }
        else
        {
            Console.WriteLine($"{Name}: Извините, у вас недостаточно денег для покупки {item.Name}.");
            return null;
        }
    }

    public bool HasItemAt(int index)
    {
        return index >= 0 && index < _inventory.Count;
    }
}
