using System.Reflection.Metadata;

public class Bag
{
    List<Menu> menus = new List<Menu>();
    public void Add(int menu, int extraOption, int amount)
    {
        foreach (Menu m in menus)
        {
            if (m.MenuNumber == (MenuNumber)menu)
            {
                AddIfHasExtraOption(m, extraOption, amount);

                m.SetTotalNum(m.TotalNum + amount);
                return;
            }
        }
        Menu newMenu = MenuNumberToMenu((MenuNumber)menu);
        AddIfHasExtraOption(newMenu, extraOption, amount);
        newMenu.SetTotalNum(amount);
        menus.Add(newMenu);
    }

    public void AddIfHasExtraOption(Menu menu, int extraOption, int amount)
    {
        if (extraOption != 0)
        {
            if (menu.HasExtraOption)
            {
                int previousNum = menu.ExtraOptionNum;
                menu.SetExtraOption(previousNum + amount);
            }
            else
            {
                Console.WriteLine("해당 메뉴는 추가 옵션이 없으므로 기본으로 제공됩니다.");
            }
        }
    }

    public bool CanChange(int menu, int amount)
    {
        foreach (Menu m in menus)
        {
            if (m.MenuNumber == (MenuNumber)menu)
            {
                m.SetTotalNum(amount);

                if (amount == 0)
                {
                    menus.Remove(m);
                }
                return true;
            }
        }
        return false;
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

    public void AddMenuCount(int[] soldMenuCount)
    {
        foreach (Menu menu in menus)
        {
            soldMenuCount[(int)menu.MenuNumber - 1] += menu.TotalNum;
        }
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

    public Menu MenuNumberToMenu(MenuNumber menuNumber)
    {
        switch (menuNumber)
        {
            case MenuNumber.Americano:
                return new Americano();

            case MenuNumber.PeachIceTea:
                return new PeachIceTea();

            case MenuNumber.ChocoCake:
                return new ChocoCake();

            case MenuNumber.Macaron:
                return new Macaron();

            case MenuNumber.Tumbler:
                return new Tumbler();

            case MenuNumber.AmericanoAndChocoCake:
                return new AmericanoAndChocoCake();
        }
        return new Americano();
    }
}