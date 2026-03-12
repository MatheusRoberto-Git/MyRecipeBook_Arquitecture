using Sqids;

namespace CommonTestUtilities.IdEncryption
{
    public class IdEncripterBuilder
    {
        public static SqidsEncoder<long> Build()
        {
            return new SqidsEncoder<long>(new SqidsOptions()
            {
                MinLength = 3,
                Alphabet = "peKcMZ1lrFsDOdA2Rxj9H85Bohw6aGJNvITgQf403ntSqkXmUVWyiCLu7PzYEb"
            });
        }
    }
}
