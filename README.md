# EmptyWPFwithScroll
Every time i started a new project i needed to do this for the base program in windows. Finally here it is - my copy&paste template for a new WPF-project with a 'Display' as console output.  
With Java i did happen to use the Apache Server and he closed everything even the console output. So i started to have such outputs in my Java FXML programs.  
As i am fond of C# and only use this anymore i dearly needed that for C#.  

Make it to a project template under 'Project -> export template'. There you take the whole project and add a few words for your convenience. Visual Studio will add it to your local templates and you can start to use it.

## State 01.12.2026 ( version 1.1.3 )

- **Window:** menu 'File -> Quit' and below it the output. The output fills the window, the menu follows its width, and at the start the window is not higher than the work area of the screen.
- **`Display( text )`** appends a line and scrolls to the end. It may be called from a worker thread: the line is then written by the user interface a little later. An empty text or null writes no line.
- **`ArrayToString( data, textWrap )`** turns a ragged array into text, the values are separated by `; ` because a comma is already the decimal sign in some languages. 'textWrap: true' gives one line per row.
- **Versions:** 'MainWindow' 1.1.3 and 'App' 0.1, both shown at the start. The program name in this line comes from the assembly, so a copy shows its own name. ( Update 14.12.26: 'MainWindow' is 1.2.0, the package 1.3.0. )
- **Manifest ( Update 09.12.26, version 1.2.1 ):** `app.manifest` is embedded into the program. It names Windows 10 and 11 as supported, says the program scales itself per monitor ( `PerMonitorV2` ; WPF does the scaling ) and runs with the rights of the user who starts it ( `asInvoker` ). Without it the App Certification Kit of the Windows SDK warns: no compatibility manifest ( test 64 ), not DPI aware ( test 65 ), and for a package no `PerMonitorV2` ( test 92 ).
- **What the chapters of `Windows-Hello-Demo` brought ( Update 14.12.26, version 1.3.0 ):**
  - The menu bar has a name for screen readers and test programs ( `AutomationProperties.Name="Main menu"` ); without it UI automation shows a nameless 'Menu' ( chapter 10, inspect ).
  - **`Execute( action, lockMenus )`** is the one place for the errors of a menu item: the error is shown with `Display`, the program goes on. While the action runs, every menu except 'File' is disabled, so a second click cannot start it twice; 'File -> Quit' stays usable.
  - **`ClosingToken`** is cancelled when the window closes. Work in the background asks it and stops; a cancellation after closing is not shown as an error.
  - Every source file names its version in its head.
- **Requirements:** .NET 11 ( `net11.0-windows` ; Update 14.12.26, before .NET 10 ), no packages.
- **License:** Apache 2.0, file `LICENSE`.

Known limits ( measured ): a long line is not wrapped, it is scrolled horizontally. `ArrayToString( null )` gives a 'NullReferenceException', a missing row an 'ArgumentNullException'.

## Appendix

**Update 01.12.26 (version 1.1.3):** the license is Apache 2.0 (file `LICENSE`); the output fills the window, the menu follows its width, the window fits the screen, `Display` may be called from a worker thread, `ArrayToString` separates with `; `; target framework is now `net10.0-windows`, the program shows its version and the one of the class `App` at the start, and `Window_Closing` is connected only once (in the XAML).

### Tests and what they are good for

A small console program, kept outside of this repository, loads the built program, opens its window and prints one line per measured value. It was run before and after the changes of 01.12.2026 ( Windows 11, .NET 10, German number format, screen work area 1536 x 816 ). The file in the test folder was compared with the built one by its hash, so the right version was measured.

|What it checks and why|1.1.1|1.1.2|
|-|-|-|
|window height: the lower end of the output must not be hidden|882, does not fit|816, fits|
|height of the output / of the content: the output is the purpose of the template|68 / 844|738 / 778|
|menu width / content width with a window of 1200|800 / 1186|1186 / 1186|
|`Display` from a worker thread: long calculations report from there|InvalidOperationException|text arrives|
|`ArrayToString` of 1.5 and 2.5: the values have to be distinguishable|`1,5, 2,5`|`1,5; 2,5`|
|4000 outputs: does the growing text get slow?|193 ms|172 ms, no difference worth mentioning|

