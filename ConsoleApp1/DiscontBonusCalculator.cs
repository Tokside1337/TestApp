using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class DiscountBonusCalculator
    {
        public ItemSummary Calculate(Item item, double itemSum, Customer customer)
        {
            double discount = item.Goods.GetDiscount(item.Quantity, item.Price);
            double usedBonus = CalculateUsedBonus(item, itemSum - discount, customer);
            double thisAmount = itemSum - discount - usedBonus;
            int bonus = item.GetBonus();

            return new ItemSummary
            {
                Title = item.Goods.getTitle(),
                Price = item.Price,
                Quantity = item.Quantity,
                ItemSum = itemSum,
                Discount = discount + usedBonus, // Общая скидка (с учетом использованных бонусов)
                Total = thisAmount,
                Bonus = bonus
            };
        }

        // Метод для расчета использованных бонусов
        private double CalculateUsedBonus(Item item, double sumWithDiscount, Customer customer)
        {
            // Применение бонусов для товаров с различными стратегиями
            if (item.Goods is RegularGoods regularGoods && item.Quantity > 5)
            {
                return customer.UseBonus((int)sumWithDiscount);
            }

            if (item.Goods is SpecialOfferGoods specialOfferGoods && item.Quantity > 1)
            {
                return customer.UseBonus((int)sumWithDiscount);
            }

            return 0;
        }
    }

}
