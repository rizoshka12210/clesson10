// System.Console.WriteLine("1 level");
// var numbs = new List<string>();
// System.Console.WriteLine("2 level");
// numbs.Add("apple");
// numbs.Add("banana");
// numbs.Add("orange");
// System.Console.WriteLine("3 level");
// System.Console.WriteLine(numbs.Count);
// System.Console.WriteLine("4 level");
// foreach (var item in numbs)
// {
//     System.Console.WriteLine(item);
// }
// System.Console.WriteLine("5 level");
// numbs.Remove("banana");
// foreach (var item in numbs)
// {
//     System.Console.WriteLine(item);
// }
// System.Console.WriteLine("6 level");
// System.Console.WriteLine(numbs.Contains("apple"));
// System.Console.WriteLine("7 level");
// var nums = new List<string>(){"apple","orange"};
// System.Console.WriteLine("8 level");
// nums.Clear();
// foreach (var item in nums)
// {
//     System.Console.WriteLine(item);
// }
// System.Console.WriteLine("9 level");
// numbs.Insert(0,"grape");
// foreach (var item in numbs)
// {
//     System.Console.WriteLine(item);
// }
// System.Console.WriteLine("10 level");
// System.Console.WriteLine(numbs[2]);
// numbs.RemoveAt(2);
// foreach (var item in numbs)
// {
//     System.Console.WriteLine(item);
// }
// System.Console.WriteLine("11 level");
// System.Console.WriteLine(nums.Count);
// System.Console.WriteLine("12 level");
// numbs.Sort();
// foreach (var item in numbs)
// {
//     System.Console.WriteLine(item);
// }
// System.Console.WriteLine("13 level");
// numbs.Reverse();
// foreach (var item in numbs)
// {
//     System.Console.WriteLine(item);
// }
// System.Console.WriteLine("14 level");
// var ns = new List<string>();
// ns.AddRange(numbs);
// foreach (var item in numbs)
// {
//     System.Console.WriteLine(item);
// }
// System.Console.WriteLine("15 level");
// System.Console.WriteLine(ns.IndexOf("apple"));
// System.Console.WriteLine("16 level");
// ns.RemoveAll(x=>x.Length==5);
// foreach (var item in ns)
// {
//     System.Console.WriteLine(item);
// }
// System.Console.WriteLine("17 level");
// numbs.Find(x=>x=="a");
// foreach (var item in numbs)
// {
//     System.Console.WriteLine(item);
// }
// System.Console.WriteLine("18 level");
// numbs.Sort();
// numbs.Reverse();
// foreach (var item in numbs)
// {
//     System.Console.WriteLine(item);
// }
// System.Console.WriteLine("19 level");
// System.Console.WriteLine(string.Join(", ", numbs));

//homework
//1
// var list = new List<int>(){1,2,3,4,5,6};
// System.Console.WriteLine(list.Sum());

//2
// var list = new List<string>(){"Salom", "okay", "world"};
// string con = string.Join(" ", list);
// System.Console.WriteLine(con);

//3
// List<DateTime> dates = new List<DateTime>
// {
//     new DateTime(2020, 10, 1),
//     new DateTime(2022, 8, 15),
//     new DateTime(2021, 4, 28)
// };
// dates.Sort();

// Console.WriteLine("The sorted dates are:");

// foreach (DateTime date in dates)
// {
//     Console.WriteLine(date.ToShortDateString());
// }

//4
// var num = new List<double>()
// {
//     3.5, 2.5, 4.6, 2.1
// };
// double average = num.Average();
// Console.WriteLine("The average value of all the elements in the list is: " + average);

//5
// List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
// List<int> evenNumbers = numbers.FindAll(n => n % 2 == 0);
// Console.WriteLine("The filtered numbers are:");
// foreach (int number in evenNumbers)
// {
//     Console.WriteLine(number);
// }


//6
// List<bool> values = new List<bool> { true, true, true };
// bool allTrue = values.All(v => v == true);
// Console.WriteLine("Are all the values in the list true? " + allTrue);


//7
// List<string> items = new List<string> { "apple", "banana", "cherry" };
// items.Remove("banana");
// Console.WriteLine("List after removal:");
// foreach (var item in items)
// {
//     Console.WriteLine(item);
// }


//8
// List<string> items = new List<string> { "apple", "banana", "cherry" };
// bool found = items.Contains("banana");
// Console.WriteLine("Is the element found? " + found);


//9
// List<int> numbers = new List<int>();
// numbers.Add(10);
// numbers.Add(20);
// numbers.Add(30);
// Console.WriteLine("All numbers in the list:");
// foreach (var number in numbers)
// {
//     Console.WriteLine(number);
// }


//10
// List<int> numbers = new List<int>();
// Random rnd = new Random();
// for (int i = 0; i < 5; i++)
// {
//     numbers.Add(rnd.Next(1, 100));
// }
// Console.WriteLine("Random numbers in the list:");
// foreach (var number in numbers)
// {
//     Console.WriteLine(number);
// }
