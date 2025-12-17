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

namespace KR_December_Gumerov.Pages.student
{
    /// <summary>
    /// Логика взаимодействия для UshebInfo.xaml
    /// </summary>
    public partial class UshebInfo : Page
    {
        public UshebInfo()
        {
            InitializeComponent();
            {
                DGStudent.ItemsSource = App.DB.Students.Where(x => x.Users.id == App.LogedUser.id).ToList();


            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
    