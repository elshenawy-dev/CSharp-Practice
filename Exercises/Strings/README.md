# Strings & Text Processing

Completed C# fundamentals topic covering string handling, formatting, searching, and efficient text construction.

> This folder is a learning reference. It records the concepts covered and representative examples; it does not claim that every API has a separate completed exercise file.

## Topics completed

### 1. String fundamentals
- Strings are immutable: operations that appear to modify a string produce a new string value.
- Indexing is zero-based.
- Length returns the number of characters.
- ToCharArray() converts a string to a character array.
- new string(charArray) creates a string from a character array.

### 2. Searching and checking text
- Contains() checks whether a string contains another string and returns bool.
- IndexOf() returns the zero-based index of the first match, or -1 when no match exists.
- LastIndexOf() returns the zero-based index of the last match, or -1 when no match exists.
- StringComparison.OrdinalIgnoreCase supports case-insensitive ordinal comparisons.

Example:
~~~csharp
string input = "Panadol Extra";
string searched = "PANADOL";

bool isFound = input.Contains(
    searched,
    StringComparison.OrdinalIgnoreCase
);

Console.WriteLine(isFound); // True
~~~

### 3. Character-by-character processing
Example: replace spaces with hyphens by converting the string to a character array, editing the array, then creating a new string.

~~~csharp
string word = "a developer can work";

char[] characters = word.ToCharArray();

for (int i = 0; i < characters.Length; i++)
{
    if (characters[i] == ' ')
        characters[i] = '-';
}

word = new string(characters);
Console.WriteLine(word);
~~~

### 4. String casing
- ToUpper()
- ToLower()
- Prefer comparison options such as StringComparison.OrdinalIgnoreCase for case-insensitive searching when appropriate, rather than changing both strings just to compare them.

### 5. String formatting
- String interpolation: $"...{value}..."
- Standard numeric format strings: F2, N2, C2, P2.
- Custom numeric format strings: 0, #, comma, and percent.
- Date and time formatting with standard and custom format specifiers.
- Alignment and padding: interpolation alignment, PadLeft(), and PadRight().
- Composite formatting with string.Format().

### 6. Culture and globalization
- CultureInfo.
- CurrentCulture, InvariantCulture, and CurrentUICulture.
- Culture-aware numeric and date formatting.
- Parsing with culture-aware TryParse, NumberStyles, and TryParseExact.
- Practiced with en-US, de-DE, and ar-EG.

Example:
~~~csharp
using System.Globalization;

decimal price = 1250.5m;

Console.WriteLine(price.ToString("N2", new CultureInfo("en-US")));
Console.WriteLine(price.ToString("N2", new CultureInfo("de-DE")));
~~~

### 7. StringBuilder
- StringBuilder is mutable, unlike string.
- Add using System.Text; to use it.
- Append() adds text without automatically adding a new line.
- AppendLine() adds text followed by a new line.
- Useful when building text through many repeated modifications, such as a report.

Example:
~~~csharp
using System.Text;

StringBuilder report = new StringBuilder();

report.AppendLine("Pharmacy Inventory Report");
report.Append("Product: ");
report.AppendLine("Panadol");

Console.WriteLine(report);
~~~

## Key takeaways
- string is immutable; StringBuilder is mutable.
- String indexes are zero-based.
- IndexOf() and LastIndexOf() return -1 when the searched value is not found.
- Use StringComparison.OrdinalIgnoreCase for case-insensitive ordinal text checks.
- Choose formatting and parsing cultures deliberately, especially for numbers and dates.

## Next step
Continue with the next C# topic after Strings, while keeping this folder as a quick revision reference.