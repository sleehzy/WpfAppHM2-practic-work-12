using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Данные отправлены (имитация).", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
           
            var textBoxes = FindVisualChildren<TextBox>(this);
            foreach (var tb in textBoxes)
                tb.Text = "";

            
            var radioButtons = FindVisualChildren<RadioButton>(this);
            foreach (var rb in radioButtons)
            {
                
                if (rb.Name == "") 
                {
                    if (rb.IsEnabled)
                        rb.IsChecked = false;
                }
            }
            
            ResetDefaultSelections();
        }

        
        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T t)
                        yield return t;

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                        yield return childOfChild;
                }
            }
        }

        
        private void ResetDefaultSelections()
        {
            
            var maleRadio = FindRadioButtonByContent("Мужской");
            if (maleRadio != null) maleRadio.IsChecked = true;

            
            var csharpRadio = FindRadioButtonByContent("C#");
            if (csharpRadio != null) csharpRadio.IsChecked = true;

            
            var sometimesRadio = FindRadioButtonByContent("Иногда");
            if (sometimesRadio != null) sometimesRadio.IsChecked = true;

            
            var yesSecretRadio = FindRadioButtonByContent("Да", "SecretQuestion");
            if (yesSecretRadio != null) yesSecretRadio.IsChecked = true;
        }

        private RadioButton FindRadioButtonByContent(string content, string groupName = null)
        {
            var radios = FindVisualChildren<RadioButton>(this);
            foreach (var rb in radios)
            {
                if (rb.Content.ToString() == content)
                {
                    if (groupName == null || rb.GroupName == groupName)
                        return rb;
                }
            }
            return null;
        }
    }
}
