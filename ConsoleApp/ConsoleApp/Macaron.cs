public class Macaron : Menu
{
    public static int TotalNum { get; private set; } = 0;
    public int DISCOUNT_RATE = 10;
    public int DISCOUNT_COUNT = 5;

    public Macaron() : base("마카롱", 3500, MenuType.Dessert)
    {
        TotalNum++;
    }

    public override int CalculatePrice()
    {
        if (TotalNum >= DISCOUNT_COUNT)
        {
            return Price * (100 - DISCOUNT_RATE) / 100;
        }
        else
        {
            return Price;
        }
    }

    public override void ResetTotalNum()
    {
        TotalNum = 0;
    }
}