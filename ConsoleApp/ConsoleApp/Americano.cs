public class Americano : Menu
{
    public static int TotalNum { get; private set; }

    public Americano() : base("아메리카노", 5000, MenuType.Drink)
    {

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