using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace APIdlyaKursovoy.Models;

public partial class RegistrationCard
{
    public int IdRegistrationCards { get; set; }

    public int NumberOfClientRegistration { get; set; }

    public int NumberOfRoom { get; set; }

    public DateTime? DataPribitiya { get; set; }

    public string? SurName { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? TypeOfDocument { get; set; }

    public int SerialAndNumberOfDocument { get; set; }

    public DateTime? BirthDay { get; set; }

    public string? Sex { get; set; }

    public string? HomeAddress { get; set; }

    public int? IdClient { get; set; }

    public DateTime? DataUbitiya { get; set; }
    [JsonIgnore]
    public virtual Client? IdClientNavigation { get; set; }
}
