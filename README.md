# SftMask/OCX Samples

C#, VB.NET and C++/MFC sample projects for **SftMask/OCX 8.0**, an ActiveX masked edit control for numeric, date, time and masked input with validation, for Windows Forms and C++/MFC applications.

![A SftMask/OCX date field with its popup calendar](images/sftmask-ocx.png)

**[Product page and free trial](https://softelvdm.com/Store/Product-Detail/Name/SftMask%20OCX%208%200?ProductId=3134)** · **[Documentation](https://softelvdm.com/Documentation/SftMask%20OCX%208%200)**

## What SftMask/OCX does

- Masked input that can mix date, time and numeric fields, masks and literals, with predefined placeholders and user-defined character ranges
- Numeric input with formatting, digits and fractions, a popup calculator for +, -, * and /, and up/down (spin) buttons with a minimum and maximum
- Date input with a popup calendar (first day of the week, week numbers, highlighted dates, earliest and latest date) and time input, in the system's formats or your own
- Autocomplete of text, file names and directories, insert and overtype modes, multilevel undo and OLE drag and drop
- A built-in caption, error images with tooltips for errors and warnings, text shown while the control doesn't have the input focus, and automatic advance to the next control
- Dark mode through the `DarkMode` property (`darkSftMaskAuto` follows the Windows light/dark setting, the default is `darkSftMaskOff`), Windows High Contrast, Per-Monitor DPI, and UI Automation for screen readers
- 32-bit and 64-bit ATL-based controls for Windows 10 and Windows 11 that need no MFC DLLs or other DLLs
- Applications you build with SftMask/OCX ship royalty-free

## Samples

| Sample | C# | VB.NET | C++ | Shows |
| --- | --- | --- | --- | --- |
| Sample1 | [Visual Studio - CSharp/Sample1](Visual%20Studio%20-%20CSharp/Sample1) | [Visual Studio - VB.NET/Sample1](Visual%20Studio%20-%20VB.NET/Sample1) | [VC++/Sample1](VC++/Sample1) | Masked edit controls of several kinds |
| Sample2 | [Visual Studio - CSharp/Sample2](Visual%20Studio%20-%20CSharp/Sample2) | [Visual Studio - VB.NET/Sample2](Visual%20Studio%20-%20VB.NET/Sample2) | [VC++/Sample2](VC++/Sample2) | Autocomplete |
| Sample3 | [Visual Studio - CSharp/Sample3](Visual%20Studio%20-%20CSharp/Sample3) | [Visual Studio - VB.NET/Sample3](Visual%20Studio%20-%20VB.NET/Sample3) | [VC++/Sample3](VC++/Sample3) | Captions |
| Sample4 | [Visual Studio - CSharp/Sample4](Visual%20Studio%20-%20CSharp/Sample4) | [Visual Studio - VB.NET/Sample4](Visual%20Studio%20-%20VB.NET/Sample4) | [VC++/Sample4](VC++/Sample4) | Input validation |

The documentation's [Samples](https://softelvdm.com/Documentation/SftMask%20OCX%208%200/Topic/g_samples) topic has a page for each sample.

## Building the samples

1. Install SftMask/OCX from the [product page](https://softelvdm.com/Store/Product-Detail/Name/SftMask%20OCX%208%200?ProductId=3134); the free trial works. Setup installs the product in `C:\Program Files (x86)\Softelvdm\SftMask OCX 8.0`, where the sample projects look for it, and registers the ActiveX control.
2. Open a sample's `.sln` file in Visual Studio 2019 or later and run it.

The C# and VB.NET samples are .NET Framework 4.8 projects. They reference the control's type library, which Setup registers, and `Softelvdm.OCXHelperV2.dll` in the product's `Redist` folder.

The C++ samples are MFC dialog applications that build 32-bit (Win32) and 64-bit (x64) applications. They include `SftDarkMode.h` from the `Softelvdm\DLLControl` folder that Setup installs next to the product folder, and use the Visual Studio 2019 (v142) toolset, which later versions of Visual Studio can retarget.

If the product is installed in another folder, set the `SftMaskOCXDir` environment variable to that folder, or change the default in `Directory.Build.props`.

## AI coding assistants

GitHub Copilot, Claude Code and other assistants that support remote MCP servers can search and read the SftMask/OCX documentation through `https://softelvdm.com/mcp` after you sign in once with a softelvdm.com account. The documentation is also published as [llms.txt](https://softelvdm.com/llms.txt).

## License

The sample code in this repository is available under the [MIT License](LICENSE), so you can copy it into your own applications. SftMask/OCX itself is commercial software, licensed under the [Softel vdm License Agreement](https://softelvdm.com/Purchase/License%20Agreement).
