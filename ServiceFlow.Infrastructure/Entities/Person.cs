using System;
using System.Collections.Generic;

namespace ServiceFlow.Infrastructure.Entities;

public partial class Person
{
    public int PersonId { get; set; }

    public string FirstName { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public string? Email { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public string City { get; set; } = null!;

    public virtual Customer? Customer { get; set; }

    public virtual User? User { get; set; }
}
