using System;
class Program
{
    static void Main(string[] args)
    {
        Player player = new Player("Игрок", 1000);

        Seller seller = creationSeller();

        bool IsFiniched = false;

        while (IsFiniched == false)
        {
            Console.WriteLine("Что вы хотите сделать?\n" +
                "1. Посмотреть товары продавца\n" +
                "2. Купить товар\n" +
                "3. Посмотреть свой инвентарь\n" +
                "4. Посмотреть баланс\n" +
                "5. Выйти");
            string UserInput = Console.ReadLine();

            Console.Clear();

            switch (UserInput)
            {
                case "1":
                    seller.ShowItems();
                    break;

                case "2":
                    ItemBuy();
                    break;

                case "3":
                    player.ShowInventory();
                    break;

                case "4":
                    player.ShowBalance();
                    break;

                case "5":
                    IsFiniched = false;
                    break;

                default:
                    Console.WriteLine("Неверный выбор, выберите от 1 до 5.");
                    break;
            }
        }

        void ItemBuy()
        {
            seller.ShowItems();
            Console.Write("Введите номер товара для покупки (0 для отмены): ");
            if (int.TryParse(Console.ReadLine(), out int itemIndex))
            {
                if (itemIndex == 0)
                {
                    Console.WriteLine("Покупка отменена.");
                }
                else if (seller.HasItemAt(itemIndex - 1))
                {
                    Item boughtItem = seller.SellItem(itemIndex - 1, player);
                    if (boughtItem != null)
                    {
                        player.AddItem(boughtItem);
                    }
                }
                else
                {
                    Console.WriteLine("Неверный номер товара.");
                }
            }
            else
            {
                Console.WriteLine("Пожалуйста, введите число.");
            }
        }
    }

    private static Seller creationSeller()
    {
        Seller seller = new Seller("Торговец");

        seller.AddItem(new Item("мясо", 300, "вкусное"));
        seller.AddItem(new Item("печенье", 250, "вкусное вкусное"));
        seller.AddItem(new Item("молоко", 100, "вкусное вкусное"));
        seller.AddItem(new Item("Карта", 500, "ну если ты картограф вкусное вкусное"));
        seller.AddItem(new Item("конфетка", 400, "вкусное"));
        return seller;
    }
}