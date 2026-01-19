using List;
using System;
using System.Collections.Generic;

public class Player
{
    public string Name { get; }
    public decimal Money { get; set; }
    private Listf<Item> _inventory;

    public Player(string name, decimal startingMoney)
    {
        Name = name;
        Money = startingMoney;
        _inventory = new Listf <Item>();
    }

    public void AddItem(Item item)
    {
        _inventory.Add(item);
    }

    public void ShowInventory()
    {
        if (_inventory.Count == 0)
        {
            Console.WriteLine($"{Name}: У вас нет предметов в инвентаре.");
            return;
        }

        Console.WriteLine($"{Name}: Ваш инвентарь (Деньги: {Money} монет):");
        for (int i = 0; i < _inventory.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_inventory[i]}");
            if (!string.IsNullOrEmpty(_inventory[i].Description))
            {
                Console.WriteLine($"   Описание: {_inventory[i].Description}");
            }
        }
    }

    public void ShowBalance()
    {
        Console.WriteLine($"{Name}: У вас {Money:C}");
    }
}
