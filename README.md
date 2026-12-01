# EmptyWPFwithScroll
Every time i started a new project i needed to do this for the base program in windows. Finally here it is - my copy&paste template for a new WPF-project with a 'Display' as console output.  
With Java i did happen to use the Apache Server and he closed everything even the console output. So i started to have such outputs in my Java FXML programs.  
As i am fond of C# and only use this anymore i dearly needed that for C#.  

Make it to a project template under 'Project -> export template'. There you take the whole project and add a few words for your convenience. Visual Studio will add it to your local templates and you can start to use it.





## Appendix

**Update 01.12.26 (version 1.1.3):** the license is Apache 2.0 (file `LICENSE`); the output fills the window, the menu follows its width, the window fits the screen, `Display` may be called from a worker thread, `ArrayToString` separates with `; `; target framework is now `net10.0-windows`, the program shows its version and the one of the class `App` at the start, and `Window_Closing` is connected only once (in the XAML).
