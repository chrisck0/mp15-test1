public class Tumbler : Menu
{
    public Tumbler() : base("텀블러", 60000, MenuType.Tumbler, MenuNumber.Tumbler)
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
        return "정가";
    }
}