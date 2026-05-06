using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    public class Bill
    {
        public BillSummary Summary { get; private set; }

        public Bill(BillSummary summary)
        {
            this.Summary = summary;
        }
    }

    public class BillFileParser
    {
        public Bill Parse(TextReader reader)
        {
            var customer = ParseCustomer(reader);
            var goods = ParseGoods(reader);
            var billGenerator = new BillGenerator(customer);

            ParseItems(reader, goods, billGenerator);

            return billGenerator.GenerateBill();
        }

        private Customer ParseCustomer(TextReader reader)
        {
            string line = ReadNonCommentLine(reader);
            var parts = line.Split(':');
            string name = parts[1].Trim();

            line = ReadNonCommentLine(reader);
            parts = line.Split(':');
            int bonus = int.Parse(parts[1].Trim());

            return new Customer(name, bonus);
        }

        private Goods[] ParseGoods(TextReader reader)
        {
            string line = ReadNonCommentLine(reader);
            int goodsCount = int.Parse(line.Split(':')[1].Trim());
            var goods = new Goods[goodsCount];

            for (int i = 0; i < goodsCount; i++)
            {
                line = ReadNonCommentLine(reader);
                var goodsData = line.Split(':')[1].Trim().Split();
                string title = goodsData[0].Trim();
                string type = goodsData[1].Trim();

                goods[i] = GoodsFactory.Create(type, title);
            }

            return goods;
        }

        private void ParseItems(TextReader reader, Goods[] goods, BillGenerator billGenerator)
        {
            string line = ReadNonCommentLine(reader);
            int itemsCount = int.Parse(line.Split(':')[1].Trim());

            for (int i = 0; i < itemsCount; i++)
            {
                line = ReadNonCommentLine(reader);
                var itemData = line.Split(':')[1].Trim().Split();
                int goodsId = int.Parse(itemData[0]);
                double price = double.Parse(itemData[1]);
                int quantity = int.Parse(itemData[2]);

                billGenerator.AddGoods(new Item(goods[goodsId - 1], quantity, price));
            }
        }

        private string ReadNonCommentLine(TextReader reader)
        {
            string line;
            do
            {
                line = reader.ReadLine();
            } while (line != null && (line.StartsWith("#") || string.IsNullOrWhiteSpace(line)));

            return line ?? throw new InvalidOperationException("Неожиданный конец файла");
        }
    }

}
