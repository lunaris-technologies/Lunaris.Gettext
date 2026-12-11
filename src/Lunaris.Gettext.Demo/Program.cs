using Lunaris.Gettext;

Gettext.BindTextDomain("Lunaris.Gettext.Tests", $"{AppContext.BaseDirectory}locale");
Gettext.BindTextDomainCodeset("Lunaris.Gettext.Tests", "UTF-8");
Gettext.TextDomain("Lunaris.Gettext.Tests");

Console.WriteLine(Gettext.GetString("Hello, world!"));
