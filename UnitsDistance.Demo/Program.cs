using MarcusMedina.Units.Distance.Metric;
using MarcusMedina.Units.Distance.British;
using MarcusMedina.Units.Distance.SwedishOld;
using MarcusMedina.Units.Distance.Astronomical;
using MarcusMedina.Units.Distance.Microscopic;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Divider("Units.Distance Demo – Distance conversion, made fluent");

Divider("Metric & British");
var trip = 42.Kilometers();
Console.WriteLine($"42 km                   : {trip}");
Console.WriteLine($"-> miles                : {trip.ToMiles():F2}");
Console.WriteLine($"1 nautical mile -> m    : {1.NauticalMiles().ToMeters()}");

Divider("Historical Swedish");
var oldMap = 10.Alnar();
Console.WriteLine($"10 alnar                : {oldMap}");
Console.WriteLine($"1 Swedish mile -> km    : {1.SwedishMiles().ToKilometers()}");

Divider("Astronomical — from here to the stars");
var star = 4.24.LightYears();
Console.WriteLine($"4.24 light-years        : {star}");
Console.WriteLine($"-> parsecs              : {star.ToParsecs():F3}");
Console.WriteLine($"1 AU -> km              : {1.AstronomicalUnits().ToKilometers():N0}");
Console.WriteLine($"1 gigaparsec -> ly      : {1.Gigaparsecs().ToLightYears():E3}");

Divider("Microscopic — down to the Planck length");
Console.WriteLine($"1 Ångström -> m         : {1.Angstroms().ToMeters()}");
Console.WriteLine($"1 Bohr radius -> pm     : {1.BohrRadii().ToPicometers():F4}");

Divider("Arithmetic & comparisons");
var total = trip + 1.SwedishMiles();
Console.WriteLine($"42 km + 1 Swedish mile  : {total}");
Console.WriteLine($"star > trip             : {star > trip}");

Divider("DEMO COMPLETE – Distance math has never been this fluent!");

void Divider(string title)
{
    Console.WriteLine("\n=============================================");
    Console.WriteLine(" " + title);
    Console.WriteLine("=============================================\n");
}
