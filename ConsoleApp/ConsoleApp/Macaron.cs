public class Macaron : Menu
{
    public static int TotalNum { get; private set; }
    public int DISCOUNT_RATE = 10;
    public int DISCOUNT_COUNT = 5;

    public Macaron() : base("마카롱", 3500, MenuType.Dessert, MenuNumber.Macaron, true)
    {
        TotalNum++;
    }

    public override int CalculatePrice()
    {
        if (TotalNum >= DISCOUNT_COUNT)
        {
            return TotalNum * Price * (100 - DISCOUNT_RATE) / 100;
        }
        else
        {
            return TotalNum * Price;
        }
    }
    public override void SetTotalNum(int num)
    {
        TotalNum = num;
    }

    public override void ResetTotalNum()
    {
        TotalNum = 0;
    }

    public override string PriceType()
    {
        string priceType = $"{DISCOUNT_COUNT}개 이상 {DISCOUNT_RATE}% 할인";
        return priceType;
    }
}