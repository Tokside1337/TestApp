using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Goods
    {
        protected string _title;
        protected IDiscountStrategy _discountStrategy;
        protected IBonusStrategy _bonusStrategy;

        public Goods(string title,
                     IDiscountStrategy discountStrategy = null,
                     IBonusStrategy bonusStrategy = null)
        {
            _title = title;
            _discountStrategy = discountStrategy ?? new NoDiscountStrategy();
            _bonusStrategy = bonusStrategy ?? new NoBonusStrategy();
        }

        public string getTitle() => _title;

        public virtual double GetDiscount(int qty, double price)
            => _discountStrategy.CalculateDiscount(qty, price);

        public virtual int GetBonus(int qty, double price)
            => _bonusStrategy.Calculate(qty, price);

        public virtual bool CanUseBonus(int qty)
            => _bonusStrategy.CanUseBonus(qty);
    }

    public class RegularGoods : Goods
    {
        public RegularGoods(string title) : base(title, new PercentDiscountStrategy(0.03), new RegularBonusStrategy(0.05)) { }
    }

    public class SaleGoods : Goods
    {
        public SaleGoods(string title) : base(title, new PercentDiscountStrategy(0.01), new RegularBonusStrategy(0.01)) { }
    }

    public class SpecialOfferGoods : Goods
    {
        public SpecialOfferGoods(string title) : base(title, new SpecialOfferDiscountStrategy(0.005), new NoBonusStrategy()) { }
    }

}