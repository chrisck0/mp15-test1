public abstract class Menu
{
    public string Name { get; protected set; }
    public int Price { get; protected set; }
    public MenuType menuType;
    public static int TotalPrice { get; protected set; }

    public Menu (string name, int price, MenuType type) {
        Name = name;
        Price = price;
        menuType = type;
    }

    public abstract int CalculatePrice();
    public abstract void SetTotalNum(int num);
    public abstract void ResetTotalNum();
}