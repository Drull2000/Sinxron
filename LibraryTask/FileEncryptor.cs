using System.Text;

namespace LibraryTask;

public class FileEncryptor
{

    public string Encrypt(string text)
    {
        StringBuilder sb = new StringBuilder();

        foreach (char c in text)
        {
            sb.Append((char)(c + 1));
        }

        return sb.ToString();
    }
}