using BookTracker.Exceptions;
using System.Text.RegularExpressions;

namespace BookTracker.Services.Internal
{
    public static class IsbnHelper
    {
        public static string NormalizeIsbn(string isbn)
        {
            var normal = Regex.Replace(isbn, @"[^0-9Xx]", "");
            normal = normal.ToUpperInvariant();
            return normal;
        }

        public static string ToIsbn13(string isbn)
        {
            if (isbn == null) throw new IsbnInvalidException();

            if (isbn.Length == 13)
            {
                if (!Regex.IsMatch(isbn, @"^\d{13}$")) throw new IsbnInvalidException();
                var checkDigit = Isbn13CheckDigit(isbn.Substring(0, 12));
                if (checkDigit != ((int)char.GetNumericValue(isbn[12]))) throw new IsbnInvalidException();

                return isbn;
            }
            if (isbn.Length == 10)
            {
                if (!Regex.IsMatch(isbn, @"^\d{9}[\dX]$")) throw new IsbnInvalidException();
                var nineSub = isbn.Substring(0, 9);
                var checkDigit = Isbn10CheckDigit(nineSub);
                var last = isbn.Substring(9, 1);

                if (checkDigit == 10 && !last.Equals("X"))
                {
                    throw new IsbnInvalidException();
                }
                if(checkDigit != 10 && checkDigit != ((int)char.GetNumericValue((last[0])))) throw new IsbnInvalidException();

                var isbn12 = "978" + nineSub;
                var isbn13 = isbn12 + Isbn13CheckDigit(isbn12).ToString();
                return isbn13;
            }

            throw new IsbnInvalidException();
        }

        private static int Isbn13CheckDigit(string first12)
        {
            var total = 0;
            for (var i = 0; i < first12.Length; i++)
            {
                var digit = (int)char.GetNumericValue(first12[i]);
                if (i % 2 == 0)
                {
                    total += digit;
                }
                else
                {
                    total += digit * 3;
                }
            }
            var checkDigit = (10 - total % 10) % 10;
            return checkDigit;
        }

        private static int Isbn10CheckDigit(string first9)
        {
            var total = 0;
            for (var i = 0; i < first9.Length; i++)
            {
                var digit = (int)char.GetNumericValue(first9[i]);
                total += (digit * (10-i));
            }
            var checkDigit = (11 - total % 11) % 11;
            return checkDigit;
        }
    }


}
