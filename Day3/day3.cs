using System.ComponentModel;
using System.IO.Pipelines;

class Day3
{
    static void Main()
    {

        String[] matrix = ReadInput();
        List<List<(int,int)>> trees = new List<List<(int,int)>>();
        var rows = new List<(int,int)>{};
        int i = 0;
        int j = 0;
        foreach(String row in matrix)
        {
            foreach(char c in row)
            {
                if (c == '#')
                {
                    rows.Add((i,j));

                }
                ++j;
            }
            trees.Add(new List<(int,int)>(rows));
            rows.Clear();
            j = 0;
            ++i;
        }
        int result = FindGridAlignedSquare(trees);
        result += FindRotatedSquare(trees);
        Console.WriteLine("Result: " + result);
    }


    static String[] ReadInput(){
        string file = "input.txt";
        string[] matrix = File.ReadAllLines(file);
        return matrix;
    }

    static int FindRotatedSquare(List<List<(int,int)>> trees)
    {
        int result = 0;
        for (int i = 0; i < trees.Count - 1; ++i) //row we start
        {
            for (int j = 0; j < trees[i].Count; ++j) // column we start
            {
                for (int k = i + 1; k < trees.Count; ++k) // row we check
                {
                    for (int l = 0; l < trees[k].Count; ++l) // column we check
                    {
                        int dy = trees[k][l].Item2 - trees[i][j].Item2;
                        if (dy > 0)
                        {
                            int dx = k - i;
                            if (i + dx + dy < trees.Count && trees[k][l].Item2 - dx >= 0)
                            {

                                if (trees[i+dy].Contains((i+dy,trees[i][j].Item2 - dx)) && trees[k+dy].Contains((k+dy, trees[k][l].Item2 - dx)))
                        {
                            ++result;
                        }
                            }
                        }
                        
                    }
                }
            }
        }

        return result;
    }
    static int FindGridAlignedSquare(List<List<(int,int)>> trees)
    {
        int result = 0;

        for (int i  = 0; i < trees.Count - 1; ++i) //rows we start
        {
            for (int j = 0; j < trees[i].Count - 1; ++j) // columns we start
            {
                for(int k = j + 1; k < trees[i].Count; ++k) //second value in row
                {
                    var dist = trees[i][k].Item2 - trees[i][j].Item2;
                    if (i + dist < trees.Count)
                    {
                    
                        if (trees[i + dist].Contains((i + dist, trees[i][j].Item2)) && trees[i + dist].Contains((i + dist, trees[i][k].Item2)))
                        {
                            ++result;
                        }
                    }
                   
                    
                }
            }
            
        }
        return result;
    }
}
