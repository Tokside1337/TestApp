using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public interface IView
    {
        string GetHeader(Customer customer);
        string GetFooter(double totalAmount, int totalBonus);
        string GetItemString(Item item, double itemSum, double totalDiscount, double thisAmount, int bonus);
    }
}
