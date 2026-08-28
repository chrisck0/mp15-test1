public class PeachIceTea : Menu
{
    public static int TotalNum { get; private set; } = 0;

    public PeachIceTea() : base("복숭아 아이스티", 6000, MenuType.Drink)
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