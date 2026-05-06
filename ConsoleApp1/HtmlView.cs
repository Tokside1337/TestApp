using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class HtmlView : IView
    {
        public string GetHeader(Customer customer)
        {
            return $"<h1>Счет для {customer.Name}</h1>\n<table>\n<tr><th>Название</th><th>Цена</th><th>Кол-во</th><th>Стоимость</th><th>Скидка</th><th>Сумма</th><th>Бонус</th></tr>";
        }

        public string GetFooter(double totalAmount, int totalBonus)
        {
            return $"</table>\n<p>Сумма счета составляет {totalAmount}</p>\n<p>Вы заработали {totalBonus} бонусных балов</p>";
        }

        public string GetItemString(Item item, double itemSum, double totalDiscount, double thisAmount, int bonus)
        {
            return $"<tr><td>{item.Goods.getTitle()}</td><td>{item.Price}</td><td>{item.Quantity}</td><td>{itemSum}</td><td>{totalDiscount}</td><td>{thisAmount}</td><td>{bonus}</td></tr>";
        }
    }
}
