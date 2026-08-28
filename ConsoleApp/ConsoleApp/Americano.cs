public class Americano : Menu
{
    const int EXTRA_OPTION_PRICE = 500;
    private int extraOptionNum = 0;
    public Americano() : base("아메리카노", 5000, MenuType.Drink, MenuNumber.Americano, true)
    {

    }

    public override int CalculatePrice()
    {
        return TotalNum * Price + EXTRA_OPTION_PRICE * extraOptionNum;
    }

    public override void SetTotalNum(int num)
    {
        TotalNum = num;
    }

    public override void ResetTotalNum()
    {
        TotalNum = 0;
        extraOptionNum = 0;
    }

    public override string PriceType()
    {
        return $"기본 : +0원, 샷 추가: +{EXTRA_OPTION_PRICE}원";
    }

    public override void SetExtraOption(int num)
    {
        extraOptionNum = num;
    }
}