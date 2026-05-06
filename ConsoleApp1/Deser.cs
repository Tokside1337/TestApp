using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using System.Text.Json.Serialization;
using ClassLibrary1;
using System.Linq;

namespace ConsoleApp1
{
    // Класс конфигурации стратегии
    public class StrategyConfig
    {
        public Dictionary<string, double> Discounts { get; set; }
        public Dictionary<string, double> Bonuses { get; set; }

        public StrategyConfig()
        {
            Discounts = new Dictionary<string, double>
        {
            { "Electronics", 10 },
            { "Clothing", 5 },
            { "Other", 0 }
        };

            Bonuses = new Dictionary<string, double>
        {
            { "Electronics", 1 },
            { "Clothing", 2 },
            { "Other", 0 }
        };
        }

        // Метод для получения типа товара на основе его названия
        public string GetTypeForTitle(string title)
        {
            string lowerTitle = title.ToLower();

            if (lowerTitle.Contains("tv"))
                return "Electronics";
            else if (lowerTitle.Contains("clothing"))
                return "Clothing";

            return "Other";
        }

        // Получение стратегии скидки для указанного типа товара
        public IDiscountStrategy GetDiscountStrategy(string itemType)
        {
            if (Discounts.TryGetValue(itemType, out var discount))
            {
                return new PercentDiscountStrategy(discount);
            }
            else
            {
                LogToFile($"Скидка для {itemType} не найдена. Применяется стратегия без скидки.");
                return new NoDiscountStrategy();
            }
        }

        // Получение стратегии бонуса для указанного типа товара
        public IBonusStrategy GetBonusStrategy(string itemType)
        {
            if (Bonuses.TryGetValue(itemType, out var bonus))
            {
                return new RegularBonusStrategy(bonus);
            }
            else
            {
                LogToFile($"Бонус для {itemType} не найден. Применяется стратегия без бонуса.");
                return new NoBonusStrategy();
            }
        }

        // Логирование в файл
        private void LogToFile(string message)
        {
            try
            {
                string filePath = "log.txt"; // Путь к файлу лога
                using (StreamWriter sw = new StreamWriter(filePath, true))
                {
                    sw.WriteLine($"{DateTime.Now}: {message}");
                }
            }
            catch (Exception ex)
            {
                // Если не удалось записать в файл, можно добавить обработку ошибки
                Console.WriteLine($"Ошибка записи в лог: {ex.Message}");
            }
        }
    }

    public static class StrategyLoader
    {
        // Метод для загрузки конфигурации из JSON файла
        public static StrategyConfig LoadFromJson(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    var json = File.ReadAllText(path);
                    return JsonConvert.DeserializeObject<StrategyConfig>(json);
                }
                else
                {
                    Console.WriteLine("Ошибка: Файл конфигурации не найден.");
                    return new StrategyConfig(); // Возвращаем стандартную конфигурацию в случае ошибки
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки конфигурации: {ex.Message}");
                return new StrategyConfig(); // Возвращаем стандартную конфигурацию в случае ошибки
            }
        }
    }

}
