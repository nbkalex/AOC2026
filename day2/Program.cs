using System;
using System.Linq;

string input = "oygbvr";

string program = File.ReadAllText("input.txt");
Console.WriteLine(Count(program));

var programCounted = program.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
var count2 = 0;
char current = 'r';
foreach(var color in input.Reverse())
{
  if(!programCounted.ContainsKey(color))
    continue;

  count2 += (programCounted[color]-1) * 6 + GetDistace(current,color);
  current = color;
}

Console.WriteLine(count2);

int GetDistace(char c1, char c2)
{
  int index1 = input.IndexOf(c1);
  int index2 = input.IndexOf(c2);

  if(index2 <= index1)
    index2 += input.Length;

  return index2 - index1;
}

int Count(string program)
{
  int count = 0;
  char current = 'r';
  foreach (var i in program)
  {
    count += GetDistace(current, i);
    current = i;
  }

  return count;
}



