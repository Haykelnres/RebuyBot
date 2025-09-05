using System;
using System.Collections.Generic;

namespace RebuyBot.RebuyDB;

public partial class Admin
{
    public short Id { get; set; }

    public string? FirstName { get; set; }

    public string? SecondName { get; set; }

    public long TelegramIdentifier { get; set; }

    public string? PhoneNumber { get; set; }
}
