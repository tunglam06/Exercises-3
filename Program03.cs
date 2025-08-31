using System.Text;

namespace exercise_3;

internal class Program
{
    private static void Main(string[] args)
    {
        game_engine();
    }
    static void game_engine()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Chào mừng bạn đến với game đoán số!");
        int quỹ = 100;
        int sovanthang = 0, sovanthua = 0;

        do
        {
            if (quỹ <= 0)
            {
                Console.WriteLine("trò chơi kết thúc");
                break;
            }
            Console.WriteLine("Level:\n\tKhó: 4 lần chơi(thắng/thua 4$)\n\tTrung bình: 7 lần chơi(thắng/thua 7$)\n\tDễ: 10 lần chơi(thắng/thua 10$)");
            Console.Write("Nhập đọ khó mà bạn muốn (1-Khó, 2-Trung Bình, 3-Dễ): ");
            int level;
            while (!int.TryParse(Console.ReadLine(), out level) || level < 1 || level > 3)
            {
                Console.WriteLine("Vui lòng nhập lại level hợp lệ (từ 1-3): ");
            }
            int solanchoi;
            int cược;

            if (level == 1)
            {
                solanchoi = 4; cược = 4;
            }
            else if (level == 2)
            {
                solanchoi = 7; cược = 7;
            }
            else
            {
                solanchoi = 10; cược = 10;
            }

            Random rnd = new Random();
            int comp_num = rnd.Next(1, 101);

            bool win = false;
            for (int i = 0; i < solanchoi; i++)
            {
                Console.Write("{0}.Bạn hãy nhập số mà bạn đoán đi: ", i + 1);
                int user_num;
                while (!int.TryParse(Console.ReadLine(), out user_num) || user_num < 1 || user_num > 100)
                {
                    Console.Write("Vui lòng nhập lại số phù hợp (1~100): ");

                }
                if (user_num == comp_num)
                {
                    Console.WriteLine("Congratulations!");
                    win = true;
                    break;

                }
                else if (user_num < comp_num)
                {
                    Console.WriteLine("Số bạn nghĩ nhỏ hơn số của máy nghĩ đó !");
                }
                else
                {
                    Console.WriteLine("Số bạn nghĩ lớn hơn số của máy nghĩ đó !");

                }
                Console.WriteLine("Bạn còn {0} lần đoán", solanchoi - 1 - i);

                if (i == solanchoi && win == false)
                {
                    Console.WriteLine("Số máy tính chọn là: {0}\nGameover", comp_num);
                }

            }
            if (win)
            {
                quỹ += cược;
                sovanthang++;
                Console.WriteLine("Bạn đã thắng! Số tiền hiện tại của bạn là {0} và số ván thắng là {1}", quỹ, sovanthang);

            }
            else
            {
                quỹ -= cược;
                sovanthua++;
                Console.WriteLine("Bạn đã thua! Số tiền hiện tại của bạn là {0} và số ván thua là {1}", quỹ, sovanthua);

            }
            Console.WriteLine("Dám chơi tiếp không (điền c/k): ");
            string choice = Console.ReadLine();
            if (choice.ToLower().Equals("k"))
            {
                Console.WriteLine("Hẹn gặp lại");
                Console.ReadLine();
                break;
            }

        }
        while (true);
    }

    static void TaiXiu()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Console.WriteLine("Chào mừng cả nhà đến với game Tài Xỉu");

        int quỹ = 100;
        int sovanthang = 0, sovanthua = 0;

        do
        {
            if (quỹ == 0)
            {
                Console.WriteLine("Quỹ đã hết. Bạn không thể tiếp tục, vui lòng nạp tiền thêm");
                break;
            }
            Random rnd = new Random();
            int die1 = rnd.Next(1, 7);
            int die2 = rnd.Next(1, 7);
            int sum = die1 + die2;

            string guess;
            
          
            Console.Write("Bạn đoán Tài, Xỉu, hay 5 (Vui lòng nhập T, X,5): ");
            guess = Console.ReadLine();

            while (!(guess == "T" || guess == "X" || guess == "5"))
            {
                Console.Write("Vui lòng nhập lại lựa chọn hợp lệ (T,X,5): ");
                guess = Console.ReadLine();
            }

            if (guess == "T" && sum>5)
            {
                Console.WriteLine("Bạn đã thắng, congratulations!\n Vì tổng xúc xắc là {0}",sum);
                quỹ += 5;
                sovanthang++;
                Console.WriteLine("quỹ hiện tại là {0} ", quỹ);


            }

            else if (guess == "X" && sum<5)
            {
                Console.WriteLine("Bạn đã thắng,congratulations!\n Vì tổng xúc xắc là {0}",sum);
                quỹ += 5;
                sovanthang++;
                Console.WriteLine("quỹ hiện tại là {0} ", quỹ);
            }
            else if (guess == "5" && sum==5)
            {
                Console.WriteLine("Bạn đã thắng giải đặc biệt,congratulations!\n Vì tổng xúc xắc là {0}",sum);
                quỹ += 15;
                sovanthang++;
                Console.WriteLine("quỹ hiện tại là {0} ", quỹ);
            }
            else
            {
                Console.WriteLine("Game over\n Vì tổng xúc xắc là {0}",sum);
                quỹ -= 5;
                sovanthua++;
                Console.WriteLine("quỹ hiện tại là {0} ", quỹ);

            }

            Console.Write("Bạn dám chơi nữa không (điền c hoặc k): ");
            string choice = Console.ReadLine();
            if (choice.ToLower().Equals("k"))
            {
                Console.WriteLine("Bye. Hẹn gặp lại");
                break;
            }
                 
        }
        while (true);
        Console.WriteLine("Số ván thắng là {0}",sovanthang);
        Console.WriteLine("Số ván thua là {0}", sovanthua);
        Console.WriteLine("Số dư quỹ là {0}", quỹ);
        Console.ReadKey();




    }

    
            




               

            
        



        
    
}
