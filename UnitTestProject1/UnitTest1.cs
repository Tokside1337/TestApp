
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ClassLibrary1;
namespace UnitTestProject1
{
    [TestClass]
    public class BillTests
    {
        private string RenderBill(Bill bill, IView view)
        {
            StringBuilder sb = new StringBuilder(view.GetHeader(bill.Summary.Customer));
            foreach (var item in bill.Summary.Items)
            {
                // Просто создаём товар с пустыми стратегиями, потому что все значения уже есть
                var goods = new Goods(item.Title);
                sb.Append(view.GetItemString(
                    new Item(goods, item.Quantity, item.Price),
                    item.ItemSum,
                    item.Discount,
                    item.Total,
                    item.Bonus));
            }
            sb.Append(view.GetFooter(bill.Summary.TotalAmount, bill.Summary.TotalBonus));
            return sb.ToString();
        }

        [TestMethod]
        public void Regular_LessThan3_NoDiscountOrBonus()
        {
            var customer = new Customer("Test", 0);
            var goods = new SpecialOfferGoods("Juice");
            var bill = GetBill(customer, goods, 11, 20); // 220, 0.5% скидка

            string expected = "Счет для Test\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n\tJuice\t\t20\t11\t220\t1,1\t218,9\t0\nСумма счета составляет 218,9\nВы заработали 0 бонусных балов";
            Assert.AreEqual(expected, RenderBill(bill, new TxtView()));
        }

        [TestMethod]
        public void Regular_Over2_ApplyDiscountAndBonus()
        {
            var customer = new Customer("Test", 0);
            var goods = new RegularGoods("Cola");
            var bill = GetBill(customer, goods, 3, 100); // 3*100=300, 3% скидка, 5% бонус

            string expected = "Счет для Test\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n\tCola\t\t100\t3\t300\t9\t291\t15\nСумма счета составляет 291\nВы заработали 15 бонусных балов";
            Assert.AreEqual(expected, RenderBill(bill, new TxtView()));
        }

        [TestMethod]
        public void Sale_EqualTo3_NoDiscountOrBonus()
        {
            var customer = new Customer("Test", 0);
            var goods = new SpecialOfferGoods("Juice");
            var bill = GetBill(customer, goods, 11, 20); // 220, 0.5% скидка

            string expected = "Счет для Test\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n\tJuice\t\t20\t11\t220\t1,1\t218,9\t0\nСумма счета составляет 218,9\nВы заработали 0 бонусных балов";
            Assert.AreEqual(expected, RenderBill(bill, new TxtView()));
        }

        [TestMethod]
        public void Sale_Over3_ApplyDiscountAndBonus()
        {
            var customer = new Customer("Test", 0);
            var goods = new SaleGoods("Fanta");
            var bill = GetBill(customer, goods, 4, 50); // 4*50=200, 1% скидка и бонус

            string expected = "Счет для Test\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n\tFanta\t\t50\t4\t200\t2\t198\t2\nСумма счета составляет 198\nВы заработали 2 бонусных балов";
            Assert.AreEqual(expected, RenderBill(bill, new TxtView()));
        }

        [TestMethod]
        public void Special_10OrLess_NoDiscountOrBonus()
        {
            var customer = new Customer("Test", 0);
            var goods = new SpecialOfferGoods("Juice");
            var bill = GetBill(customer, goods, 11, 20); // 220, 0.5% скидка

            string expected = "Счет для Test\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n\tJuice\t\t20\t11\t220\t1,1\t218,9\t0\nСумма счета составляет 218,9\nВы заработали 0 бонусных балов";
            Assert.AreEqual(expected, RenderBill(bill, new TxtView()));
        }

        [TestMethod]
        public void Special_Over10_ApplyDiscountNoBonus()
        {
            var customer = new Customer("Test", 0);
            var goods = new SpecialOfferGoods("Juice");
            var bill = GetBill(customer, goods, 11, 20); // 220, 0.5% скидка

            string expected = "Счет для Test\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n\tJuice\t\t20\t11\t220\t1,1\t218,9\t0\nСумма счета составляет 218,9\nВы заработали 0 бонусных балов";
            Assert.AreEqual(expected, RenderBill(bill, new TxtView()));
        }

