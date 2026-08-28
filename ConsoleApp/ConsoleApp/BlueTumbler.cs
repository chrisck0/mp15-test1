public class BlueTumbler : Menu
{
    public static int TotalNum { get; private set; }

    public BlueTumbler() : base("블루 텀블러", 60000, MenuType.Tumbler, MenuNumber.BlueTumbler, false)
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
}