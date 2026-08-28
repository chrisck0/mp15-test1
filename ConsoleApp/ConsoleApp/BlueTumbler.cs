public class BlueTumbler : Menu
{
    public static int TotalNum = 0;
    public int DISCOUNT_RATE = 10;

    public BlueTumbler() : base("블루 텀블러", 3500, MenuType.Tumbler)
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