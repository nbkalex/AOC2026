using System.Drawing;

string[] input = File.ReadAllLines("input.txt");

List<Point> points = new List<Point>();

int count = 0;
for (int i = 0; i < input.Length; i++)
  for(int j = 0; j < input[0].Length; j++)
    if(input[i][j] == '#')
    {
      points.Add(new Point(j, i));

      int maxSquare = int.Min(input.Length - 1 - i, input[0].Length - 1 - j);
      for(int k = 1; k <= maxSquare; k++)
        if (input[i][j+k]   == '#' &&
            input[i+k][j]   == '#' &&
            input[i+k][j+k] == '#')
          count++;
    }

int count2 = 0;
for (int i = 0; i < points.Count; i++)
{
  Point p1 = points[i];
  for(int j = i+1; j < points.Count; j++)
  {
    Point p2 = points[j];

    int diffX = p2.X - p1.X;
    int diffY = p2.Y - p1.Y;

    Point l = new Point(p1.X - diffY, p1.Y + diffX );
    Point r = new Point(p2.X - diffY, p2.Y + diffX);

    if(points.Contains(l) && points.Contains(r))
      count2++;
  }
}

Console.WriteLine(count);
Console.WriteLine(count2/2);


