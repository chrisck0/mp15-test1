public class Americano : Menu
{
    public static int TotalNum { get; private set; }

    public Americano() : base("아메리카노", 5000, MenuType.Drink, MenuNumber.Americano)
    {

    }

    public override int CalculatePrice()
    {
        return TotalNum * Price;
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
        return "[정가]";
    }
}