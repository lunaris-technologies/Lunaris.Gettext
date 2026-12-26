using System.Reflection;
using System.Runtime.InteropServices;

namespace Lunaris.Gettext;

internal static class NativeResolver
{
	internal static void Initialize()
		=> NativeLibrary.SetDllImportResolver(typeof(Gettext).Assembly, ResolveNativeLibrary);

	private static nint ResolveNativeLibrary(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
	{
		string[] fallbacks = GetPlatformFallbacks(libraryName);

		foreach (var candidate in fallbacks)
			if (NativeLibrary.TryLoad(candidate, assembly, searchPath, out IntPtr handle))
				return handle;

		throw new DllNotFoundException($"{libraryName} is not installed on the system");
	}

	private static string[] GetPlatformFallbacks(string libraryName)
	{
		if (libraryName == "gettext")
			return true switch
			{
				_ when OperatingSystem.IsWindows() => ["libintl-8.dll", "libintl.dll"],
				_ when OperatingSystem.IsLinux() => ["libc.so.6", "libintl.so", "libgnuintl.so"],
				_ when OperatingSystem.IsMacOS() => [
					// Homebrew (Apple Silicon)
					"/opt/homebrew/lib/libintl.dylib",
					"/opt/homebrew/Cellar/gettext/1.0/lib/libintl.dylib",
					"/opt/homebrew/Cellar/gettext/0.26/lib/libintl.dylib",
					"/opt/homebrew/Cellar/gettext/0.25/lib/libintl.dylib",

					// Homebrew (Intel)
					"/usr/local/lib/libintl.dylib",
					"/usr/local/Cellar/gettext/1.0/lib/libintl.dylib",
					"/usr/local/Cellar/gettext/0.26/lib/libintl.dylib",
					"/usr/local/Cellar/gettext/0.25/lib/libintl.dylib",

					// MacPorts
					"/opt/local/lib/libintl.dylib",

					"libintl.dylib"
				],
				_ => []
			};

		if (libraryName == "libc")
			return true switch
			{
				_ when OperatingSystem.IsWindows() => ["msvcrt.dll"],
				_ when OperatingSystem.IsLinux() => ["libc.so.6"],
				_ when OperatingSystem.IsMacOS() => ["libSystem.dylib"],
				_ => []
			};

		return [libraryName];
	}
}
