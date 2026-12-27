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
| DemoSample | [Visual Studio - CSharp/DemoSample](Visual%20Studio%20-%20CSharp/DemoSample) | [Visual Studio - VB.NET/DemoSample](Visual%20Studio%20-%20VB.NET/DemoSample) | [VC++/DemoSample](VC++/DemoSample) | Fields for a phone number, a ZIP code, a date with the popup calendar, amounts with the popup calculator, an IP address, a serial number, a PIN code, a city with autocompletion and more, with options for editing and the look of the control |
| EventViewer | [Visual Studio - CSharp/EventViewer](Visual%20Studio%20-%20CSharp/EventViewer) | [Visual Studio - VB.NET/EventViewer](Visual%20Studio%20-%20VB.NET/EventViewer) | [VC++/EventViewer](VC++/EventViewer) | The events of an amount, a date and a part number and their arguments, with `CustomValidation` refusing amounts over 10,000 |
| DataEntry | [Visual Studio - CSharp/DataEntry](Visual%20Studio%20-%20CSharp/DataEntry) | [Visual Studio - VB.NET/DataEntry](Visual%20Studio%20-%20VB.NET/DataEntry) | [VC++/DataEntry](VC++/DataEntry) | A form for customer records with validation messages, autocompletion of the city and the state, and Undo and Save buttons that follow the changes |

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
