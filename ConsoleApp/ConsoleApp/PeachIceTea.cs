public class PeachIceTea : Menu
{
    public static int TotalNum { get; private set; }

    public PeachIceTea() : base("복숭아 아이스티", 6000, MenuType.Drink, MenuNumber.PeachIceTea, false)
    {
        TotalNum++;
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