namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bag bag = new Bag();
            while (Store.IsOpen)
            {
                Console.Clear();
                Store.PrintStoreInfo(bag);
                int action = ConsoleInput.ReadIntInRange("번호 : ", 0, 4);
                int menuNumber;
                int menuAmount;

                switch (action)
                {
                    // 분류별 메뉴판
                    case 0:
                        Store.PrintStoreMenuType();
                        int menuTypeNumber = ConsoleInput.ReadIntInRange("분류 번호 : ", 1, Store.TOTAL_MENU_TYPE);
                        Store.PrintStoreMenuByType(menuTypeNumber);
                        ConsoleInput.Pause();
                        break;

                    // 담기
                    case 1:
                        menuNumber = ConsoleInput.ReadIntInRange("메뉴 번호 : ", 1, Store.TOTAL_MENU_NUM);
                        menuAmount = ConsoleInput.ReadIntAtLeast("수량 : ", 0);
                        bag.Add(menuNumber, menuAmount);
                        ConsoleInput.Pause();
                        break;

                    // 수량 변경
                    case 2:
                        menuNumber = ConsoleInput.ReadIntInRange("변경할 메뉴 번호 : ", 1, Store.TOTAL_MENU_NUM);
                        menuAmount = ConsoleInput.ReadIntAtLeast("변경 수량 : ", 0);
                        if (bag.CanChange(menuNumber, menuAmount))
                        {
                            Console.WriteLine("수량이 변경되었습니다.");
                        }
                        else
                        {
                            Console.WriteLine("장바구니에 해당 품목이 없습니다.");
                        }
                        ConsoleInput.Pause();
                        break;

                    // 전체 비우기
                    case 3:
                        bag.Clear();
                        ConsoleInput.Pause();
                        break;

                    // 결제
                    case 4:
                        if (bag.IsEmpty())
                        {
                            Console.WriteLine("장바구니가 비어있습니다.");
                            ConsoleInput.Pause();
                            break;
                        }

                        int totalPrice = bag.CalculateTotalPrice();
                        Console.WriteLine($"합계 금액 : {totalPrice}");
                        int payedMoney = ConsoleInput.ReadIntAtLeast("받은 금액 : ", 0);

                        if (payedMoney >= totalPrice)
                        {
                            Console.WriteLine($"거스름돈 {payedMoney - totalPrice}원입니다.");
                            Store.CalculateBag(bag);
                            bag.Clear();
                        }
                        else
                        {
                            Console.WriteLine($"{totalPrice - payedMoney}원이 모자랍니다.");
                        }

                        ConsoleInput.Pause();
                        break;

                    // 영업 종료
                    case 5:
                        Store.IsOpen = false;
                        Store.PrintTotalProfit();
                        break;
                }
            }
        }
    }
}
