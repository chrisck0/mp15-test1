public class BlueTumbler : Menu
{
    public static int TotalNum { get; private set; }

    public BlueTumbler() : base("블루 텀블러", 3500, MenuType.Tumbler, MenuNumber.BlueTumbler)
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