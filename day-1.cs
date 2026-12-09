using System.Data.Common;

var lines = new List<string>();

var counts = new Dictionary<int, int>();
string? line;

Console.Write("Enter IDs: ");
while ((line = Console.ReadLine()) != "done")
{
    if (int.TryParse(line, out var id))
    {
        if (!counts.ContainsKey(id))
        {
            counts.Add(id, 0);
        }

        counts[id]++;
    }
}

var orders = counts.OrderBy(x => x.Value).Select(x => x.Key);
var answer = 1;

for (int i = 0; i < 3; i++)
{
    var id = orders.ElementAt(i);
    answer *= id;
}

Console.WriteLine($"Answer: {answer}");