using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class ItemSummary
    {
        public string Title { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public double ItemSum { get; set; }
        public double Discount { get; set; }
        public double Total { get; set; }
        public int Bonus { get; set; }

        //  Дополнительные поля для отображения (если нужно)
        public string Description { get; set; } // Описание товара
        public string ItemCode { get; set; } // Код товара
    }

}
