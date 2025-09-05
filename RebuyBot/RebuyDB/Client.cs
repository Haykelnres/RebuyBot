using System;
using System.Collections.Generic;

namespace RebuyBot.RebuyDB;

public partial class Client
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? SecondName { get; set; }

    public long? TelegramIdentifier { get; set; }

    public string? PhoneNumber { get; set; }

    public DateTime? RegistrationDate { get; set; }

    public DateTime? XpDecreaseDate { get; set; }

    public int? XpCount { get; set; }
}
