using System;
using System.IO;

class Program
{
    // 1.
    static bool IsFibonacci(int n)
    {
        if (n < 0)
        {
            return false;
        }
        int a = 0, b = 1;
        while (b < n)
        {
            int temp = b;
            b += a;
            a = temp;
        }
        return b == n;
    }

    static void Main()
    {
        // Task 1
        Random random = new Random();

        int count = 0;
        int fibonacciCount = 0;
        using (StreamWriter file = new StreamWriter("Numbers.txt"))
        using (StreamWriter fibonacci = new StreamWriter("Fibonacci.txt"))
        {
            for (int i = 0; i < 100; i++)
            {
                int randomNumber = random.Next(1, 1001);

                if (IsFibonacci(randomNumber))
                {
                    fibonacciCount++;
                    fibonacci.WriteLine(randomNumber);
                }
                else
                {
                    count++;
                    file.WriteLine(randomNumber);
                }
            }
        }

        Console.WriteLine("Total numbers: 100");
        Console.WriteLine("Normal numbers: " + count);
        Console.WriteLine("Fibonacci numbers: " + fibonacciCount);

        // Task 2
        string path = "Text.txt";

        Console.Write("Enter word to search: ");
        string searchWord = Console.ReadLine();

        Console.Write("Enter replacement word: ");
        string replacementWord = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found!");
            return;
        }

        string text = File.ReadAllText(path);

        int count1 = 0;
        int position = 0;
        while((position = text.IndexOf(searchWord, position, StringComparison.OrdinalIgnoreCase)) != -1)
        {
            count1++;
            position += searchWord.Length;
        }

        text = text.Replace(searchWord, replacementWord, StringComparison.OrdinalIgnoreCase);

        File.WriteAllText(path, text);

        Console.WriteLine("Found and replaced: " + count);
        Console.WriteLine("File: " + path);

        // Task 3
        Console.Write("Enter text file path: ");
        string textPath = Console.ReadLine();

        Console.Write("Enter moderation words file path: ");
        string wordsPath = Console.ReadLine();

        if (!File.Exists(textPath) || !File.Exists(wordsPath))
        {
            Console.WriteLine("File not found!");
            return;
        }

        string text1 = File.ReadAllText(textPath);

        string[] words = File.ReadAllLines(wordsPath);

        int count2 = 0;

        foreach (string word in words)
        {
            string badWord = word.Trim();

            if (badWord.Length == 0)
                continue;

            int position1 = 0;

            while ((position = text.IndexOf(badWord, position,
                StringComparison.OrdinalIgnoreCase)) != -1)
            {
                count++;
                position += badWord.Length;
            }

            text = System.Text.RegularExpressions.Regex.Replace(
                text,
                System.Text.RegularExpressions.Regex.Escape(badWord),
                new string('*', badWord.Length),
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
            );
        }

        File.WriteAllText(textPath, text);
        Console.WriteLine("Words replaced: " + count);
        Console.WriteLine("File updated: " + textPath);

        // Task 4
        Console.Write("Enter file path: ");
        string path2 = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found!");
            return;
        }

        string text2 = File.ReadAllText(path);

        char[] characters = text.ToCharArray();

        Array.Reverse(characters);

        string reversedText = new string(characters);

        string directory = Path.GetDirectoryName(path);
        string name = Path.GetFileNameWithoutExtension(path);
        string extension = Path.GetExtension(path);

        string newPath = Path.Combine(
            directory ?? "",
            name + "_Reversed" + extension
        );

        File.WriteAllText(newPath, reversedText);
        Console.WriteLine("Reversed file: " + newPath);

        // Task 5
        string path3 = "Numbers.txt";

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found!");
            return;
        }

        int positiveCount = 0;
        int negativeCount = 0;
        int twoDigitCount = 0;
        int fiveDigitCount = 0;

        using (StreamReader reader = new StreamReader(path))
        using (StreamWriter positiveFile = new StreamWriter("Positive.txt"))
        using (StreamWriter negativeFile = new StreamWriter("Negative.txt"))
        using (StreamWriter twoDigitFile = new StreamWriter("TwoDigit.txt"))
        using (StreamWriter fiveDigitFile = new StreamWriter("FiveDigit.txt"))
        {
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                int number;

                if (!int.TryParse(line, out number))
                    continue;

                if (number > 0)
                {
                    positiveFile.WriteLine(number);
                    positiveCount++;
                }
                else if (number < 0)
                {
                    negativeFile.WriteLine(number);
                    negativeCount++;
                }

                int digits = Math.Abs((long)number).ToString().Length;

                if (digits == 2)
                {
                    twoDigitFile.WriteLine(number);
                    twoDigitCount++;
                }

                if (digits == 5)
                {
                    fiveDigitFile.WriteLine(number);
                    fiveDigitCount++;
                }
            }
        }
        
        Console.WriteLine("Positive numbers: " + positiveCount);
        Console.WriteLine("Negative numbers: " + negativeCount);
        Console.WriteLine("Two-digit numbers: " + twoDigitCount);
        Console.WriteLine("Five-digit numbers: " + fiveDigitCount);
        Console.WriteLine("------------------------");

        Console.WriteLine("Files created: ");
        Console.WriteLine("Positive.txt");
        Console.WriteLine("Negative.txt");
        Console.WriteLine("TwoDigit.txt");
        Console.WriteLine("FiveDigit.txt");
    }
}