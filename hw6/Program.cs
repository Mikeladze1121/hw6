using System.Security.Cryptography;

class Program
{
    public static void Main()
    {
        
        //1
        int[][] stSc = new int[3][];

        stSc[0] = new[] { 100, 90, 80 };
        stSc[1] = new[] { 95, 85 };
        stSc[2] = new[] { 87, 98, 100, 80 };

        for (int i = 0; i < stSc.Length; i++)
        {
            double sum = 0;

            for (int j = 0; j < stSc[i].Length; j++)
            {
                sum += stSc[i][j];
            }
            
            double average = sum / stSc[i].Length;

            Console.WriteLine($"{i+1} - studentis sashualo kula: {average}");
        }
        
        //2
        Random random = new Random();

        int[] pass = new int[10];

        for (int i = 0; i < pass.Length; i++)
        {
            pass[i] = random.Next(1000, 10000);
        }

        Console.WriteLine("sheiyvanet 4-nishna kodi: ");
        int input = Convert.ToInt32(Console.ReadLine());
        
        bool iscor = false;

        for (int i = 0; i < pass.Length; i++)
        {
            if (pass[i] == input)
            {
                iscor = true;
                break;
            }
            
        }
        if (iscor)
        {
            Console.WriteLine("Correct");
        }
        else
        {
            Console.WriteLine("Wrong");
        }
        
        //3
        int[] numbers = { 16, -7, 23, 7, -99, 8, 1 };

        int min = numbers[0];
        int max = numbers[0];

        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
            {
                max = numbers[i];
            }

            if (numbers[i] < min)
            {
                min = numbers[i];
            }
        }

        Console.WriteLine($"max: {max}");
        Console.WriteLine($"min: {min}");
        
        //4
        string[] words = { "gigi", "mikeladze", "20", "Kobuleti" };
        for (int i = 0; i < words.Length; i++)
        {
            string word = words[i];

            for (int j = 0; j < word.Length; j++)
            {
                Console.Write(word[j] + " ");
            }

            Console.WriteLine();
        }
        
        //5
        string[] emails = { "g_mikeladze@cu.edu.ge", "gigi.com" };

        for (int i = 0; i < emails.Length; i++)
        {
            string curr =  emails[i];
            bool iscorrect = false;

            for (int j = 0; j < curr.Length; j++)
            {
                if (curr[j] == '@')
                {
                    iscorrect = true;
                    break;
                }
            }

            if (iscorrect)
            {
                Console.WriteLine($"email {curr} sheicavs @-s");
            }
            else
            {
                Console.WriteLine($"email {curr} ar sheicavs @-s");
            }
        } 

    }
}