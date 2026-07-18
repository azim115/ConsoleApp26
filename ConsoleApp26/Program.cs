using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ConsoleApp26
{
    class Worker
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? Username { get; set; }
        public string? Password { get; set; }

        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? Sheher { get; set; }
        public string? Phone { get; set; }
        public int Age { get; set; }

        public List<CV> CVler { get; set; } = new List<CV>();
    }

    class CV
    {
        public string? Ixtisas { get; set; }
        public string? School { get; set; }
        public int UniScore { get; set; }

        public List<string> Skills { get; set; } = new List<string>();
        public List<string> Companies { get; set; } = new List<string>();

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public List<Language> Languages { get; set; } = new List<Language>();

        public bool HasDiploma { get; set; }

        public string? GitLink { get; set; }
        public string? LinkedIn { get; set; }
    }

    class Language
    {
        public string? Name { get; set; }
        public string? Level { get; set; }
    }

    class Employer
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? Username { get; set; }
        public string? Password { get; set; }

        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? Sheher { get; set; }
        public string? Phone { get; set; }
        public int Age { get; set; }

        public List<Vacancy> Vacancies { get; set; } = new List<Vacancy>();
    }

    class Vacancy
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int? Salary { get; set; }
        public string? Sheher { get; set; }
    }

    class FileService
    {
        public static void Write<T>(string path, T data)
        {
            try
            {
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                LogService.Log("File write error: " + ex.Message);
            }
        }

        public static T Read<T>(string path)
        {
            try
            {
                if (!File.Exists(path))
                    return Activator.CreateInstance<T>();

                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<T>(json) ?? Activator.CreateInstance<T>();
            }
            catch (Exception ex)
            {
                LogService.Log("File read error: " + ex.Message);
                return Activator.CreateInstance<T>();
            }
        }
    }

    class LogItem
    {
        public DateTime Time { get; set; }
        public string? Message { get; set; }
    }

    class LogService
    {
        static string path = "log.json";

        public static void Log(string message)
        {
            try
            {
                List<LogItem> logs;

                if (File.Exists(path))
                {
                    var json = File.ReadAllText(path);
                    logs = JsonSerializer.Deserialize<List<LogItem>>(json) ?? new List<LogItem>();
                }
                else logs = new List<LogItem>();

                logs.Add(new LogItem { Time = DateTime.Now, Message = message });

                File.WriteAllText(path, JsonSerializer.Serialize(logs, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch { }
        }
    }

    class NotificationService
    {
        public static void Send(string message)
        {
            Console.Beep();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Notification: " + message);
            Console.ResetColor();

            LogService.Log("Notification: " + message);
        }
    }

    class Program
    {
        static List<Worker> workers;
        static List<Employer> employers;

        static void Main(string[] args)
        {
            workers = FileService.Read<List<Worker>>("workers.json") ?? new(); //?? -=- Null-Coalescing Operator deyilir -=- sol terefdeki deyer null olarsa sag terefdeki deyer qaytarilir
            employers = FileService.Read<List<Employer>>("employers.json") ?? new();

            while (true)
            {
                Console.WriteLine("" +
                    "1.Login  " +
                    "\n2.Register " +
                    "\n0.Exit");

                if (!int.TryParse(Console.ReadLine(), out int choice))

                    continue;

                try
                {
                    if (choice == 1) Login();
                    else if (choice == 2) Register();
                    else if (choice == 0) break;
                }
                catch (Exception ex)
                {
                    LogService.Log("Main error: " + ex.Message);
                }
            }
        }

        static void Register()
        {
            Console.WriteLine("" +
                "1.Worker " +
                "\n2.Employer");
            if (!int.TryParse(Console.ReadLine(), out int choice)) return;

            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            if (choice == 1)
            {
                Worker worker = new Worker { Username = username, Password = password };

                Console.Write("Name: "); worker.Name = Console.ReadLine();
                Console.Write("Surname: "); worker.Surname = Console.ReadLine();
                Console.Write("Seher: "); worker.Sheher = Console.ReadLine();
                Console.Write("Phone: "); worker.Phone = Console.ReadLine();
                int.TryParse(Console.ReadLine(), out int age);
                worker.Age = age;

                workers.Add(worker);
                FileService.Write("workers.json", workers);

                NotificationService.Send("Worker qeydiyyat olundu");
                LogService.Log("Worker registered");
            }
            else
            {
                Employer employer = new Employer { Username = username, Password = password };

                Console.Write("Name: "); employer.Name = Console.ReadLine();
                Console.Write("Surname: "); employer.Surname = Console.ReadLine();
                Console.Write("Seher: "); employer.Sheher = Console.ReadLine();
                Console.Write("Phone: "); employer.Phone = Console.ReadLine();
                int.TryParse(Console.ReadLine(), out int age);
                employer.Age = age;

                employers.Add(employer);
                FileService.Write("employers.json", employers);

                NotificationService.Send("Employer qeydiyyat oldu");
                LogService.Log("Employer registered");
            }
        }

        static void Login()
        {
            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            var worker = workers.FirstOrDefault(x => x.Username == username && x.Password == password);

            if (worker != null)
            {
                Console.WriteLine("" +
                    "1.CV elave et " +
                    "\n2.Vakansiya axtar");

                if (!int.TryParse(Console.ReadLine(), out int choice)) return;

                if (choice == 1)
                {
                    CV cv = new CV();

                    Console.Write("ixtisas: ");
                    cv.Ixtisas = Console.ReadLine();

                    Console.Write("Skil: ");
                    cv.Skills.Add(Console.ReadLine());

                    worker.CVler.Add(cv);
                    FileService.Write("workers.json", workers);

                    NotificationService.Send("CVler elave edildi");
                }
                else if (choice == 2)
                {
                    Console.Write("Seher: ");
                    string city = Console.ReadLine();

                    var vacs = employers.SelectMany(x => x.Vacancies)
                                        .Where(v => v.Sheher == city)
                                        .ToList();

                    foreach (var v in vacs)
                        Console.WriteLine($"{v.Title} - {v.Salary}");
                }
            }
            else
            {
                var employer = employers.FirstOrDefault(x => x.Username == username && x.Password == password);

                if (employer != null)
                {
                    Console.WriteLine("" +
                        "1.Vakansiya elave et " +
                        "\n2.Worker axtar");

                    if (!int.TryParse(Console.ReadLine(), out int choice)) return;

                    if (choice == 1)
                    {
                        Vacancy vacancy = new Vacancy();

                        Console.Write("Title: ");
                        vacancy.Title = Console.ReadLine();

                        Console.Write("Description: ");
                        vacancy.Description = Console.ReadLine();

                        Console.Write("Salary: ");
                        int.TryParse(Console.ReadLine(), out int sal);
                        vacancy.Salary = sal;

                        Console.Write("Seher: ");
                        vacancy.Sheher = Console.ReadLine();

                        employer.Vacancies.Add(vacancy);
                        FileService.Write("employers.json", employers);

                        NotificationService.Send("Vakansiya elave edildi");
                    }
                    else if (choice == 2)
                    {
                        Console.Write("Skill: ");
                        string skill = Console.ReadLine();

                        var result = workers.Where(w => w.CVler.Any(c => c.Skills.Contains(skill))).ToList();

                        foreach (var w in result)
                            Console.WriteLine($"{w.Name} {w.Surname}");
                    }
                }
                else
                {
                    Console.WriteLine("Tapilmadi");
                    LogService.Log("Login error");
                }
            }
        }
    }
}