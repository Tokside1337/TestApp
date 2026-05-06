using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class TxtView : IView
    {
        public string GetHeader(Customer customer)
        {
            return $"Счет для {customer.Name}\n" +
                   "\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n";
        }

        public string GetItemString(Item item, double itemSum, double totalDiscount, double thisAmount, int bonus)
        {
            return $"\t{item.Goods.getTitle()}\t\t" +
                   $"{Format(item.Price)}\t" +
                   $"{item.Quantity}\t" +
                   $"{Format(itemSum)}\t" +
                   $"{Format(totalDiscount)}\t" +
                   $"{Format(thisAmount)}\t" +
                   $"{bonus}\n";
        }

        public string GetFooter(double totalAmount, int totalBonus)
        {
            return $"Сумма счета составляет {Format(totalAmount)}\n" +
                   $"Вы заработали {totalBonus} бонусных балов";
        }

        private string Format(double value)
        {
            return value % 1 == 0
                ? ((int)value).ToString()
                : value.ToString("0.##"); // убирает лишние нули, но оставляет до 2 знаков
        }
    }
}
