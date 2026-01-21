// See https://aka.ms/new-console-template for more information

using System.Text.Json;

var joe = new Person("Joe", 55);
var json = JsonSerializer.Serialize(joe);
Console.WriteLine(json);

// Console.WriteLine("Hello, World!");
