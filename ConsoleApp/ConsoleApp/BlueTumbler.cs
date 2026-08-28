public class BlueTumbler : Menu
{
    public static int TotalNum { get; private set; }
    public int DISCOUNT_RATE = 10;

    public BlueTumbler() : base("블루 텀블러", 3500, MenuType.Tumbler)
    {
        TotalNum++;
    }

    public override int CalculatePrice()
    {
        return Price;
    }
    public override void SetTotalNum(int num)
    {
        TotalNum = num;
    }

    public override void ResetTotalNum()
    {
        TotalNum = 0;
    }
}