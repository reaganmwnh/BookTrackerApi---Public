using BookTracker.Exceptions;
using BookTracker.Services.Internal;

namespace BookTracker.Tests.Unit
{
    public class IsbnHelperTest
    {
        [Theory, MemberData(nameof(Isbns))]
        public void ToIsbn13_ValidInputs_ReturnsIsbn13(string input, string expected)
        {
            Assert.Equal(expected, IsbnHelper.ToIsbn13(IsbnHelper.NormalizeIsbn(input)));
        }

        public static TheoryData<string, string> Isbns => new()
        {
            {"0306406152", "9780306406157" },
            {"0140449132", "9780140449136" },
            {"080442957X", "9780804429573" },
            {"9780306406157", "9780306406157" },
            {"140449104X", "9781404491045" },
            {"3064061593", "9783064061590" },
            {"3064061623", "9783064061620" },
            {"0012345679", "9780012345672" },
            {"9791000000008", "9791000000008" },
            {"978-0-306-40615-7", "9780306406157" },
            {"0-306-40615-2", "9780306406157" },
            {"0 306 40615 2", "9780306406157" },
            {" 0306406152 ", "9780306406157" },
            {" 080442957x ", "9780804429573" },
            {"978–0–306–40615–7", "9780306406157" },
            {"ISBN 0306406152", "9780306406157" }

        };

        [Theory]
        [InlineData("03064O6152")]
        [InlineData("03064X6152")]
        [InlineData("978030640615X")]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("123")]
        [InlineData("03064061521")]
        [InlineData("978030640615")]
        [InlineData("97803064061570")]
        [InlineData("0306406153")]
        public void ToIsbn13_InvalidInputs_ThrowsInvalidIsbnException(string input)
        {
            Assert.Throws<IsbnInvalidException>(() => IsbnHelper.ToIsbn13(IsbnHelper.NormalizeIsbn(input)));
        }
    }
}
