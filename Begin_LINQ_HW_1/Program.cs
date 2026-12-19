using Begin_LINQ_HW_1;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Hello, World! Beginning LINQ");

// створюємо список об'єктів класу Firma

Firma[] firms =
{
    new Firma
    {
        Name = "Tech Solutions",
        DateFounded = new DateTime(2020, 5, 10),
        Profile = ProfileBisiness.IT,
        PIB = "John Doe",
        Count = 50,
        Address = "123 Tech Street, London",

        Employees = new[]
        {
            new Employee { FullName = "Lionel Messi",  
                Position = "Manager",   
                Phone = "234567890", 
                Email = "dimessi@tech.com",   
                Salary = 5000m },
            new Employee { FullName = "John Smith",    
                Position = "Developer", 
                Phone = "501234567", 
                Email = "john@tech.com",      
                Salary = 4000m }
        }
    },
    new Firma
    {
        Name = "Food Market",
        DateFounded = DateTime.Today.AddDays(-123),
        Profile = ProfileBisiness.Marketing,
        PIB = "Jane White",
        Count = 120,
        Address = "10 Food Road, London",

        Employees = new[]
        {
            new Employee { FullName = "Jane White",  
                Position = "Manager", 
                Phone = "231234567", 
                Email = "diwhite@food.com", 
                Salary = 4500m },
            new Employee { FullName = "Bob Marley",  
                Position = "Chef",    
                Phone = "502345678", 
                Email = "bob@food.com",     
                Salary = 3000m }
        }
    },
    new Firma
    {
        Name = "Marketing Gurus",
        DateFounded = new DateTime(2018, 3, 15),
        Profile = ProfileBisiness.Marketing,
        PIB = "Alice Johnson",
        Count = 20,
        Address = "789 Marketing Blvd, Paris",

        Employees = new[]
        {
            new Employee { FullName = "Diana Prince",   
                Position = "Manager",              
                Phone = "234123456", 
                Email = "diprince@marketing.com", 
                Salary = 4800m },
            new Employee { FullName = "Alice Johnson",  
                Position = "Marketing Specialist", 
                Phone = "503456789", 
                Email = "alice@marketing.com",    
                Salary = 3500m }
        }
    },
    new Firma
    {
        Name = "IT Innovators",
        DateFounded = new DateTime(2015, 7, 20),
        Profile = ProfileBisiness.IT,
        PIB = "David Wilson",
        Count = 250,
        Address = "987 IT Drive, London",

        Employees = new[]
        {
            new Employee { FullName = "David Wilson",  
                Position = "Director",  
                Phone = "504567890", 
                Email = "david@it.com", 
                Salary = 6000m },
            new Employee { FullName = "Lionel Richie", 
                Position = "Developer", 
                Phone = "235123456", 
                Email = "lio@it.com",   
                Salary = 4200m }
        }
    },
    new Firma
    {
        Name = "Finance Experts",
        DateFounded = new DateTime(2010, 1, 1),
        Profile = ProfileBisiness.Finance,
        PIB = "Jane Smith",
        Count = 30,
        Address = "456 Finance Avenue, Berlin",

        Employees = new[]
        {
            new Employee { FullName = "Jane Smith", 
                Position = "Accountant", 
                Phone = "505678901", 
                Email = "jane@finance.com", 
                Salary = 3800m }
        }
    },
    new Firma
    {
        Name = "White Food Black",
        DateFounded = new DateTime(2000, 1, 1),
        Profile = ProfileBisiness.Sales,
        PIB = "Mr Black",
        Count = 150,
        Address = "321 Sales Road, London",

        Employees = new[]
        {
            new Employee { FullName = "Mr Black", 
                Position = "Director", 
                Phone = "506789012", 
                Email = "mrblack@sales.com", 
                Salary = 5500m }
        }
    },
    new Firma
    {
        Name = "HR Solutions",
        DateFounded = new DateTime(2022, 6, 1),
        Profile = ProfileBisiness.HR,
        PIB = "Charlie Davis",
        Count = 25,
        Address = "654 HR Lane, Kyiv",

        Employees = new[]
        {
            new Employee { FullName = "Charlie Davis", 
                Position = "Manager", 
                Phone = "237654321", 
                Email = "dihr@hr.com", 
                Salary = 3200m }
        }
    },
    new Firma
    {
        Name = "Marketing Experts",
        DateFounded = DateTime.Today.AddYears(-3),
        Profile = ProfileBisiness.Marketing,
        PIB = "Frank Miller",
        Count = 45,
        Address = "753 Marketing Avenue, London",

        Employees = new[]
        {
            new Employee { FullName = "Frank Miller", 
                Position = "Manager", 
                Phone = "507890123", 
                Email = "frank@marketing.com", 
                Salary = 4000m }
        }
    }
};

void PrintFirms(string title, IEnumerable<Firma> found)
{
    Console.WriteLine($"\n{title}");
    foreach (var f in found)
    {
        Console.WriteLine(
            $">>> {f.Name} \n заснована: {f.DateFounded:dd.MM.yyyy} \n " +
            $"профіль: {f.Profile} \n директор: {f.PIB} \n " +
            $"працівників: {f.Count} \n адреса: {f.Address}");
    }
}

