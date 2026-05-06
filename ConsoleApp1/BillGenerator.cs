using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    public class BillGenerator
    {
        private List<Item> _items;
        private Customer _customer;

        public BillGenerator(Customer customer)
        {
            this._customer = customer ?? throw new ArgumentNullException(nameof(customer));
            this._items = new List<Item>();
        }

        public void AddGoods(Item arg)
        {
            _items.Add(arg);
        }

        public Bill GenerateBill()
        {
            BillSummary summary = Process();
            return new Bill(summary);
        }

        public BillSummary Process()
        {
            BillSummary summary = new BillSummary
            {
                Customer = _customer,
                Items = new List<ItemSummary>(),
                TotalAmount = 0,
                TotalBonus = 0
            };

            foreach (var each in _items)
            {
                double itemSum = GetItemSum(each); // Стоимость товара без скидок
                double discount = each.GetDiscount(); // Скидка на товар
                double usedBonus = GetUsedBonus(each, itemSum - discount); // Использованные бонусы
                double thisAmount = itemSum - discount - usedBonus; // Итоговая сумма с учетом скидки и бонусов
                int bonus = each.GetBonus(); // Начисленные бонусы

                summary.Items.Add(new ItemSummary
                {
                    Title = each.Goods.getTitle(),
                    Price = each.Price,
                    Quantity = each.Quantity,
                    ItemSum = itemSum,
                    Discount = discount + usedBonus, // Общая скидка (скидка + использованные бонусы)
                    Total = thisAmount,
                    Bonus = bonus
                });

                summary.TotalAmount += thisAmount; // Итоговая сумма счета
                summary.TotalBonus += bonus; // Итоговые бонусы
            }

            return summary;
        }

        private double GetItemSum(Item item)
        {
            return item.Quantity * item.Price;
        }

        private double GetUsedBonus(Item item, double sumWithDiscount)
        {
            if (item.Goods.CanUseBonus(item.Quantity))
                return _customer.UseBonus((int)sumWithDiscount);
            return 0;
        }

    }

}
