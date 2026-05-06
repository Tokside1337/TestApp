using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                // Загружаем конфигурацию стратегий
                ConfigLoader.LoadConfig("strategy-config.json");

                // Получаем конфигурацию
                var config = StrategyConfigHolder.GetConfig();

                // Пример использования конфигурации для создания товаров с соответствующими стратегиями
                var cola = new Goods("Cola",
                    new PercentDiscountStrategy(config.Discounts["Regular"]),  // 5% скидка
                    new PercentBonusStrategy(config.Bonuses["Regular"])       // 2% бонус
                );

                var tv = new Goods("TV",
                    new PercentDiscountStrategy(config.Discounts["SpecialOffer"]),  // 15% скидка
                    new PercentBonusStrategy(config.Bonuses["SpecialOffer"])       // 10% бонус
                );

                var customer = new Customer("VIP", 100);
                var generator = new BillGenerator(customer);
                generator.AddGoods(new Item(cola, 3, 10));
                generator.AddGoods(new Item(tv, 2, 5000));

                var bill = generator.GenerateBill();
                IView view = new TxtView();
                string result = Program.GenerateBillOutput(bill, view);

                Console.WriteLine(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        public static string GenerateBillOutput(Bill bill, IView view)
        {
            var sb = new StringBuilder(view.GetHeader(bill.Summary.Customer));

            foreach (var item in bill.Summary.Items)
            {
                sb.Append(view.GetItemString(
                    new Item(new Goods(item.Title), item.Quantity, item.Price),
                    item.ItemSum,
                    item.Discount,
                    item.Total,
                    item.Bonus
                ));
            }

            sb.Append(view.GetFooter(bill.Summary.TotalAmount, bill.Summary.TotalBonus));
            return sb.ToString();
        }

        public static string GenerateBillOutput(ClassLibrary1.Bill bill, ClassLibrary1.IView view)
        {
            throw new NotImplementedException();
        }
    }

}
