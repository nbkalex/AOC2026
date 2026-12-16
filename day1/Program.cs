
Console.WriteLine(File.ReadAllLines("input.txt").GroupBy(l => l)
											.Select(g => (g.Key, g.Count()))
											.OrderByDescending(g => g.Item2)
											.Take(3)
											.Aggregate(1l, (s,v) => s* long.Parse(v.Key)));

Console.WriteLine(File.ReadAllLines("input.txt").GroupBy(l => l)
											.Select(g => (g.Key, g.Count()))
											.OrderBy(g => g.Item2)
											.Take(3)
											.Aggregate(1l, (s, v) => s * long.Parse(v.Key)));
