/* ====================================================================
   Copyright 2024-2026 Marc Tolkmitt

   Licensed under the Apache License, Version 2.0 (the "License");
   you may not use this file except in compliance with the License.
   You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.
==================================================================== */


// Ignore Spelling: Fwith

using System.Windows;
using System.Windows.Controls;

namespace EmptyWPFwithScroll
{
    /// <summary>
    /// interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// created on: 22.01.24
        /// last edit: 14.12.26
        /// </summary>
        Version version = new Version( "1.2.0" );
        /// <summary>
        /// cancelled when the window closes: work in the background asks it and stops ( Update 14.12.26 )
        /// </summary>
        readonly CancellationTokenSource closing = new CancellationTokenSource( );
        /// <summary>
        /// for work in the background: it is cancelled when the window closes
        /// </summary>
        public CancellationToken ClosingToken => closing.Token;
        /// <summary>
        /// standard constructor
        /// </summary>
        public MainWindow( )
        {
            InitializeComponent();
            Height = Math.Min( Height, SystemParameters.WorkArea.Height );

            Display( "Init ... ok" );
            Display( $"{GetType( ).Assembly.GetName( ).Name} {version}, App {App.version}" );

        }   // end: public MainWindow

        /// <summary>
        /// handler function -> Window_Closing
        /// </summary>
        /// <param name="sender">triggering UI-element</param>
        /// <param name="e">send parameter from it</param>
        private void Window_Closing( object sender, System.ComponentModel.CancelEventArgs e )
        {
            closing.Cancel( );

        }   // end: private void Window_Closing

        /// <summary>
        /// handler function -> MenuItem
        /// used for exit routines
        /// </summary>
        /// <param name="sender">triggering UI-element</param>
        /// <param name="e">send parameter from it</param>
        private void MenuQuit_Click( object sender, RoutedEventArgs e )
        {
            this.Close();

        }   // end: MenuQuit_Click

        /// <summary>
        /// one place for all errors of an action: the error is shown, the program goes on.
        /// While the action runs, the menus except 'File' are disabled, so a second click cannot start it twice.
        /// Example: await Execute( ( ) => Task.Run( ( ) => Work( ClosingToken ) ) );
        /// </summary>
        /// <param name="action">the work of a menu item</param>
        /// <param name="lockMenus">false: the menus stay usable</param>
        public async Task Execute( Func<Task> action, bool lockMenus = true )
        {
            if ( lockMenus )
                LockMenus( true );
            try
            {
                await action( );
            }
            catch ( OperationCanceledException ) when ( closing.IsCancellationRequested )
            {   // the window closes: nothing to show
            }   // end: the window closes
            catch ( Exception error )
            {   // show it, the program goes on
                Display( "Error: " + error.Message );
            }   // end: show it, the program goes on
            finally
            {
                if ( lockMenus )
                    LockMenus( false );
            }

        }   // end: Execute

        /// <summary>
        /// how many actions keep the menus locked ( an action may start another one )
        /// </summary>
        int menuLocks = 0;

        /// <summary>
        /// disables or enables every menu of the menu bar except 'File' ( Quit stays usable );
        /// the menus are free again only when the last action has ended
        /// </summary>
        /// <param name="locked">true: one more action locks, false: one action less</param>
        private void LockMenus( bool locked )
        {
            menuLocks += locked ? 1 : -1;
            foreach ( object item in mainMenu.Items )
                if ( item is MenuItem menu && menu != menuFile )
                    menu.IsEnabled = menuLocks == 0;

        }   // end: LockMenus

        // ---------------------------------------------     helper functions

        /// <summary>
        /// helper function, writing array data into a string
        /// </summary>
        /// <param name="data">2d ragged array </param>
        /// <param name="textWrap">true: one line per row</param>
        /// <returns>the data as string</returns>
        public string ArrayToString( double[][] data, bool textWrap = false )
        {
            string text = "";

            foreach ( double[] dat in data )
            {
                text += $" [ {string.Join( "; ", dat )} ] ";
                if ( textWrap )
                    text += "\n";

            }
            text += "\n";
            return ( text );

        }   // end: ArrayToString

        /// <summary>
        /// helper function to write the text into the main window
        /// </summary>
        /// <param name="text">input string</param>
        public void Display( string? text )
        {
            if ( !Dispatcher.CheckAccess( ) )
            {   // called from a worker thread
                Dispatcher.BeginInvoke( ( ) => Display( text ) );
                return;
            }   // end: called from a worker thread
            if ( !string.IsNullOrEmpty( text ) )
                textBlock.Text += text + "\n";
            textScroll.ScrollToBottom();

        }   // end: Display

        /// <summary>
        /// helper function to write the text into the main window
        /// </summary>
        /// <param name="obj">any-object-variant</param>
        private void Display( int obj )
        {
            Display( obj.ToString() );

        }   // end: Display

        // --------------------------------------   


    }   // end: class MainWindow

}   // end: namespace EmptyWPFwithScroll
