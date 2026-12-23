// Шаг 1
// int lessonNumber = 5;
// while (lessonNumber >= 1)
// {
//     Console.WriteLine($"Пара {lessonNumber}");
//     lessonNumber--;
// }
// Console.WriteLine("Пары закончились");

// Шаг 2
// Console.WriteLine("Введите оценки (-1 — завершить):");
// int grade = int.Parse(Console.ReadLine()!);
// int gradeCount = 0;
// while (grade != -1)
// {
//     Console.WriteLine($"Оценка принята: {grade}");
//     gradeCount++;
//     grade = int.Parse(Console.ReadLine()!);
// }
// Console.WriteLine($"Количество оценок: {gradeCount}");

 // Шаг 3
// int sum = 0;
// int count = 0;
// int max = int.MinValue;
// Console.WriteLine("Введите оценки для среднего балла (-1 — завершить):");
// int mark = int.Parse(Console.ReadLine()!);
// while (mark != -1)
// {
//     sum += mark;
//     count++;
//     if (mark > max)
//     {
//         max = mark;
//     }
//     mark = int.Parse(Console.ReadLine()!);
// }
// if (count > 0)
// {
//     Console.WriteLine($"Средний балл: {(double)sum / count}");
//     Console.WriteLine($"Наибольшая оценка: {max}");
// }
// else
// {
//     Console.WriteLine("Оценок не было введено");
// }

 // Шаг 4
// string correctPassword = "qwerty123";
// int attempts = 0;
// while (true)
// {
//     Console.Write("Введите пароль: ");
//     string password = Console.ReadLine()!;
//     if (password == correctPassword)
//     {
//         Console.WriteLine("Доступ разрешён");
//         break;
//     }
//     Console.WriteLine("Неверный пароль");
//     attempts++;
// }
// Console.WriteLine($"Количество неудачных попыток: {attempts}");

// // Шаг 5
// string answer;
// do
// {
//     Console.Write("Введите дату посещения: ");
//     string date = Console.ReadLine()!;
//     Console.WriteLine($"Запись добавлена: {date}");
//     Console.Write("Добавить ещё запись? (да/нет): ");
//     answer = Console.ReadLine()!;
// }
// while (answer == "да");
// Console.WriteLine("Дневник сохранён");

// Самостоятельная задача А
// int n = 5;
// int multiplier = 1;
// while (multiplier <= 10)
// {
//     Console.WriteLine($"{n} * {multiplier} = {n * multiplier}");
//     multiplier++;
// }

 // Самостоятельная задача Б
// Console.WriteLine("Введите имена учеников (конец — завершить):");
// string student = Console.ReadLine()!;
// int studentCount = 0;
// while (student != "конец")
// {
//     studentCount++;
//     student = Console.ReadLine()!;
// }
// Console.WriteLine($"Количество имён: {studentCount}");

// Индивидуальные варианты
// Console.Write("Введите свою фамилию: ");
// string surname = Console.ReadLine()!.Trim();
// if (string.IsNullOrEmpty(surname))
// {
//     Console.WriteLine("Фамилия не введена. Завершение работы.");
//     return;
// }
// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
// var assigned = Enumerable.Range(1, 10)
//     .OrderBy(_ => rnd.Next())
//     .Take(2)
//     .OrderBy(x => x)
//     .ToList();
// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");

// Вариант 2
// int positiveSum = 0;
// Console.WriteLine("Введите числа (0 — завершить):");
// int number = int.Parse(Console.ReadLine()!);
// while (number != 0)
// {
//     if (number > 0)
//     {
//         positiveSum += number;
//     }
//     number = int.Parse(Console.ReadLine()!);
// }
// Console.WriteLine($"Сумма положительных чисел: {positiveSum}");

// Вариант 4
// int symbolCount = 0;
// Console.WriteLine("Введите символы (q — завершить):");
// char symbol = char.Parse(Console.ReadLine()!);
// while (symbol != 'q')
// {
//     symbolCount++;
//     symbol = char.Parse(Console.ReadLine()!);
// }
// Console.WriteLine($"Количество символов: {symbolCount}");