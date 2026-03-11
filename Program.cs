DateTime Dato = DateTime.Now;
Console.WriteLine("Hva er ditt navn?");
string username = Console.ReadLine();
Console.WriteLine("Har du noen hobbier?");
string hobbies = Console.ReadLine();

var hour = Dato.Hour;
var output = $" {username}";

if (string.IsNullOrWhiteSpace(hobbies) ||hobbies == "Nei" || hobbies == "nei")
{

}
else
{
    output +=" Jeg håper du kan ha det gøy med " + hobbies + " i dag! ";
}

Dictionary<string, string> greetings = new Dictionary<string, string>();
greetings.Add("morning", "God morgen" + output);
greetings.Add("afternoon", "God ettermiddag" + output);
greetings.Add("evening", "God kveld" + output);

switch (hour)
{
    case < 12:
        Console.WriteLine(greetings["morning"]);
        break;
    case < 18:
        Console.WriteLine(greetings["afternoon"]);
        break;
    default:
        Console.WriteLine(greetings["evening"]);
        break;
}