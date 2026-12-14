using System.Globalization;
using System.Runtime.InteropServices;

namespace Lunaris.Gettext;

/// <summary>
/// Locale categories for controlling how <see cref="Gettext" /> formats messages
/// </summary>
/// <seealso cref="Gettext.SetLocale(LocaleCategory, string)" />
public enum LocaleCategory
{
#if WINDOWS
	/// <summary>Category for character classification and case-conversion rules</summary>
	CType = -1,
#elif MACOS
	/// <summary>Category for character classification and case-conversion rules</summary>
	CType = 2,
#elif LINUX
	/// <summary>Category for character classification and case-conversion rules</summary>
	CType = 0,
#endif

#if WINDOWS
	/// <summary>Category for general numeric rules that don't apply to <see cref="Monetary" />.</summary>
	Numeric = -1,
#elif MACOS
	/// <summary>Category for general numeric rules that don't apply to <see cref="Monetary" />.</summary>
	Numeric = 4,
#elif LINUX
	/// <summary>Category for general numeric rules that don't apply to <see cref="Monetary" />.</summary>
	Numeric = 1,
#endif

#if WINDOWS
	/// <summary>Category for dates and times.</summary>
	Time = -1,
#elif MACOS
	/// <summary>Category for dates and times.</summary>
	Time = 5,
#elif LINUX
	/// <summary>Category for dates and times.</summary>
	Time = 2,
#endif

#if WINDOWS
	/// <summary>Category for string sorting and character-collation order.</summary>
	Collate = -1,
#elif MACOS
	/// <summary>Category for string sorting and character-collation order.</summary>
	Collate = 1,
#elif LINUX
	/// <summary>Category for string sorting and character-collation order.</summary>
	Collate = 3,
#endif

#if WINDOWS
	/// <summary>Category for currency formatting conventions.</summary>
	Monetary = -1,
#elif MACOS
	/// <summary>Category for currency formatting conventions.</summary>
	Monetary = 3,
#elif LINUX
	/// <summary>Category for currency formatting conventions.</summary>
	Monetary = 4,
#endif

#if WINDOWS
	/// <summary>Category for the user interface.</summary>
	Messages = -1,
#elif MACOS
	/// <summary>Category for the user interface.</summary>
	Messages = 6,
#elif LINUX
	/// <summary>Category for the user interface.</summary>
	Messages = 5,
#endif

#if WINDOWS
	/// <summary>All categories.</summary>
	All = -1
#elif MACOS
	/// <summary>All categories.</summary>
	All = 0
#elif LINUX
	/// <summary>All categories.</summary>
	All = 6
#endif
}

/// <summary>
/// The main <c>Gettext</c> class.
/// </summary>
/// <seealso cref="GetString" />
/// <seealso cref="GetPluralString" />
public static partial class Gettext
{
	static Gettext()
	{
		NativeResolver.Initialize();

		SetLocale(LocaleCategory.All, "");
	}

	/// <summary>
	/// Gets <paramref name="msgid" /> from the selected domain using <see cref="LocaleCategory.Messages" />.
	/// </summary>
	/// <param name="msgid">The message ID.</param>
	public static string GetString(string msgid)
		=> Marshal.PtrToStringUTF8(_gettext(Marshal.StringToCoTaskMemUTF8(msgid)))!;

	/// <summary>
	/// Gets <paramref name="msgid" /> from <paramref name="domain" /> using <see cref="LocaleCategory.Messages" />.
	/// </summary>
	/// <param name="domain">The domain to get <paramref name="msgid" /> from.</param>
	/// <param name="msgid">The message ID.</param>
	public static string GetStringFromDomain(string domain, string msgid)
		=> Marshal.PtrToStringUTF8(_dgettext(domain, Marshal.StringToCoTaskMemUTF8(msgid)))!;

	/// <summary>
	/// Gets <paramref name="msgid" /> from <paramref name="domain" /> using <paramref name="category" />.
	/// </summary>
	/// <param name="domain">The domain to get <paramref name="msgid" /> from.</param>
	/// <param name="msgid">The message ID.</param>
	/// <param name="category">The <see cref="LocaleCategory"/> to use.</param>
	public static string GetStringFromDomainWithCategory(string domain, string msgid, LocaleCategory category)
		=> Marshal.PtrToStringUTF8(_dcgettext(domain, Marshal.StringToCoTaskMemUTF8(msgid), category))!;

	/// <summary>
	/// Gets <paramref name="msgid" /> and <paramref name="msgidPlural" /> from the selected domain using <see cref="LocaleCategory.Messages" />.
	/// </summary>
	/// <remarks><c>{0}</c> should be reserved for <paramref name="n" />.</remarks>
	/// <param name="msgid">The singular message ID.</param>
	/// <param name="msgidPlural">The plural message ID.</param>
	/// <param name="n">The count.</param>
	public static string GetPluralString(string msgid, string msgidPlural, nuint n)
		=> Marshal.PtrToStringUTF8(_ngettext(Marshal.StringToCoTaskMemUTF8(msgid), Marshal.StringToCoTaskMemUTF8(msgidPlural), new CULong(n)))!;

	/// <summary>
	/// Gets <paramref name="msgid" /> and <paramref name="msgidPlural" /> from <paramref name="domainname"/> using <see cref="LocaleCategory.Messages" />.
	/// </summary>
	/// <remarks><c>{0}</c> should be reserved for <paramref name="n" />.</remarks>
	/// <param name="domainname">The domain to get <paramref name="msgid" /> and <paramref name="msgidPlural" /> from</param>
	/// <param name="msgid">The singular message ID.</param>
	/// <param name="msgidPlural">The plural message ID.</param>
	/// <param name="n">The count.</param>
	public static string GetPluralStringFromDomain(string domainname, string msgid, string msgidPlural, nuint n)
		=> Marshal.PtrToStringUTF8(_dngettext(domainname, Marshal.StringToCoTaskMemUTF8(msgid), Marshal.StringToCoTaskMemUTF8(msgidPlural), new CULong(n)))!;

