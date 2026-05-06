using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public interface IDiscountStrategy
    {
        double CalculateDiscount(int quantity, double price);
    }

    public abstract class DiscountStrategyBase : IDiscountStrategy
    {
        protected readonly double _percent;

        protected DiscountStrategyBase(double percent)
        {
            _percent = percent;
        }

        public virtual double CalculateDiscount(int quantity, double price)
        {
            return quantity * price * _percent;
        }
    }

    public class PercentDiscountStrategy : DiscountStrategyBase
    {
        public PercentDiscountStrategy(double percent) : base(percent) { }

        // Можно добавить специфичную логику для процента, если нужно
        public override double CalculateDiscount(int quantity, double price)
        {
            return base.CalculateDiscount(quantity, price);
        }
    }

    public class RegularDiscountStrategy : DiscountStrategyBase
    {
        public RegularDiscountStrategy(double percent) : base(percent) { }

        // Можно добавить специфичную логику для обычной скидки, если нужно
        public override double CalculateDiscount(int quantity, double price)
        {
            return base.CalculateDiscount(quantity, price);
        }
    }

    public class SaleDiscountStrategy : DiscountStrategyBase
    {
        public SaleDiscountStrategy(double percent) : base(percent) { }

        // Можно добавить специфичную логику для скидки на распродажу, если нужно
        public override double CalculateDiscount(int quantity, double price)
        {
            return base.CalculateDiscount(quantity, price);
        }
    }

    public class SpecialOfferDiscountStrategy : IDiscountStrategy
    {
        private readonly double _percent;

        public SpecialOfferDiscountStrategy(double percent)
        {
            _percent = percent;
        }

        public double CalculateDiscount(int quantity, double price)
        {
            // Например, если покупаем больше 1 товара, то применяем скидку
            if (quantity > 1)
            {
                return quantity * price * _percent;
            }
            return 0;
        }
    }

    public class NoDiscountStrategy : IDiscountStrategy
    {
        public double CalculateDiscount(int quantity, double price) => 0;
    }



}
