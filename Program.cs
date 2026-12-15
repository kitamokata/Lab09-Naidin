// for (int number = 8; number >= 1; number--)
// {
//     Console.WriteLine($"Упражнение {number}");
// }

// Console.WriteLine("Домашнее задание готово");


// for(int room = 5; room <= 50; room += 5)
// {
//     Console.WriteLine($"Кабинет {room}");
// }


// int totalWeeks = 3;

// for (int week = 1; week <= totalWeeks; week++)
// {
//     Console.WriteLine("----------------");
//     for(int day = 1; day <= 5; day++)
//     {
//         Console.WriteLine($"Неделя {week}, день {day}");
//     }
// }

// int count = 0;

// for (int ticket = 1; ticket <= 30; ticket++)
// {
//     if (ticket == 4 || ticket == 12 || ticket == 19)
//     {
//         count++;
//         continue;
//     }

//     Console.WriteLine($"Первый доступный билет: {ticket},  пропущено билетов до него: {count}");
//     break;
// }


// for (; ; )
// {
//     Console.WriteLine("Введите код группы (для выхода - <выход>):");
//     string groupCode = Console.ReadLine();
//     if (groupCode == "выход")
//     {
//         break;
//     }
//     Console.WriteLine($"Записан код группы: {groupCode}");
// }

// Console.WriteLine("Работа с журналом завершена");


//Самостоятельная работа
//Задание А
// Console.Write("Введите число: ");
// int N = int.Parse(Console.ReadLine());
// for (int num = 1; num <= N; num += 2)
// {
//     Console.WriteLine($"Число {num}");
// }

// Задача Б

// for (int number1 = 100; number1 >= 0; number1 -= 10)
// {
//     Console.WriteLine(number1);
// }

// Вариант 7

// for (int a = 1; a <= 5; a++)
// {
//     for (int b = 1; b <= 5; b++)
//     {
//         Console.WriteLine($"{a} + {b} = {a + b}");
//     }
// }
// Console.WriteLine();

// Вариант 10

// for (int i = 1; i <= 5; i++)
// {
//     for (int j = 1; j <= 5; j++)
//     {
//         if (i + j == 6)
//         {
//             Console.WriteLine($"{i}, {j}");
//             break;
//         }
//     }
// }