	/// <summary>
	/// Gets <paramref name="msgid" /> and <paramref name="msgidPlural" /> from <paramref name="domainname"/> using <paramref name="category"/>.
	/// </summary>
	/// <remarks><c>{0}</c> should be reserved for <paramref name="n" />.</remarks>
	/// <param name="domainname">The domain to get <paramref name="msgid" /> and <paramref name="msgidPlural" /> from</param>
	/// <param name="msgid">The singular message ID.</param>
	/// <param name="msgidPlural">The plural message ID.</param>
	/// <param name="n">The count.</param>
	/// <param name="category">The <see cref="LocaleCategory"/> to use.</param>
	public static string GetPluralStringFromDomainWithCategory(string domainname, string msgid, string msgidPlural, nuint n, LocaleCategory category)
		=> Marshal.PtrToStringUTF8(_dcngettext(domainname, Marshal.StringToCoTaskMemUTF8(msgid), Marshal.StringToCoTaskMemUTF8(msgidPlural), new CULong(n), category))!;

	/// <summary>
	/// Gets or sets the active message domain.
	/// </summary>
	/// <param name="domainname">The message domain.</param>
	public static string TextDomain(string? domainname)
		=> Marshal.PtrToStringUTF8(_textdomain(domainname))!;

	/// <summary>
	/// Associates <paramref name="domainname" /> with <paramref name="dirname" />.
	/// </summary>
	/// <param name="domainname">The message domain.</param>
	/// <param name="dirname">The directory of stored locales. In most cases, this should be <c>/usr/share/locale</c>, or the target platform's equivalent.</param>
	public static string BindTextDomain(string domainname, string? dirname)
		=> Marshal.PtrToStringUTF8(_bindtextdomain(domainname, dirname))!;

	/// <summary>
	/// Binds <paramref name="codeset" /> with <paramref name="domainname" />.
	/// </summary>
	/// <param name="domainname">The message domain.</param>
	/// <param name="codeset">The codeset. In most cases, this should be <c>UTF-8</c>.</param>
	public static string BindTextDomainCodeset(string domainname, string? codeset)
		=> Marshal.PtrToStringUTF8(_bind_textdomain_codeset(domainname, codeset))!;

	/// <summary>
	/// Sets <paramref name="locale" /> for the specified <paramref name="category" />.
	/// </summary>
	/// <remarks>
	/// In most cases, you do not need to call this function.
	/// </remarks>
	/// <exception cref="CultureNotFoundException">
	/// <paramref name="locale" /> is not valid
	/// </exception>
	/// <param name="category">The locale category.</param>
	/// <param name="locale">
	/// The locale in the POSIX locale identifier format.
	/// Leaving this parameter blank derives the locale from the environment.
	/// Setting this parameter as <c>null</c> returns the current locale for <paramref name="category" />.
	/// </param>
	/// <seealso cref="LocaleCategory" />
	public static string? SetLocale(LocaleCategory category, string? locale)
	{
		if (locale is null)
		{
			// for Windows
			if (OperatingSystem.IsWindows())
				return Helpers.Environment.GetEnvironment($"LC_{Enum.GetName(category)!.ToUpperInvariant()}");

			// for Linux and macOS
			return Marshal.PtrToStringUTF8(_setlocale(category, null))!;
		}

		if (category == LocaleCategory.All && locale == "")
		{
			// TODO: implement a way to properly derive
			//       $LC_ALL/setlocale(LC_ALL) from $LANGUAGE and $LANG
			//       environment variables for all platforms
			Helpers.Environment.SetEnvironment("LANGUAGE", "");
			Helpers.Environment.SetEnvironment("LANG", "");

			// for Windows
			if (OperatingSystem.IsWindows())
				foreach (LocaleCategory listedCategory in Enum.GetValues<LocaleCategory>())
				{
					Helpers.Environment.SetEnvironment($"LC_{Enum.GetName(listedCategory)!.ToUpperInvariant()}", "");
					return locale;
				}

			// for Linux and macOS
			return Marshal.PtrToStringUTF8(_setlocale(LocaleCategory.All, ""))
			       ?? throw new CultureNotFoundException($"\"{locale}\" is not a valid locale");
		}

		// for Windows
		if (OperatingSystem.IsWindows())
		{
			// use C locale if the locale is C or POSIX (Windows only supports C locale, but POSIX works the exact same as C)
			if (locale == "C" || locale == "POSIX")
			{
				Helpers.Environment.SetEnvironment($"LC_{Enum.GetName(category)!.ToUpperInvariant()}", "C");
				return locale;
			}

			// we cant use setlocale to validate the locale, so we use this Windows API function instead
			if (!Helpers.Windows.Locale.IsValidLocaleName(locale))
				throw new CultureNotFoundException($"\"{locale}\" is not a valid locale");

			Helpers.Environment.SetEnvironment($"LC_{Enum.GetName(category)!.ToUpperInvariant()}", locale);
			return locale;
		}

		// for Linux and macOS
		var currentLocale = Marshal.PtrToStringUTF8(_setlocale(category, locale))
		                    ?? throw new CultureNotFoundException($"\"{locale}\" is not a valid locale");
		Helpers.Environment.SetEnvironment($"LC_{Enum.GetName(category)!.ToUpperInvariant()}", locale); // set the corresponding environment variable as well as a fail-safe
		return currentLocale;
	}
}
