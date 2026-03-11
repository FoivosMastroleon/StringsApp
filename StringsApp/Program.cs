namespace StringsApp
{

    /// <summary>
    /// 
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            string? str1 = "hello";
            string? str2 = "hello";
            string? str3 = new string("hello");

            Console.WriteLine(str1[0]); //h - indexer to access character at index 0

            //String equality
            Console.WriteLine(str1 == str2); //true - compares values
            Console.WriteLine(str1.Equals(str2)); //true - compares values

            //Reference equality
            Console.WriteLine(object.ReferenceEquals(str1, str2)); //true - string literals are interned
            Console.WriteLine(object.ReferenceEquals(str1, str3)); //false - str3 is a new object

            //Compare strings
            Console.WriteLine(string.Compare(str1, str3));  //0 - values are equal
            Console.WriteLine(str1.CompareTo(str2)); //0 - values are equal
            int resultEqualsIgnoreCase = string.Compare(str1, str3, StringComparison.OrdinalIgnoreCase); //0 - values are equal ignoring case

            //concatenation
            string? result = str1 + " " + str2; //concatenation using + operator
            string? result2 = string.Concat(str1, " ", str2); //concatenation using string.Concat

            //toUpper, toLower
            string? upper = str1.ToUpper(); //HELLO
            string? lower = str1.ToLower(); //hello

            Console.WriteLine(str1.ToUpper() == str2.ToUpper());

            //substring
            string? sub = str1.Substring(0, 2); //he - substring from index 0 with length 2
            string part = str1.Substring(2); //llo - substring from index 2 to the end

            //indexOf, lastIndexOf
            int index = str1.IndexOf('l'); //2 - index of first occurrence of 'l'
            int lastIndex = str1.LastIndexOf("he"); //0 - index of last occurrence of "he"

            //Trim
            string? padded = "   hello  ";
            string? trimmed = padded.Trim(); //hello - removes leading and trailing whitespace

        }
    }
}
