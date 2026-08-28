public abstract class Menu
{
    public string Name { get; protected set; }
    public int Price { get; protected set; }
    public MenuType menuType { get; protected set; }
    public MenuNumber menuNumber { get; protected set; }
    public static int TotalPrice { get; protected set; }

    public Menu (string name, int price, MenuType type, MenuNumber number) {
        Name = name;
        Price = price;
        menuType = type;
        menuNumber = number;
    }

    public abstract int CalculatePrice();
    public abstract void SetTotalNum(int num);
    public abstract void ResetTotalNum();
}