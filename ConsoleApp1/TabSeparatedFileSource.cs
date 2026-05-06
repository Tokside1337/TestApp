using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    public class TabSeparatedFileSource : IFileSource
    {
        private readonly TextReader _reader;
        private string _nextLine;

        public TabSeparatedFileSource(TextReader reader)
        {
            _reader = reader ?? throw new ArgumentNullException(nameof(reader));
            _nextLine = GetNextLine();
        }

        private string GetNextLine()
        {
            string line = _reader.ReadLine();
            while (line != null && (line.Trim().StartsWith("#") || string.IsNullOrWhiteSpace(line.Trim())))
            {
                line = _reader.ReadLine();
            }
            _nextLine = line; // Assign the next line to _nextLine AFTER checking for comments and whitespace
            return _nextLine;
        }


        private string GetValue(string expectedKey)
        {
            if (_nextLine == null)
            {
                throw new FormatException("Unexpected end of file");
            }

            if (!_nextLine.TrimStart().StartsWith(expectedKey + ":"))
            {
                throw new FormatException($"Ожидался ключ '{expectedKey}', got '{_nextLine}'"); // Improved error message
            }
            string[] parts = _nextLine.Split(new char[] { ':' }, 2);
            if (parts.Length != 2)
            {
                throw new FormatException($"Неверный формат для ключа {expectedKey}.");
            }
            string value = parts[1].Trim();
            _nextLine = GetNextLine(); // Get the *next* line AFTER reading the value
            return value;
        }

        public Customer GetCustomer()
        {
            string customerLine = GetValue("customer");
            string[] parts = customerLine.Split(':');
            if (parts.Length != 2)
            {
                throw new FormatException("Неверный формат строки customer. Ожидается 'Name:Bonus'");
            }
            string name = parts[0].Trim();
            if (!int.TryParse(parts[1].Trim(), out int bonus))
            {
                throw new FormatException("Неверный формат для Bonus");
            }

            return new Customer(name, bonus);
        }

        public int GetGoodsCount()
        {
            return int.Parse(GetValue("GoodsTotalCount"));
        }

        public (string title, string type) GetNextGood()
        {
            string line = _nextLine; // Save current line
            _nextLine = GetNextLine(); // Get the *next* line, which might be null, a comment, or a real entry.

            if (line == null || line.StartsWith("#"))
            {
                return GetNextGood();  //Recursive call to skip comments or nulls.
            }

            string[] parts = line.Split(':');
            if (parts.Length != 2)
            {
                throw new FormatException("Неверный формат строки товара. Ожидается 'Title:Type'");
            }
            string title = parts[0].Trim();
            string type = parts[1].Trim();
            if (type == "REG") type = "regular";
            else if (type == "SAL") type = "sale";
            else if (type == "SPO") type = "specialoffer";
            return (title, type);
        }

        public int GetItemsCount()
        {
            return int.Parse(GetValue("ItemsTotalCount"));
        }

        public (int goodsId, double price, int quantity) GetNextItem()
        {
            string line = _nextLine;
            _nextLine = GetNextLine();  // Get the *next* line
            if (line == null || line.StartsWith("#"))
            {
                return GetNextItem(); //Recursive call to skip comments or nulls.
            }
            string[] parts = line.Split(':');
            if (parts.Length != 3)
            {
                throw new FormatException("Неверный формат строки элемента. Ожидается 'Id:Price:Quantity'");
            }

            if (!int.TryParse(parts[0].Trim(), out int goodsId))
            {
                throw new FormatException("Неверный формат для GoodsId");
            }
            if (!double.TryParse(parts[1].Trim(), out double price))
            {
                throw new FormatException("Неверный формат для Price");
            }
            if (!int.TryParse(parts[2].Trim(), out int quantity))
            {
                throw new FormatException("Неверный формат для Quantity");
            }
            return (goodsId, price, quantity);
        }
    }
}
