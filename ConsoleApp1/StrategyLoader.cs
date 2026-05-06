using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; // Для File
using System.Text.Json;
using Newtonsoft.Json; // Для JsonSerializer


namespace ConsoleApp1
{

    // Класс для хранения конфигурации стратегии
    public static class StrategyConfigHolder
    {
        private static StrategyConfig _config;

        public static void SetConfig(StrategyConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public static StrategyConfig GetConfig()
        {
            if (_config == null)
                throw new InvalidOperationException("Strategy config not set. Call SetConfig first.");
            return _config;
        }
    }


    public static class StrategyConfigLoader
    {
        public static void SetConfig(string configFile)
        {
            try
            {
                // Чтение JSON из файла
                string jsonContent = File.ReadAllText(configFile);

                // Десериализация JSON в объект конфигурации
                var config = JsonConvert.DeserializeObject<StrategyConfig>(jsonContent);

                // Логирование: выводим содержимое конфигурации
                Console.WriteLine($"Загружена конфигурация: Discounts - {string.Join(", ", config.Discounts.Keys)}, Bonuses - {string.Join(", ", config.Bonuses.Keys)}");

                // Установка конфигурации в StrategyConfigHolder
                StrategyConfigHolder.SetConfig(config);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке конфигурации: {ex.Message}");
            }
        }

        public static StrategyConfig GetConfig()
        {
            return StrategyConfigHolder.GetConfig();
        }
    }



    public class ConfigLoader
    {
        // Метод для загрузки конфигурации из JSON-файла
        public static void LoadConfig(string configFile)
        {
            try
            {
                // Чтение JSON из файла
                string jsonContent = File.ReadAllText(configFile);

                // Десериализация JSON в объект конфигурации
                var config = JsonConvert.DeserializeObject<StrategyConfig>(jsonContent);

                // Установка конфигурации в StrategyConfigHolder
                StrategyConfigHolder.SetConfig(config);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке конфигурации: {ex.Message}");
            }
        }


    }



}