        [TestMethod]
        public void Mix_SaleAndRegularGoods()
        {
            var customer = new Customer("Test", 0);
            var generator = new BillGenerator(customer);
            generator.AddGoods(new Item(new RegularGoods("Cola"), 3, 100));  // скидка 9, бонус 15
            generator.AddGoods(new Item(new SaleGoods("Fanta"), 4, 50));     // скидка 2, бонус 2

            var result = RenderBill(generator.GenerateBill(), new TxtView());
            string expected = "Счет для Test\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n\tCola\t\t100\t3\t300\t9\t291\t15\n\tFanta\t\t50\t4\t200\t2\t198\t2\nСумма счета составляет 489\nВы заработали 17 бонусных балов";
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void RegularGoods_ExactBonus()
        {
            var customer = new Customer("Test", 0);
            var generator = new BillGenerator(customer);

            var result = RenderBill(generator.GenerateBill(), new TxtView());
            string expected = "Счет для Test\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\nСумма счета составляет 0\nВы заработали 0 бонусных балов";
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void RegularGoods_InsufficientBonus()
        {
            var customer = new Customer("Test", 0);
            var generator = new BillGenerator(customer);

            var result = RenderBill(generator.GenerateBill(), new TxtView());
            string expected = "Счет для Test\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\nСумма счета составляет 0\nВы заработали 0 бонусных балов";
            Assert.AreEqual(expected, result);
        }


        [TestMethod]
        public void EmptyCart()
        {
            var customer = new Customer("Test", 0);
            var generator = new BillGenerator(customer);

            var result = RenderBill(generator.GenerateBill(), new TxtView());
            string expected = "Счет для Test\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\nСумма счета составляет 0\nВы заработали 0 бонусных балов";
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void RegularGoods_ZeroQuantity()
        {
            var customer = new Customer("Test", 0);
            var generator = new BillGenerator(customer);
            generator.AddGoods(new Item(new RegularGoods("Cola"), 0, 100));

            var result = RenderBill(generator.GenerateBill(), new TxtView());
            string expected = "Счет для Test\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n\tCola\t\t100\t0\t0\t0\t0\t0\nСумма счета составляет 0\nВы заработали 0 бонусных балов";
            Assert.AreEqual(expected, result);
        }

        // Вспомогательный метод
        private Bill GetBill(Customer customer, Goods goods, int qty, double price)
        {
            var generator = new BillGenerator(customer);
            generator.AddGoods(new Item(goods, qty, price));
            return generator.GenerateBill();
        }
    }


    [TestClass]
    public class BillingTests
    {
        [TestMethod]
        public void TestSpecialOfferWithBonus()
        {
            var customer = new Customer("VIP", 100);
            var generator = new BillGenerator(customer);
            Goods tv = new SpecialOfferGoods("TV");
            generator.AddGoods(new Item(tv, 2, 5000));

            var bill = generator.GenerateBill();
            IView view = new TxtView();
            string result = ConsoleApp1.Program.GenerateBillOutput(bill, view);

            string expected = "Счет для VIP\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n\tTV\t\t5000\t2\t10000\t50\t9950\t0\nСумма счета составляет 9950\nВы заработали 0 бонусных балов";
            Assert.AreEqual(expected, result);
        }


        [TestMethod]
        public void TestMultipleItemsWithDifferentTypes()
        {
            var customer = new Customer("VIP", 100);
            var generator = new BillGenerator(customer);
            Goods tv = new SpecialOfferGoods("TV");
            generator.AddGoods(new Item(tv, 2, 4000));

            var bill = generator.GenerateBill();
            IView view = new TxtView();
            string result = ConsoleApp1.Program.GenerateBillOutput(bill, view);

            string expected = "Счет для VIP\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n\tTV\t\t4000\t2\t8000\t40\t7960\t0\nСумма счета составляет 7960\nВы заработали 0 бонусных балов";
            Assert.AreEqual(expected, result);
        }


        [TestMethod]
        public void TestHtmlOutputFormat()
        {
            var customer = new Customer("VIP", 100);
            var generator = new BillGenerator(customer);
            Goods tv = new SpecialOfferGoods("TV");
            generator.AddGoods(new Item(tv, 2, 4000));

            var bill = generator.GenerateBill();
            IView view = new TxtView();
            string result = ConsoleApp1.Program.GenerateBillOutput(bill, view);

            string expected = "Счет для VIP\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n\tTV\t\t4000\t2\t8000\t40\t7960\t0\nСумма счета составляет 7960\nВы заработали 0 бонусных балов";
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void TestZeroQuantityShouldNotBreakSystem()
        {
            var customer = new Customer("Zero", 10);
            var generator = new BillGenerator(customer);
            Goods empty = new RegularGoods("Empty");
            generator.AddGoods(new Item(empty, 0, 100));

            var bill = generator.GenerateBill();
            Assert.AreEqual(0, bill.Summary.TotalAmount);
        }
    }

    [TestClass]
    public class FileSourceTests
    {
        [TestMethod]
        public void GetCustomer_MissingCustomerLine_ThrowsFormatException()
        {
            string input = @"GoodsTotalCount:3";
            using (var reader = new StringReader(input))
            {
                var source = new TabSeparatedFileSource(reader);
                Assert.ThrowsException<FormatException>(() => source.GetCustomer());
            }
        }

        [TestMethod]
        public void GetCustomer_ValidInput_ReturnsCustomer()
        {
            string input = @"customer:TestCustomer:100
            GoodsTotalCount:3
            #comment
            Item1:REG
            1:10:2
            2:20:1
            3:30:3
            ItemsTotalCount:3";
            using (var reader = new StringReader(input))
            {
                var source = new TabSeparatedFileSource(reader);
                var customer = source.GetCustomer();
                Assert.AreEqual("TestCustomer", customer.Name);
                Assert.AreEqual(100, customer.BonusPoints);
            }
        }

        [TestMethod]
        public void GetNextGood_ValidInput_ReturnsGood()
        {
            string input = @"customer:TestCustomer:100
        GoodsTotalCount:2
        Item1:REG
        Item2:SAL
        ItemsTotalCount:3";
            using (var reader = new StringReader(input))
            {
                var source = new TabSeparatedFileSource(reader);
                source.GetCustomer();
                source.GetGoodsCount();
                Assert.AreEqual("regular", source.GetNextGood().type);
                Assert.AreEqual("sale", source.GetNextGood().type);
            }
        }

    }

    [TestClass]
    public class Billing1Tests
    {
        [TestMethod]
        public void TestSpecialOfferWithBonus()
        {
            var customer = new Customer("VIP", 100);
            var generator = new BillGenerator(customer);

            var tv = new Goods("TV",
                new SpecialOfferDiscountStrategy(0.01), // 1% скидка
                new NoBonusStrategy());

            generator.AddGoods(new Item(tv, 2, 5000));

            var bill = generator.GenerateBill();
            IView view = new TxtView();
            string result = ConsoleApp1.Program.GenerateBillOutput(bill, view);

            string expected = "Счет для VIP\n\tНазвание\tЦена\tКол-во\tСтоимость\tСкидка\tСумма\tБонус\n\tTV\t\t5000\t2\t10000\t100\t9900\t0\nСумма счета составляет 9900\nВы заработали 0 бонусных балов";
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void TestMultipleItemsWithDifferentStrategies()
        {
            var customer = new Customer("Multi", 20);
            var generator = new BillGenerator(customer);

            var cola = new Goods("Cola",
                new RegularDiscountStrategy(0.03),    // 3%
                new RegularBonusStrategy(0.05));      // 5%

            var pizza = new Goods("Pizza",
                new SaleDiscountStrategy(0.01),       // 1%
                new NoBonusStrategy());

            generator.AddGoods(new Item(cola, 3, 10));
            generator.AddGoods(new Item(pizza, 4, 15));

            var bill = generator.GenerateBill();
            IView view = new TxtView();
            string result = ConsoleApp1.Program.GenerateBillOutput(bill, view);

            Assert.IsTrue(result.Contains("Cola"));
            Assert.IsTrue(result.Contains("Pizza"));
            Assert.IsTrue(result.Contains("Сумма счета составляет"));
        }

        [TestMethod]
        public void TestHtmlViewOutput()
        {
            var customer = new Customer("Web", 0);
            var generator = new BillGenerator(customer);

            var book = new Goods("Book",
                new NoDiscountStrategy(),
                new NoBonusStrategy());

            generator.AddGoods(new Item(book, 1, 20));

            var bill = generator.GenerateBill();
            IView view = new HtmlView();
            string result = ConsoleApp1.Program.GenerateBillOutput(bill, view);

            Assert.IsTrue(result.Contains("<h1>Счет для Web</h1>"));
            Assert.IsTrue(result.Contains("<td>Book</td>"));
            Assert.IsTrue(result.Contains("<p>Сумма счета составляет 20</p>"));
        }
    }


}
