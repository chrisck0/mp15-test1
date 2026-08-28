public abstract class Menu
{
    public string Name { get; protected set; }
    public int Price { get; protected set; }
    public MenuType MenuType { get; protected set; }
    public MenuNumber MenuNumber { get; protected set; }
    public int TotalNum { get; protected set; }
    public bool HasExtraOption { get; protected set; }
    public int ExtraOptionNum { get; protected set; }

    public Menu (string name, int price, MenuType type, MenuNumber number, bool hasExtraOption) {
        Name = name;
        Price = price;
        MenuType = type;
        MenuNumber = number;
        HasExtraOption = hasExtraOption;
    }

    public abstract int CalculatePrice();
    public abstract void SetTotalNum(int num);
    public abstract void ResetTotalNum();
    public abstract string PriceType();
    public virtual void SetExtraOption(int num) { }
}