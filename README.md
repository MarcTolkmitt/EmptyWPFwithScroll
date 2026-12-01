# EmptyWPFwithScroll
Every time i started a new project i needed to do this for the base program in windows. Finally here it is - my copy&paste template for a new WPF-project with a 'Display' as console output.  
With Java i did happen to use the Apache Server and he closed everything even the console output. So i started to have such outputs in my Java FXML programs.  
As i am fond of C# and only use this anymore i dearly needed that for C#.  

Make it to a project template under 'Project -> export template'. There you take the whole project and add a few words for your convenience. Visual Studio will add it to your local templates and you can start to use it.

## State 01.12.2026 ( version 1.1.3 )

- **Window:** menu 'File -> Quit' and below it the output. The output fills the window, the menu follows its width, and at the start the window is not higher than the work area of the screen.
- **`Display( text )`** appends a line and scrolls to the end. It may be called from a worker thread: the line is then written by the user interface a little later. An empty text or null writes no line.
- **`ArrayToString( data, textWrap )`** turns a ragged array into text, the values are separated by `; ` because a comma is already the decimal sign in some languages. 'textWrap: true' gives one line per row.
- **Versions:** 'MainWindow' 1.1.3 and 'App' 0.1, both shown at the start. The program name in this line comes from the assembly, so a copy shows its own name.
- **Requirements:** .NET 10 ( `net10.0-windows` ), no packages.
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
