using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO; // Для File
using System.Text.Json; // Для JsonSerializer

namespace ConsoleApp1
{
    public static class GoodsFactory
    {
        private static StrategyConfig _config;

        public static void SetConfig(StrategyConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public static Goods Create(string type, string title)
        {
            if (_config == null)
                throw new InvalidOperationException("Strategy config not set. Call SetConfig first.");

            string typeKey = NormalizeType(type);

            var discount = new PercentDiscountStrategy(_config.Discounts[typeKey]);
            var bonus = new PercentBonusStrategy(_config.Bonuses[typeKey]);

            return new Goods(title, discount, bonus);
        }

        private static string NormalizeType(string type)
        {
            switch (type.ToLower())
            {
                case "regular":
                case "reg":
                    return "Regular";
                case "sale":
                case "sal":
                    return "Sale";
                case "special":
                case "spo":
                case "specialoffer":
                    return "Special";
                default:
                    throw new ArgumentException($"Unknown goods type: {type}");
            }
        }
    }


}
