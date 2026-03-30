using System;

namespace ACY.Bogus;

public interface IFaker
{
    string RandomString(int length = 8);
    int RandomNumber(int min = 0, int max = 100);
    bool RandomBool();
    DateTime RandomDate(int daysRange = 30);
}

public class Faker : IFaker
{
    private readonly Random _random = new Random();

    public string RandomString(int length = 8)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var buffer = new char[length];
        for (int i = 0; i < length; i++)
            buffer[i] = chars[_random.Next(chars.Length)];
        return new string(buffer);
    }

    public int RandomNumber(int min = 0, int max = 100)
    {
        return _random.Next(min, max);
    }

    public bool RandomBool()
    {
        return _random.Next(2) == 1;
    }

    public DateTime RandomDate(int daysRange = 30)
    {
        return DateTime.Now.AddDays(_random.Next(-daysRange, daysRange));
    }
}
