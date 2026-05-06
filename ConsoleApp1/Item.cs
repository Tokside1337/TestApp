using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Item
    {
        private Goods _goods;
        private int _quantity;
        private double _price;

        public Item(Goods goods, int quantity, double price)
        {
            _goods = goods;
            _quantity = quantity;
            _price = price;
        }

        public Goods Goods { get { return _goods; } } // Свойство Goods
        public int Quantity { get { return _quantity; } } // Свойство Quantity
        public double Price { get { return _price; } } // Свойство Price

        public int GetBonus()
        {
            return _goods.GetBonus(_quantity, _price);
        }

        public double GetDiscount()
        {
            return _goods.GetDiscount(_quantity, _price);
        }
    }
}
