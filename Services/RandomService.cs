namespace Exo4.Services;

public class RandomService
{
    public static string RandomString(string chars, int length)
    {
        Random random = new Random();
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    public static string GenerateRandomString(int longueur)
    {
        return RandomString("ABCDEFGHIJKLMNOPQRSTUVWXYZ", longueur);
    }
}