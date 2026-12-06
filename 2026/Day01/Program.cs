using Advent2026;

var day01 = new Day01();
using var cancellation = new CancellationTokenSource();

var leastFrequentProduct = await day01.GetProductOfThreeLeastFrequentNumbersAsync(
    cancellation.Token
);
var mostFrequentProduct = await day01.GetProductOfThreeMostFrequentNumbersAsync(cancellation.Token);

Console.WriteLine($"Least frequent result: {leastFrequentProduct}");
Console.WriteLine($"Most frequent result: {mostFrequentProduct}");
