using System.Text;

Console.InputEncoding = Encoding.Unicode;
Console.OutputEncoding = Encoding.Unicode;

Console.WriteLine("Введіть що треба зашифрувати:");
string input = "";
input = Console.ReadLine();
Console.WriteLine("Введіть ззув шифру:");
int shift = int.Parse(Console.ReadLine());
string result = Caesar(input, shift);
Console.WriteLine(result);

static string Caesar(string text, int shift)
{
    const string uaLower = "абвгґдеєжзиіїйклмнопрстуфхцчшщьюя";
    const string uaUpper = "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";
    int alphabetLength = uaLower.Length;
    StringBuilder result = new StringBuilder();
    foreach (char c in text)
    {
        if (uaLower.Contains(c))
        {
            int index = uaLower.IndexOf(c);
            int newIndex = (index + shift % alphabetLength + alphabetLength) % alphabetLength;
            result.Append(uaLower[newIndex]);
        }
        else if (uaUpper.Contains(c))
        {
            int index = uaUpper.IndexOf(c);
            int newIndex = (index + shift % alphabetLength + alphabetLength) % alphabetLength;
            result.Append(uaUpper[newIndex]);
        }
        else
        {
            result.Append(c);
        }
    }

    return result.ToString();
}