using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class YamlFileSource : IFileSource
    {
        private readonly TextReader _reader;
        private string _nextLine;

        public YamlFileSource(TextReader reader)
        {
            _reader = reader ?? throw new ArgumentNullException(nameof(reader));
            _nextLine = GetNextLine();
        }

        private string GetNextLine()
        {
            string line;
            do
            {
                line = _reader.ReadLine();
            } while (line != null && (line.Trim().StartsWith("#") || string.IsNullOrWhiteSpace(line.Trim())));
            return line;
        }

        private string GetValue(string expectedKey)
        {
            if (_nextLine == null) throw new FormatException("Unexpected end of file");
            if (!(_nextLine.TrimStart().StartsWith(expectedKey + ":")))
                throw new FormatException($"Ожидался ключ '{expectedKey}'");

            string value = _nextLine.Split(':')[1].Trim();
            _nextLine = GetNextLine();
            return value;
        }

        public Customer GetCustomer()
        {
            string name = GetValue("CustomerName");

            // Используем TryParse для безопасного преобразования
            int bonus = TryParseInt(GetValue("CustomerBonus"));

            return new Customer(name, bonus);
        }

        public int GetGoodsCount() => TryParseInt(GetValue("GoodsTotalCount"));

        public (string title, string type) GetNextGood()
        {
            string line = _nextLine;
            _nextLine = GetNextLine();

            // Пропускаем комментарии или пустые строки
            if (line == null || line.StartsWith("#"))
            {
                line = _nextLine;
                _nextLine = GetNextLine();
            }

            string[] parts = line.Split(':');
            if (parts.Length != 3) throw new FormatException("Неверный формат строки товара");

            string title = parts[1].Trim();
            string type = parts[2].Trim();

            // Преобразуем тип товара в нужный формат
            if (type == "REG") type = "regular";
            else if (type == "SAL") type = "sale";
            else if (type == "SPO") type = "specialoffer";

            return (title, type);
        }

        public int GetItemsCount() => TryParseInt(GetValue("ItemsTotalCount"));

        public (int goodsId, double price, int quantity) GetNextItem()
        {
            string line = _nextLine;
            _nextLine = GetNextLine();

            if (line == null || line.StartsWith("#"))
            {
                line = _nextLine;
                _nextLine = GetNextLine();
            }

            string[] parts = line.Split(':');
            if (parts.Length != 4) throw new FormatException("Неверный формат строки товара");

            // Преобразуем данные с безопасным парсингом
            int goodsId = TryParseInt(parts[1]);
            double price = TryParseDouble(parts[2]);
            int quantity = TryParseInt(parts[3]);

            return (goodsId, price, quantity);
        }

        // Метод для безопасного преобразования строки в int
        private int TryParseInt(string value)
        {
            if (!int.TryParse(value, out int result))
            {
                throw new FormatException($"Невалидное значение для целого числа: {value}");
            }
            return result;
        }

        // Метод для безопасного преобразования строки в double
        private double TryParseDouble(string value)
        {
            if (!double.TryParse(value, out double result))
            {
                throw new FormatException($"Невалидное значение для числа с плавающей запятой: {value}");
            }
            return result;
        }
    }

}
