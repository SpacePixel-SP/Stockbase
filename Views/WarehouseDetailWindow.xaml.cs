using System.Windows;
using System.Windows.Input;
using Wpf.Ui.Controls;

namespace Stockbase.Views
{
    public partial class WarehouseDetailWindow : FluentWindow
    {
        public WarehouseDetailWindow()
        {
            InitializeComponent();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove(); // Ermöglicht das Verschieben des rahmenlosen Fensters
            }
        }

        private void CloseWindow_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}