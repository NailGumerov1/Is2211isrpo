using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using KR_December_Gumerov.models;
using KR_December_Gumerov.Pages.student;

namespace KR_December_Gumerov.Pages
{
    /// <summary>
    /// Логика взаимодействия для MenuPage.xaml
    /// </summary>
    public partial class MenuPage : Page
    {
        public MenuPage()
        {
            InitializeComponent();
            
        }

        private void BtProfileStudent_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new StudentPageProfile());   
        }

        private void BtBackStudent_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
