using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    public class BillFactory
    {
        private readonly IFileSource _fileSource;

        public BillFactory(IFileSource fileSource)
        {
            _fileSource = fileSource ?? throw new ArgumentNullException(nameof(fileSource));
        }
        
        public Bill CreateBill()
        {
            try
            {
                // 1. Получаем данные покупателя
                var customer = _fileSource.GetCustomer();
                if (customer == null)
                {
                    throw new InvalidOperationException("Не удалось загрузить данные покупателя.");
                }

                var generator = new BillGenerator(customer);

                // 2. Читаем товары
                var goods = LoadGoods();
                if (goods == null || goods.Length == 0)
                {
                    throw new InvalidOperationException("Не удалось загрузить товары.");
                }

                // 3. Читаем элементы заказа
                LoadItems(generator, goods);

                return generator.GenerateBill();
            }
            catch (Exception ex)
            {
                // Логирование или другое обработка ошибки
                Console.WriteLine($"Ошибка при создании счета: {ex.Message}");
                throw;
            }
        }

        private Goods[] LoadGoods()
        {
            int goodsCount = _fileSource.GetGoodsCount();
            if (goodsCount <= 0)
            {
                Console.WriteLine("Нет доступных товаров.");
                return Array.Empty<Goods>(); // Возвращаем пустой массив, если товаров нет
            }

            var goods = new Goods[goodsCount];

            for (int i = 0; i < goodsCount; i++)
            {
                var (title, type) = _fileSource.GetNextGood();
                if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(type))
                {
                    Console.WriteLine("Некорректные данные о товаре.");
                    continue; // Пропускаем товар с некорректными данными
                }
                goods[i] = GoodsFactory.Create(type, title); // Создаем товар
            }

            return goods;
        }

        private void LoadItems(BillGenerator generator, Goods[] goods)
        {
            int itemsCount = _fileSource.GetItemsCount();
            if (itemsCount <= 0)
            {
                Console.WriteLine("Нет элементов для добавления в счет.");
                return;
            }

            for (int i = 0; i < itemsCount; i++)
            {
                var (goodsId, price, quantity) = _fileSource.GetNextItem();

                // Проверяем корректность данных
                if (goodsId <= 0 || goodsId > goods.Length)
                {
                    Console.WriteLine($"Некорректный ID товара: {goodsId}");
                    continue; // Пропускаем элемент с некорректным ID
                }

                if (price <= 0 || quantity <= 0)
                {
                    Console.WriteLine($"Некорректная цена или количество для товара ID {goodsId}");
                    continue; // Пропускаем элемент с некорректной ценой или количеством
                }

                generator.AddGoods(new Item(goods[goodsId - 1], quantity, price)); // Добавляем элемент
            }
        }
    }

}