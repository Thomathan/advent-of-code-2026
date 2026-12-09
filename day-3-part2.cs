var lines = new List<string>();
string? input;

Console.Write("Enter square: ");
while ((input = Console.ReadLine()) != "d")
{
    if (!string.IsNullOrEmpty(input))
    {
        lines.Add(input);
    }
}

var map = new int[lines.Count][];
int bound = lines.Count;

for(int i = 0; i < lines.Count; i++)
{   
    var line = lines[i];
    if  (bound != line.Length)
    {
       Console.WriteLine("Height and width do not match");
       Environment.Exit(1);
    }

    map[i] = new int[line.Length];

    for(var j = 0; j < line.Length; j++)
    {
        var point = line[j] == '#' ? 1 : 0;
        map[i][j] = point;
    }
}

var totalSquares = 0;

for(int i = 0; i < map.Length-1; i++)
{   
    var row = map[i];

    for(var j = 0; j < row.Length-1; j++)
    {
        var value = row[j];
        
        if (value == 0)
        {
            continue;
        }

        var squares = CountSquares(i, j);
        totalSquares += squares;
    }
}

Console.WriteLine($"Total squares: {totalSquares}");

int CountSquares(int rowIn, int colIn)
{
    var squares = 0;

    for(int row = rowIn; row < bound; row++)
    {
        for(int col = colIn+1; col < bound; col++)
        {
            var value = map[row][col];
            if(value == 0)
            {
                continue;
            }

            var heightDiff = row - rowIn;     
            var widthDiff = col - colIn;    

            var cRow = rowIn + widthDiff;           
            var cCol = colIn - heightDiff; 

            var dRow = row + widthDiff;                
            var dCol = col - heightDiff; 

            if (cRow >= bound || cCol >= bound || dRow >= bound || dCol >= bound
                || cRow < 0 || cCol < 0 || dRow < 0 || dCol < 0)
            {
                continue;
            }

            var hasCValue = map[cRow][cCol] == 1;
            var hasDValue = map[dRow][dCol] == 1;

            if (hasCValue && hasDValue)
            {
                squares++;
            }
        }
    }

    return squares;
}