void PrintEmployees(string title, IEnumerable<Employee> found)
{
    Console.WriteLine($"\n{title}");
    foreach (var e in found)
        Console.WriteLine($">>> {e.FullName} \n {e.Position} \n " +
            $"{e.Phone} \n {e.Email} \n {e.Salary}");
}

// 1. Отримати інформацію про всі фірми
var allFirms = from f in firms
               select f;
PrintFirms("1. Усі фірми:", allFirms);

// 2. Фірми, у назві яких є слово Food
var foodFirms = from f in firms
                where f.Name.Contains("Food")
                select f;
PrintFirms("2. Фірми, у назві яких є слово Food:", foodFirms);

// 3. Фірми, які працюють у галузі маркетингу
var marketingFirms = from f in firms
                     where f.Profile == ProfileBisiness.Marketing
                     select f;
PrintFirms("3. Фірми у галузі Marketing:", marketingFirms);

// 4. Фірми, які працюють у галузі маркетингу або IT
var marketingOrItFirms = from f in firms
                         where f.Profile == ProfileBisiness.Marketing
                            || f.Profile == ProfileBisiness.IT
                         select f;
PrintFirms("4. Фірми у галузі Marketing або IT:", marketingOrItFirms);

// 5. Фірми з кількістю співробітників, більшою за 100
var moreThan100 = from f in firms
                  where f.Count > 100
                  select f;
PrintFirms("5. Фірми з кількістю співробітників > 100:", moreThan100);

// 6. Фірми з кількістю співробітників у діапазоні від 100 до 300
var from100To300 = from f in firms
                   where f.Count >= 100 && f.Count <= 300
                   select f;
PrintFirms("6. Фірми з кількістю співробітників від 100 до 300:", from100To300);

// 7. Фірми, які знаходяться в Лондоні
var londonFirms = from f in firms
                  where f.Address.Contains("London")
                  select f;
PrintFirms("7. Фірми в Лондоні:", londonFirms);

// 8. Фірми, у яких прізвище директора White
var directorWhite = from f in firms
                    where f.PIB.Contains("White")
                    select f;
PrintFirms("8. Фірми, у яких прізвище директора White:", directorWhite);

// 9. Фірми, які засновані більше двох років тому
var olderThanTwoYears = from f in firms
                        where f.DateFounded < DateTime.Today.AddYears(-2)
                        select f;
PrintFirms("9. Фірми, засновані більше двох років тому:", olderThanTwoYears);

// 10. Фірми, з дня заснування яких минуло 123 дні
var founded123DaysAgo = from f in firms
                        where (DateTime.Today - f.DateFounded.Date).Days == 123
                        select f;
PrintFirms("10. Фірми, з дня заснування яких минуло 123 дні:", founded123DaysAgo);

// 11. Фірми, у яких прізвище директора Black і назва містить слово White
var blackAndWhite = from f in firms
                    where f.PIB.Contains("Black") && f.Name.Contains("White")
                    select f;
PrintFirms("11. Директор Black і назва містить White:", blackAndWhite);

// завдання 2

// var allFirms = firms.Select(f => f);
// var foodFirms = firms.Where(f => f.Name.Contains("Food"));
// var marketingFirms = firms.Where(f => f.Profile == ProfileBisiness.Marketing);
// var marketingOrItFirms = firms.Where(f =>
// f.Profile == ProfileBisiness.Marketing ||
// f.Profile == ProfileBisiness.IT);
// і т.д.

//  завдання 3

// 1. Усі співробітники конкретної фірми (наприклад, "Tech Solutions")
var techEmployees = firms
    .Where(f => f.Name == "Tech Solutions")
    .SelectMany(f => f.Employees);
PrintEmployees("1. Усі співробітники фірми 'Tech Solutions':", techEmployees);

// 2. Співробітники конкретної фірми із зарплатою > 4000
var techHighSalary = firms
    .Where(f => f.Name == "Tech Solutions")
    .SelectMany(f => f.Employees)
    .Where(e => e.Salary > 4000m);
PrintEmployees("2. Співробітники 'Tech Solutions' із зарплатою > 4000:", techHighSalary);

// 3. Співробітники всіх фірм, у яких посада "Manager"
var allManagers = firms
    .SelectMany(f => f.Employees)
    .Where(e => e.Position == "Manager");
PrintEmployees("3. Співробітники всіх фірм на посаді Manager:", allManagers);

// 4. Співробітники, у яких телефон починається з "23"
var phoneStarting23 = firms
    .SelectMany(f => f.Employees)
    .Where(e => e.Phone.StartsWith("23"));
PrintEmployees("4. Співробітники, у яких телефон починається з '23':", phoneStarting23);

// 5. Співробітники, у яких Email починається з "di"
var emailStartingDi = firms
    .SelectMany(f => f.Employees)
    .Where(e => e.Email.StartsWith("di", StringComparison.OrdinalIgnoreCase));
PrintEmployees("5. Співробітники, у яких Email починається з 'di':", emailStartingDi);

// 6. Співробітники, у яких ім'я Lionel
var namedLionel = firms
    .SelectMany(f => f.Employees)
    .Where(e => e.FullName
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .FirstOrDefault() == "Lionel");
PrintEmployees("6. Співробітники, у яких ім'я Lionel:", namedLionel);