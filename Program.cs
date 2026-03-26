// //TAsk 1
// List<int> numbers = new List<int>{ 5, 2, 9, 1, 7 };
// int max = numbers.Max();
// Console.WriteLine("Max number: " + max);

//Task 2

// List<int> nums = new List<int>{ 5, 2, 9, 1, 7 };
// int min = nums.Min();
// System.Console.WriteLine("Min number: "+min);

//Task 3

// List<int> nums = new List<int>{ 1, 6, 8, 3, 10 };
// int count = 0;
// foreach (var item in nums)
// {
//     if(item > 5) count++;
// }
// System.Console.WriteLine("Count: "+count);

//Task 4

// List<int> nums = new List<int>{ 1, 2, 3, 4};
// nums.Reverse();
// System.Console.Write("Reversed:");
// foreach (var item in nums)
// {
//     Console.Write(item + " ");
// }

//Task 5

// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };

// numbers.RemoveAll(x=>x<3);

// foreach (var item in numbers)
// {
//     System.Console.Write(item + " ");
// }

//TAsk 6
// List<string> words = new List<string>{ "hello", "world" };
// for(int i = 0; i < words.Count; i++)
// {
//     words[i] = words[i].ToUpper();
// }

// foreach (var i in words)
// {
//     System.Console.Write(i + " ");
// }

//Task 7

// List<string> words = new List<string>{ "hi", "programming", "code" };

// Console.WriteLine(longest);

//TAsk 8

// List<string> words = new List<string>{ "apple", "banana", "avocado" };
// int count = 0;

// foreach (var item in words)
// {
//     if(item[0] == 'a')
//     {
//         count++;
//     }
// }
// System.Console.WriteLine(count);

//TAsk 9

// List<string> words = new List<string>{ "zebra", "apple", "cat" };
// words.Sort();

// foreach (var item in words)
// {
//     System.Console.Write(item + " ");
// }

//Task 10
// List<string> words = new List<string>{ "hello", "world" };
// bool exists = words.Contains("hello");
// Console.WriteLine(exists);

//11
// using LS_1;
//  List<Student> students = new List<Student>()
// {
// new Student{ Id = 1, Name = "Furqon", Age = 18 },
// new Student{ Id = 2, Name = "Ardasher", Age = 19 },
// new Student{ Id = 3, Name = "Yahyo", Age = 18 }
// };
// foreach (var student in students)
// {
// Console.WriteLine(student.Name);
// }

//12
// using LS_1;
// List<Student> students = new List<Student>()
// {
// new Student{ Id = 1, Name = "Ardawer", Age = 19 },
// new Student{ Id = 2, Name = "Usmon", Age = 18 },
// new Student{ Id = 3, Name = "Furqon", Age = 18 },
// };
// var result = students.Where(s => s.Age > 18);
// foreach (var student in result)
// {
//     Console.WriteLine(student.Name);
// }

//13
// using LS_1;
// List<Student> students = new List<Student>()
// {
//     new Student{ Id = 1, Name = "Ardawer", Age = 19 },
//     new Student{ Id = 2, Name = "Usmon", Age = 18 },
//     new Student{ Id = 3, Name = "Furqon", Age = 18 },
// };
// Student oldest = students.OrderByDescending(s => s.Age).First();
// Console.WriteLine($" {oldest.Name}, {oldest.Age}");

//14
// using LS_1;
//  List<Student> students = new List<Student>()
// {
//     new Student{ Id = 1, Name = "Ardawer", Age = 19 },
//     new Student{ Id = 2, Name = "Usmon", Age = 18 },
//     new Student{ Id = 3, Name = "Furqon", Age = 18 },
// };
// foreach (var student in students)
// {
//     student.Age += 1;
// }
// foreach (var student in students)
// {
//     Console.WriteLine($"{student.Name}, {student.Age}");
// }

//15
using LS_1;
List<Student> students = new List<Student>()
{
    new Student{ Id = 1, Name = "Ardawer", Age = 19 },
    new Student{ Id = 2, Name = "Usmon", Age = 18 },
    new Student{ Id = 3, Name = "Furqon", Age = 18 },
};
students.RemoveAll(s => s.Age < 16);
foreach (var student in students)
{
    Console.WriteLine($"{student.Name}: {student.Age}");
}


//HOME TASK
//HOME TASK
//HOME TASK
//HOME TASK

//TASK-1
// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// int summa = 0;
// foreach (var item in numbers)
// {
//     summa += item;
// }
// Console.WriteLine("The sum of all the elements in the list is: " +summa);

// TASK-2
// List<string> words = new List<string>{ "hello", "world", "!" };
// string concat = "";
// concat = string.Join(" ", words);
// Console.WriteLine(concat);

// TASK-3
// List<DateTime> dates = new List<DateTime>
// {
// new DateTime(2026, 3,15),
// new DateTime(2026, 3, 17),
// new DateTime(2026, 3, 19)
// };

// dates.Sort();
// Console.WriteLine("The sorted dates are:");
// foreach (DateTime date in dates)
// {
//     Console.WriteLine(date.ToShortDateString());
// }

// TASK-4
// List<double> numbers = new List<double>{ 3.5, 2.7, 6.9, 1.2 };

// double average = numbers.Average();

// Console.WriteLine(average);

// TASK-5
// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// var evenNumbers = numbers.FindAll(s => s % 2 == 0);
// foreach(int number in evenNumbers)
// {
//  Console.WriteLine(number);
// }


// TASK-6
// List<bool> values = new List<bool>{ true, true, true };
// bool allTrue = values.All(f => f == true);
// Console.WriteLine("Are all the values in the list true? " + allTrue);


// TASK-7-8-9
// List<int> nums = [1, 12, 232, 9, 73, 3];

// // nums.Remove(3);

// // nums.RemoveAll(n => n / 10 > 10);

// // nums.RemoveAt(0);

// // foreach (var item in nums)
// // {
// //     Console.Write(item + " ");
// // }
// // System.Console.WriteLine();


// // nums.Add(10);
// // nums.AddRange(0, 10);
// // foreach (var item in nums)
// // {
// //     Console.Write(item + " ");
// // }

// TASK-10

List<int> numbers = [];
Random random = new Random();

for (int i = 0; i < 10; i++)
{
    numbers.Add(random.Next(1, 101));
}

foreach (var item in numbers)
{
    Console.Write(item+" ");
}