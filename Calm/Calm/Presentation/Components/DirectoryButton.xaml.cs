using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Windows.Input;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Calm.Presentation.Components
{
    public sealed partial class DirectoryButton : UserControl
    {
        public DirectoryButton()
        {
            InitializeComponent();
        }

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public string IconValue
        {
            get => (string)GetValue(IconValueProperty);
            set => SetValue(IconValueProperty,value);
        }


        public ICommand Command {
            get => (ICommand)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title),
                typeof(string),
                typeof(DirectoryButton),
                new PropertyMetadata(string.Empty));

        public static readonly DependencyProperty IconValueProperty =
            DependencyProperty.Register(
                nameof(IconValue),
                typeof(string),
                typeof(DirectoryButton),
                new PropertyMetadata(string.Empty));



        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.Register(
                nameof(Command),
                typeof(ICommand),
                typeof(DirectoryButton),
                new PropertyMetadata(null)
                );
    }
}
