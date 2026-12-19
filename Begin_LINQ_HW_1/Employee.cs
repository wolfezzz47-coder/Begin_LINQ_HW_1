using System;
using System.Collections.Generic;
using System.Text;

namespace Begin_LINQ_HW_1;

public class Employee
{
    // ПІБ співробітника (формат "Ім'я Прізвище")
    public string FullName { get; set; } = string.Empty;

    // Посада
    public string Position { get; set; } = string.Empty;

    // Контактний телефон
    public string Phone { get; set; } = string.Empty;

    // Email
    public string Email { get; set; } = string.Empty;

    // Заробітна плата
    public decimal Salary { get; set; }
}
