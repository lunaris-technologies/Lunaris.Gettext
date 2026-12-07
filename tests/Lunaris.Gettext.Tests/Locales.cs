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
		Gettext.SetLocale(LocaleCategory.Messages, "C");
		var result = Gettext.SetLocale(LocaleCategory.Messages, null);

		Assert.Equal("C", result);
	}
}