Version 1.1.3 changes only the license and the file headers; its run equals the one of 1.1.2 except for the times.

Not tested: the export as a project template, several screens, a task bar at the top or at the left.

**Update 09.12.26 ( versions 1.2.0 and 1.2.1 ):** the program gets `app.manifest` ( project file: `<ApplicationManifest>` ). Measured on one computer ( Windows 11, .NET SDK 11.0.101 ): built before and after into empty folders, 0 warnings, 0 errors both times; the manifest ( `PerMonitorV2` and the id of Windows 10/11 ) is in the built program after the change and not before; the program starts, its window answers and it ends with exit code 0 when closed. Where the warnings came from: a run of the App Certification Kit on an installer made from version 1.1.3 ( tests 64 and 65 WARNING ), and on a package of another program, where writing `PerMonitorV2` into its manifest turned test 92 from WARNING to PASS. Then the kit itself, on a signed installer of the program, compared with its run on 1.1.3 ( also signed, same installer ):

|Version|Result|What changed against 1.1.3|
|-|-|-|
|1.2.0|WARNING, 21 PASS, 2 WARNING|64 and 65 PASS, but **11 'execution level' now WARNING**: 'not marked as manifested'|
|1.2.1|WARNING, 22 PASS, 1 WARNING|only 64 and 65, both PASS|

The cause of 11, read in the two builds: without an own manifest the .NET SDK embeds one that names the execution level ( `asInvoker` ); an own manifest replaces it, and 1.2.0 did not name it. Version 1.2.1 names it again. The warning left is test 3 ( files `~DF….TMP` written into `C:\Windows\SystemTemp`, most likely by Windows Installer itself ). After each run the program, its folder and its entry in 'Installed apps' were gone.

Not tested: whether the window looks different on a scaled screen or when it is moved to a screen with another scaling, the export as a project template with the manifest.

**Update 14.12.26 ( version 1.3.0 ):** what the chapters of `Windows-Hello-Demo` brought for every program ( menu bar with a name, `Execute`, `ClosingToken`, .NET 11, version heads ). Built into an empty folder with warnings as errors: 0 warnings, 0 errors. The test program got fifteen checks more; it opens the window without activating it and checks that the window in front is the same before and after. Run on one computer ( Windows 11, .NET 11, German number format, work area 1536 x 816 ):

|What it checks and why|1.3.0|
|-|-|
|the window does not take the focus from the user: a test must not disturb him|same window in front before and after|
|the menu bar has a name: a screen reader can say what it is|'Main menu'|
|`Execute` disables the other menus while it runs, 'File' stays usable, and frees them afterwards: no second start, but Quit works|yes, yes, yes|
|an action starts another one with `Execute`: the menus stay locked until the outer one ends|locked after the inner one, free after the outer one|
|`Execute` shows an error and frees the menus afterwards: the program goes on|'Error: Testfehler 1', yes|
|counter check: with `lockMenus: false` the menus stay usable|yes|
|counter check: a cancellation before closing is an error and is shown|'Error: Testfehler 2'|
|`ClosingToken` is open before closing and cancelled after it, a cancellation then shows nothing|yes, yes, nothing shown|

The values measured since 1.1.2 stay the same ( window 816 high, output 738 of 778, menu 1186 of 1186, `ArrayToString` `[ 1,5; 2,5 ]`, 4000 outputs 169 ms ). To be sure the checks can fail, two broken copies were built: one where the menus are not disabled, one where closing does not cancel the token. The test found each of them with exactly the one check that belongs to it.

A third broken copy frees the menus at the end of every action, without counting: the test found it with the check of an action inside an action.
