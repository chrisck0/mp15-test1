public class AmericanoAndChocoCake : Menu
{
    public AmericanoAndChocoCake() : base("아메리카노와 초코 케이크 세트", 12000, MenuType.Set, MenuNumber.AmericanoAndChocoCake, false)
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
        string priceType = $"세트 할인!";
        return priceType;
    }
}