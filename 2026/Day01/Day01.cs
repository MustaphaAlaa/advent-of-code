using System.Runtime.CompilerServices;
using System.Text;

namespace Advent2026;

public class Day01
{
    private async IAsyncEnumerable<int> ReadNumbersAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        var inputPath = Path.Combine("input.txt");
        using var reader = new StreamReader(inputPath, Encoding.UTF8);

        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            int.TryParse(line, out var number);
            yield return number;
        }
    }

    public async Task CountNumberOccurrencesAsync(CancellationToken cancellationToken)
    {
        await foreach (var number in ReadNumbersAsync(cancellationToken))
        {
            if (_numberCounts.ContainsKey(number))
                _numberCounts[number]++;
            else
                _numberCounts.Add(number, 1);
        }
    }

    private readonly Dictionary<int, int> _numberCounts = new();

    public async Task<long> GetProductOfThreeMostFrequentNumbersAsync(
        CancellationToken cancellationToken
    )
    {
        await EnsureNumberCountsLoadedAsync(cancellationToken);

        var mostFrequentNumbers = _numberCounts
            .OrderByDescending(count => count.Value)
            .Take(3)
            .Select(count => count.Key)
            .ToList();

        return mostFrequentNumbers.Aggregate(1L, (product, number) => product * number);
    }

    public async Task<long> GetProductOfThreeLeastFrequentNumbersAsync(
        CancellationToken cancellationToken
    )
    {
        await EnsureNumberCountsLoadedAsync(cancellationToken);

        var leastFrequentNumbers = _numberCounts
            .OrderBy(count => count.Value)
            .Take(3)
            .Select(count => count.Key)
            .ToList();

        return leastFrequentNumbers.Aggregate(1L, (product, number) => product * number);
    }

    private async Task EnsureNumberCountsLoadedAsync(CancellationToken cancellationToken)
    {
        if (_numberCounts.Count < 1)
            await CountNumberOccurrencesAsync(cancellationToken);
    }
}
