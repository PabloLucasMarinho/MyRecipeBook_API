using Sqids;

namespace CommonTestUtilities.IdEncription
{
    public class IdEncripterBuilder
    {
        public static SqidsEncoder<long> Build()
        {
            return new SqidsEncoder<long>(new()
            {
                MinLength = 3,
                Alphabet = "he9K8fBMZY5DXUgcW2kdoECrJI4TbSxGla0wQ3NnqOLsFAPjyHptvVu7Rzi1m6"
            });
        }
    }
}
