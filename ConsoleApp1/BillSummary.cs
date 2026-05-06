using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConsoleApp1
{

    public class BillSummary
    {
        public Customer Customer { get; set; }
        public List<ItemSummary> Items { get; set; }
        public double TotalAmount { get; set; }
        public int TotalBonus { get; set; }

        //  Дополнительные поля для отображения (если нужно)
        public string BillDate { get; set; } // Дата выставления счета
        public string BillNumber { get; set; } // Номер счета
    }

}
