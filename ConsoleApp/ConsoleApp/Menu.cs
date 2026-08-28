public abstract class Menu
{
    public bool IsDiscountable { get; protected set; }

    public string Name { get; protected set; }
    public int Price { get; protected set; }
    public MenuType MenuType { get; protected set; }
    public MenuNumber MenuNumber { get; protected set; }
    public static int TotalPrice { get; protected set; }

    public Menu (string name, int price, MenuType type, MenuNumber number, bool isDiscountable) {
        Name = name;
        Price = price;
        MenuType = type;
        MenuNumber = number;
        IsDiscountable = isDiscountable;
    }

    public abstract int CalculatePrice();
    public abstract void SetTotalNum(int num);
    public abstract void ResetTotalNum();
}