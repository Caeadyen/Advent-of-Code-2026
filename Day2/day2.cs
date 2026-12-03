using System.IO.Pipelines;

class Day2
{
    static void Main()
    {

        String program = ReadInput();
        int position = 0;
        int result = 0;
        int steps;
        var dict = new Dictionary<char, int>()
        {
            {'r',0},
            {'o',0},
            {'y',0},
            {'g',0},
            {'b',0},
            {'v',0},
        };
        foreach(char c in program)
        {
            steps = findMoves(c,position);
            result += steps;
            position = (position + steps) % 6;
            dict[c]++;
            
        }
        Console.WriteLine("Part 1: " + result);
        result = 0;
        if(dict['r'] != 0)
        {
        result += 6 * dict['r'];
            
        }
        if(dict['v'] != 0)
        {
        result += 5 + 6 * (dict['v'] - 1);
            
        }
        if(dict['b'] != 0)
        {
        result += 5 + 6 * (dict['b'] - 1);
            
        }
        if(dict['g'] != 0)
        {
        result += 5 + 6 * (dict['g'] - 1);
            
        }
        if(dict['y'] != 0)
        {
        result += 4 + 6 * (dict['y'] - 1); //one less, as no g in the riddel
            
        }
        if(dict['o'] != 0)
        {
        result += 5 + 6 * (dict['o'] - 1);
            
        }
Console.WriteLine("Part 2: " + result);
    }

    static int findMoves(char c, int p)
    {
        switch (c)
        {
            case 'r':
                return 6 - p;
            case 'o':
                if(p < 1)
                {
                    return 1;
                }
                else
                {
                return 6 - (p-1);
                }
            case 'y':
                if(p < 2)
                {
                    return 2 - p;
                }
                else
                {
                return 6 - (p-2);
                }
            case 'g':
                if(p < 3)
                {
                    return 3 - p;
                }
                else
                {
                return 6 - (p-3);
                }
            case 'b':
                if(p < 4)
                {
                    return 4 - p;
                }
                else
                {
                return 6 - (p-4);
                }
            case 'v':
                if(p < 5)
                {
                    return 5 - p;
                }
                else
                {
                return 6 - (p-5);
                }
        }
        Console.WriteLine("bad");
        return 0;
    }

    static String ReadInput(){
        string file = "input.txt";
        string[] program = File.ReadAllLines(file);
        return string.Join("", program);
    }
}