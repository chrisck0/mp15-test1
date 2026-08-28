public abstract class Menu
{
    public string Name { get; protected set; }
    public int Price { get; protected set; }
    public MenuType MenuType { get; protected set; }
    public MenuNumber MenuNumber { get; protected set; }
    public static int TotalPrice { get; protected set; }

    public Menu (string name, int price, MenuType type, MenuNumber number) {
        Name = name;
        Price = price;
        MenuType = type;
        MenuNumber = number;
    }

    public abstract int CalculatePrice();
    public abstract void SetTotalNum(int num);
    public abstract void ResetTotalNum();
    public abstract string PriceType();
}