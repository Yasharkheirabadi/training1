using System;
using System.Collections.Generic;

List<int> listNumber = new List<int>();

for (int i = 1; i < 5; i++)
{
    Console.WriteLine($"enter your {i} number: ");
    var num = Convert.ToInt32(Console.ReadLine());
    listNumber.Add(num);

}
    
int minimumNumber = listNumber.Min();
int maximumNumber = listNumber.Max();

Console.WriteLine($"min is {minimumNumber}");
Console.WriteLine($"max is {maximumNumber}");
