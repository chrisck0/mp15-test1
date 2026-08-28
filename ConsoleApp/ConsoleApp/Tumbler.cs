public class Tumbler : Menu
{
    const int EXTRA_OPTION_PRICE = 10000;
    public Tumbler() : base("텀블러", 60000, MenuType.Tumbler, MenuNumber.Tumbler, true)
    {

    }

    public override int CalculatePrice()
    {
        return TotalNum * Price + EXTRA_OPTION_PRICE * ExtraOptionNum;
    }

    public override void SetTotalNum(int num)
    {
        TotalNum = num;
    }

    public override void ResetTotalNum()
    {
        TotalNum = 0;
        ExtraOptionNum = 0;
    }

    public override string PriceType()
    {
        return $"기본 : +0원, 커스텀 : +{EXTRA_OPTION_PRICE}원";
    }

    public override void SetExtraOption(int num)
    {
        ExtraOptionNum = num;
    }
}