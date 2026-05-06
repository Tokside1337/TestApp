using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public interface IFileSource
    {
        Customer GetCustomer();
        int GetGoodsCount();
        (string title, string type) GetNextGood();
        int GetItemsCount();
        (int goodsId, double price, int quantity) GetNextItem();
    }



}
