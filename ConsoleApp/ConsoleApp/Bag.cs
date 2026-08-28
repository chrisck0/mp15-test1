using System.Reflection.Metadata;

public class Bag
{
    List<Menu> menus = new List<Menu>();
    public void Add(int menu, int amount)
    {
        MenuNumber menuNumber = (MenuNumber)menu;

        switch (menuNumber)
        {
            case MenuNumber.Americano:
                Americano americano = new Americano();
                menus.Add(americano);
                americano.SetTotalNum(amount);
                break;

            case MenuNumber.PeachIceTea:
                PeachIceTea peachIceTea = new PeachIceTea();
                menus.Add(peachIceTea);
                peachIceTea.SetTotalNum(amount);
                break;

            case MenuNumber.ChocoCake:
                ChocoCake chocoCake = new ChocoCake();
                menus.Add(chocoCake);
                chocoCake.SetTotalNum(amount);
                break;

            case MenuNumber.Macaron:
                Macaron macaron = new Macaron();
                menus.Add(macaron);
                macaron.SetTotalNum(amount);
                break;

            case MenuNumber.BlueTumbler:
                BlueTumbler blueTumbler = new BlueTumbler();
                menus.Add(blueTumbler);
                blueTumbler.SetTotalNum(amount);
                break;
        }
    }

    public void Clear()
    {
        foreach (Menu menu in menus)
        {
            menu.ResetTotalNum();
        }
        menus.Clear();
    }

    public int CalculateTotalPrice()
    {
        int totalPrice = 0;
        foreach (Menu menu in menus)
        {
            totalPrice += menu.CalculatePrice();
        }
        return totalPrice;
    }

    public void PrintBag()
    {
        Console.WriteLine("[장바구니]");
        foreach (Menu menu in menus)
        {
            Console.WriteLine($"  {menu.Name} x{menu.TotalNum}  {menu.CalculatePrice()}원");
        }

        if (menus.Count > 0)
        {
            Console.WriteLine($"  합계 : {CalculateTotalPrice()}원");
        }
    }

    public bool IsEmpty()
    {
        return menus.Count == 0;
    }
}