using System;
using System.Collections.Generic;

// ===== Mediator =====
class CommandCentre
{
    private List<Runway> runways;
    private List<Aircraft> aircrafts;

    private Dictionary<Aircraft, Runway> aircraftRunwayMap = new();

    public CommandCentre(List<Runway> runways, List<Aircraft> aircrafts)
    {
        this.runways = runways;
        this.aircrafts = aircrafts;

        foreach (var runway in runways)
        {
            runway.SetCommandCentre(this);
        }

        foreach (var aircraft in aircrafts)
        {
            aircraft.SetCommandCentre(this);
        }
    }

    public void LandAircraft(Aircraft aircraft)
    {
        Console.WriteLine($"Aircraft {aircraft.Name} is landing.");
        Console.WriteLine("CommandCentre is checking runways.");

        if (aircraftRunwayMap.ContainsKey(aircraft))
        {
            Console.WriteLine($"Aircraft {aircraft.Name} is already landed.");
            return;
        }

        foreach (var runway in runways)
        {
            if (!runway.IsBusy)
            {
                runway.Occupy();
                aircraftRunwayMap[aircraft] = runway;

                Console.WriteLine($"Aircraft {aircraft.Name} has landed.");
                Console.WriteLine($"Runway {runway.Id} is busy!");
                return;
            }
        }

        Console.WriteLine($"Aircraft {aircraft.Name} could not land. All runways are busy.");
    }

    public void TakeOffAircraft(Aircraft aircraft)
    {
        Console.WriteLine($"Aircraft {aircraft.Name} is taking off.");

        if (!aircraftRunwayMap.ContainsKey(aircraft))
        {
            Console.WriteLine($"Aircraft {aircraft.Name} is not on any runway.");
            return;
        }

        var runway = aircraftRunwayMap[aircraft];

        runway.Release();
        aircraftRunwayMap.Remove(aircraft);

        Console.WriteLine($"Runway {runway.Id} is free!");
        Console.WriteLine($"Aircraft {aircraft.Name} has took off.");
    }
}

// ===== Aircraft =====
class Aircraft
{
    public string Name { get; }

    private CommandCentre? commandCentre;

    public Aircraft(string name)
    {
        Name = name;
    }

    public void SetCommandCentre(CommandCentre commandCentre)
    {
        this.commandCentre = commandCentre;
    }

    public void Land()
    {
        commandCentre?.LandAircraft(this);
    }

    public void TakeOff()
    {
        commandCentre?.TakeOffAircraft(this);
    }
}

// ===== Runway =====
class Runway
{
    public Guid Id { get; } = Guid.NewGuid();

    private CommandCentre? commandCentre;

    public bool IsBusy { get; private set; }

    public void SetCommandCentre(CommandCentre commandCentre)
    {
        this.commandCentre = commandCentre;
    }

    public void Occupy()
    {
        IsBusy = true;
    }

    public void Release()
    {
        IsBusy = false;
    }
}

// ===== Program =====
class Program
{
    static void Main(string[] args)
    {
        var runway1 = new Runway();
        var runway2 = new Runway();

        var aircraft1 = new Aircraft("Boeing 737");
        var aircraft2 = new Aircraft("Airbus A320");
        var aircraft3 = new Aircraft("Antonov AN-225");

        var commandCentre = new CommandCentre(
            new List<Runway> { runway1, runway2 },
            new List<Aircraft> { aircraft1, aircraft2, aircraft3 }
        );

        aircraft1.Land();
        Console.WriteLine();

        aircraft2.Land();
        Console.WriteLine();

        aircraft3.Land();
        Console.WriteLine();

        aircraft1.TakeOff();
        Console.WriteLine();

        aircraft3.Land();
        Console.WriteLine();

        aircraft2.TakeOff();
    }
}