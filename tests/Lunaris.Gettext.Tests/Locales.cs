namespace Lunaris.Gettext.Tests;

public class Locales
{
	[Fact]
	public void ValidLocale()
	{
		var result = Gettext.SetLocale(LocaleCategory.Messages, "C");

		Assert.Equal("C", result);
	}

	[Fact]
	public void ReturnLocale()
	{
		Gettext.SetLocale(LocaleCategory.All, "C");
		var result = Gettext.SetLocale(LocaleCategory.All, null);

		Assert.Equal("C", result);
	}
}
