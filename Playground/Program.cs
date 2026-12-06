string[] test = ["[9]", "[*9]", "[/2]", "[1->9]", "[oct]", "[bksp]"];

var permutations = test.Select(x => x).GetPermutations(3).ToList();

foreach (var permutation in permutations)
{
    Console.WriteLine(string.Join("", permutation));
}