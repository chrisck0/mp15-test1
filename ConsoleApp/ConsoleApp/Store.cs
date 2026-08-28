public static class Store
{
    public const string STORE_NAME = "별다방";
    public const int TOTAL_MENU_NUM = 5;
    public const int TOTAL_MENU_TYPE = 3;

    public static bool IsOpen = true;
    private static int _orderNum = 0;
    private static int _totalProfit = 0;

    public static void PrintStoreInfo(Bag bag)
    {
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"{STORE_NAME} 주문 키오스크");
        Console.WriteLine("----------------------------------------");
        PrintMenu();
        Console.WriteLine("----------------------------------------");
        bag.PrintBag();
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("0. 분류별 메뉴판   1. 담기   2. 수량 변경   3. 전체 비우기   4. 결제   5. 영업 종료");
    }

    public static void PrintMenu()
    {
        Console.WriteLine("[메뉴판]");
        Menu[] menus = new Menu[]
        {
            new Americano(),
            new PeachIceTea(),
            new ChocoCake(),
            new Macaron(),
            new BlueTumbler()
        };

        foreach (Menu menu in menus) {
            Console.WriteLine($"  {(int)menu.MenuNumber}. {menu.Name} ({MenuTypeToKR(menu.MenuType)})  {menu.Price}원  [{menu.PriceType()}]");
        }
    }

    public static void PrintStoreMenuType()
    {
        for (int i = 1;  i <= TOTAL_MENU_TYPE; i++)
        {
            Console.Write($"{i}. {MenuTypeToKR((MenuType)i)}   ");
        }
        Console.WriteLine();
    }

    public static void PrintStoreMenuByType(int num)
    {
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"[{MenuTypeToKR((MenuType)num)} 메뉴판]");

        Menu[] menus = new Menu[]
        {
            new Americano(),
            new PeachIceTea(),
            new ChocoCake(),
            new Macaron(),
            new BlueTumbler()
        };

        foreach (Menu menu in menus)
        {
            if (menu.MenuType == (MenuType)num)
            {
                Console.WriteLine($"  {(int)menu.MenuNumber}. {menu.Name} ({MenuTypeToKR(menu.MenuType)})  {menu.Price}원  [{menu.PriceType()}]");
            }
        }
    }

    public static void CalculateBag(Bag bag)
    {
        _orderNum++;
        _totalProfit += bag.CalculateTotalPrice();
    }

    public static void PrintTotalProfit()
    {
        Console.WriteLine($"총 주문 건수: {_orderNum}");
        Console.WriteLine($"총 매출액: {_totalProfit}");
    }

    public static string MenuTypeToKR(MenuType menuType)
    {
        switch(menuType)
        {
            case MenuType.Drink:
                return "음료";
            case MenuType.Dessert:
                return "디저트";
            case MenuType.Tumbler:
                return "텀블러";
        }
        return "";
    }
}