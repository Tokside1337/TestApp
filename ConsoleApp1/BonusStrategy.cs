using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public interface IBonusStrategy
    {
        int Calculate(int qty, double price);
        bool CanUseBonus(int qty);
    }

    public class PercentBonusStrategy : IBonusStrategy
    {
        private readonly double _percent;

        public PercentBonusStrategy(double percent)
        {
            _percent = percent;
        }

        public int Calculate(int qty, double price)
        {
            return (int)Math.Floor(qty * price * _percent); // Возвращаем бонус как целое число
        }

        public bool CanUseBonus(int qty)
        {
            return qty > 5; // Бонус можно использовать только если больше 5 товаров
        }
    }

    public class RegularBonusStrategy : IBonusStrategy
    {
        private readonly double _percent;

        public RegularBonusStrategy(double percent)
        {
            _percent = percent;
        }

        public int Calculate(int quantity, double price)
        {
            // Рассчитываем бонус как процент от общей стоимости
            double totalAmount = quantity * price;
            return (int)(totalAmount * _percent); // Возвращаем бонус как целое число
        }

        public bool CanUseBonus(int quantity)
        {
            // Бонус можно использовать, если количество товаров больше 1
            return quantity > 1;
        }
    }

    public class NoBonusStrategy : IBonusStrategy
    {
        public int Calculate(int qty, double price) => 0;
        public bool CanUseBonus(int qty) => false;
    }
}
