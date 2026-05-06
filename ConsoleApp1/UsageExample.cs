using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;

using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    public class UsageExample
    {
        public static void RunExample()
        {
            try
            {
                // 1. Установка конфигурации вручную
                var config = new StrategyConfig
                {
                    Discounts = new Dictionary<string, double>
            {
                { "Electronics", 10 },
                { "Clothing", 5 },
                { "Other", 0 }
            },
                    Bonuses = new Dictionary<string, double>
            {
                { "Electronics", 1 },
                { "Clothing", 2 },
                { "Other", 0 }
            }
                };
                StrategyConfigHolder.SetConfig(config);
                Console.WriteLine("Конфигурация установлена.");

                // 2. Открытие файла 
                string filename = "BillInfo.yaml";
                using (var reader = new StreamReader(filename))
                {
                    IFileSource fileSource = new YamlFileSource(reader);
                    var billFactory = new BillFactory(fileSource);
                    Bill bill = billFactory.CreateBill();

                    // 3. Генерация вывода
                    string output = GenerateBillOutput(bill, new TxtView());
                    Console.WriteLine(output);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private static void RenderBill(Bill bill, string viewType)
        {
            // Выбираем правильный тип представления
            IView view = CreateView(viewType);
            string output = GenerateBillOutput(bill, view);
            Console.WriteLine(output);
        }

        private static IView CreateView(string viewType)
        {
            if (viewType == "txt")
                return new TxtView();  // Для вывода в txt
            else
                return new TxtView();  // Мы оставляем только поддержку txt
        }

        private static string GenerateBillOutput(Bill bill, IView view)
        {
            var sb = new StringBuilder(view.GetHeader(bill.Summary.Customer));

            foreach (var item in bill.Summary.Items)
            {
                var config = StrategyConfigLoader.GetConfig();
                string itemType = config.GetTypeForTitle(item.Title);

                var discountStrategy = config.GetDiscountStrategy(itemType);
                var bonusStrategy = config.GetBonusStrategy(itemType);

                var goods = new Goods(item.Title, discountStrategy, bonusStrategy);

                sb.Append(view.GetItemString(
                    new Item(goods, item.Quantity, item.Price),
                    item.ItemSum,
                    item.Discount,
                    item.Total,
                    item.Bonus
                ));
            }

            sb.Append(view.GetFooter(bill.Summary.TotalAmount, bill.Summary.TotalBonus));
            return sb.ToString();
        }
    }

}