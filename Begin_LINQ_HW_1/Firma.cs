using System;
using System.Collections.Generic;
using System.Text;

namespace Begin_LINQ_HW_1;

public enum ProfileBisiness
{
    IT,
    Finance,
    Marketing,
    Sales,
    HR
}

public class Firma
{
    public string Name { get; set; } = null;

    // Дата заснування
    public DateTime DateFounded { get; set; }

    // Профіль діяльності
    public ProfileBisiness Profile { get; set; }

    // ПІБ директора
    public string PIB { get; set; } = null;

    // Кількість працівників
    public int Count { get; set; }

    // Адреса
    public string Address { get; set; } = null;

    // Масив співробітників фірми
    public Employee[] Employees { get; set; } = Array.Empty<Employee>();
}
