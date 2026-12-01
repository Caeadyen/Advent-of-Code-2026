class Day1
{
    static void Main()
    {
        int number;
        var dict = new Dictionary<int, int>();
        String[] lines = ReadInput();

        foreach (var line in lines)
        {
            number = int.Parse(line);
            if (!dict.ContainsKey(number))
        { dict.Add(number, 1); }
        else
            dict[number]++;
        }
        var topKeys = dict
            .OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .ToList();
        int result_1 = 1;
        foreach(var i in topKeys)
        {
            result_1 *= i;
        }
        Console.WriteLine("result top keys: " + result_1);

        var BottomKeys = dict
            .OrderBy(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .ToList();
        int result_2 = 1;
        foreach(var i in BottomKeys)
        {
            result_2 *= i;
        }
        Console.WriteLine("result top keys: " + result_2);
    }


    static String[] ReadInput(){
        string file = "input.txt";
        string[] lines = File.ReadAllLines(file);
        return lines;
    }
}