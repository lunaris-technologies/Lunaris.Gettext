using System.Runtime.InteropServices;

namespace Lunaris.Gettext.Helpers.Windows;

internal static partial class Locale
{
	[LibraryImport("kernel32.dll", EntryPoint = "IsValidLocaleName", StringMarshalling = StringMarshalling.Utf16)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static partial bool IsValidLocaleName(string lpLocaleName);
}
