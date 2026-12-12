> **Warning**
> Lunaris.Gettext is **not unmaintained**, it currently is feature complete with
> near-exact parity with gettext, and is therefore in **maintenance mode**,
> which means new releases will only feature bug fixes.

# Lunaris.Gettext

A C# library that directly interfaces with the native gettext library.

The syntax is meant to be near-exact with how you would utilize gettext via C,
including shorthands, except for certain function design changes for standard C#
conventions.

## Dependencies

gettext is the only **runtime dependency**. If you are on Linux, it comes
pre-installed on nearly all distributions. On macOS, it can be installed
[via Homebrew](https://formulae.brew.sh/formula/gettext#default). On Windows,
[gettext-iconv](https://mlocati.github.io/articles/gettext-iconv-windows.html)
can be installed for gettext.

## Testing Targets

Currently, these platforms are actively tested against the library:

- Linux
  - glibc (Fedora Linux)
  - musl (Alpine Linux)
- macOS
  - macOS 15 Sequoia (Intel)
- Windows
  - Windows 11 IoT Enterprise LTSC

## Example

```cs
global using static Lunaris.Gettext;

SetLocale(LocaleCategory.All, "eo");
BindTextDomain("ExampleApp", "/usr/share/locale");
TextDomain("ExampleApp");
BindTextDomainCodeset("ExampleApp", "UTF-8");

Console.WriteLine(GetString("Hello, world!"));
//                        -> Saluton, mondo!

// Plural forms
Console.WriteLine(
  string.Format(
    //              ▼ Singular form      ▼ Plural form         ▼ Count
    GetPluralString("I have {0} apple.", "I have {0} apples.", 2),
    2
  )
); // -> Mi havas 2 pomoj
```

## Usage with xgettext

To use Lunaris.Gettext with xgettext, use these flags:

```sh
xgettext \
	--output ExampleApp.pot \
	--from-code UTF-8 \
	--keyword \
	--keyword=GetString \
	--keyword=GetPluralString:1,2 \
	--keyword=__ \
	--keyword=__N:1,2 \
	Program.cs
```

---

![Designed by humans, not by AI](https://codeberg.org/lunaris-technologies/Lunaris.Gettext/raw/branch/main/assets/developed-by-humans.svg)
