using System.Security.Cryptography;
using Elyndor.Application;

namespace Elyndor.Infrastructure;

public sealed class RandomSource : IRandomSource
{
    public int Next(int minInclusive, int maxExclusive) => RandomNumberGenerator.GetInt32(minInclusive, maxExclusive);
}
