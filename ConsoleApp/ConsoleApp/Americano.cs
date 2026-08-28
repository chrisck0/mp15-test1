public class Americano : Menu
{
    public static int TotalNum { get; private set; } = 0;

    public Americano() : base("아메리카노", 5000, MenuType.Drink)
    {
        TotalNum++;
    }

    public override int CalculatePrice()
    {
        return Price;
    }

    public override void ResetTotalNum()
    {
        TotalNum = 0;
    }
}