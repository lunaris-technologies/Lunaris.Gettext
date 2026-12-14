using System.Runtime.InteropServices;

namespace Lunaris.Gettext.Helpers;

internal static partial class Environment
{
	// Windows only
	[LibraryImport("libc", EntryPoint = "_putenv_s", StringMarshalling = StringMarshalling.Utf8)]
	private static partial int _putenv_s(string name, string value);

	// UNIX only
	[LibraryImport("libc", EntryPoint = "setenv", StringMarshalling = StringMarshalling.Utf8)]
	private static partial int _setenv(string name, string value, int overwrite);

	[LibraryImport("libc", EntryPoint = "getenv", StringMarshalling = StringMarshalling.Utf8)]
	private static partial nint _getenv(string name);

	internal static bool SetEnvironment(string name, string value)
	{
		#if WINDOWS
		return Convert.ToBoolean(_putenv_s(name, value));
		#elif MACOS || LINUX
		return Convert.ToBoolean(_setenv(name, value, 1));
		#endif
	}

	internal static string? GetEnvironment(string name)
	{
		return Marshal.PtrToStringUTF8(_getenv(name));
	}
}
