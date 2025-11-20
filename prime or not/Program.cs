bool isprime(int number)
{   
    if (number < 1) return false;

    for (int i = 2; i * i <= number; i++)
    {
        if (number % i == 0)
        {
            return false;
        }
    }
    return true;
}



Console.WriteLine(isprime(7));
