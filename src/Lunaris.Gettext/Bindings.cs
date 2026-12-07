using System.Runtime.InteropServices;

namespace Lunaris.Gettext;

// NOTE: msgids need to be nint type to be codeset agonistic
public static partial class Gettext
{
	[LibraryImport("gettext", EntryPoint = "gettext")]
	private static partial nint _gettext(nint msgid);

	[LibraryImport("gettext", EntryPoint = "dgettext", StringMarshalling = StringMarshalling.Utf8)]
	private static partial nint _dgettext(string domainname, nint msgid);

	[LibraryImport("gettext", EntryPoint = "dcgettext", StringMarshalling = StringMarshalling.Utf8)]
	private static partial nint _dcgettext(string domainname, nint msgid, LocaleCategory category);

	[LibraryImport("gettext", EntryPoint = "ngettext")]
	private static partial nint _ngettext(nint msgid, nint msgidPlural, CULong n);

	[LibraryImport("gettext", EntryPoint = "dngettext", StringMarshalling = StringMarshalling.Utf8)]
	private static partial nint _dngettext(string domainname, nint msgid, nint msgidPlural, CULong n);

	[LibraryImport("gettext", EntryPoint = "dcngettext", StringMarshalling = StringMarshalling.Utf8)]
	private static partial nint _dcngettext(string domainname, nint msgid, nint msgidPlural, CULong n, LocaleCategory category);

	[LibraryImport("gettext", EntryPoint = "textdomain", StringMarshalling = StringMarshalling.Utf8)]
	private static partial nint _textdomain(string? domainname);

	[LibraryImport("gettext", EntryPoint = "bindtextdomain", StringMarshalling = StringMarshalling.Utf8)]
	private static partial nint _bindtextdomain(string domainname, string? dirname);

	[LibraryImport("gettext", EntryPoint = "bind_textdomain_codeset", StringMarshalling = StringMarshalling.Utf8)]
	private static partial nint _bind_textdomain_codeset(string domainname, string? codeset);

	[LibraryImport("libc", EntryPoint = "setlocale", StringMarshalling = StringMarshalling.Utf8)]
	private static partial nint _setlocale(LocaleCategory category, string? locale);

	[LibraryImport("libc", EntryPoint = "_putenv_s", StringMarshalling = StringMarshalling.Utf8)]
	private static partial int _putenv_s(string name, string value);

	[LibraryImport("libc", EntryPoint = "getenv", StringMarshalling = StringMarshalling.Utf8)]
	private static partial nint _getenv(string varname);

	[LibraryImport("kernel32.dll", EntryPoint = "IsValidLocaleName", StringMarshalling = StringMarshalling.Utf16)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static partial bool _IsValidLocaleName(string lpLocaleName);
}
