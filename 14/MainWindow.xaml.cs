using _14.Classes;
using _14.Windows;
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

namespace _14
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static MainWindow init;
        public List<Passport> Passports = new List<Passport>();

        public MainWindow()
        {
            InitializeComponent();
            init = this;
        }

        public void LoadPassport()
        {
            lv_passport.Items.Clear();

            foreach (Passport Passport in Passports)
                lv_passport.Items.Add(Passport);
        }

        private void Add(object sender, RoutedEventArgs e) =>
            new Add(null).ShowDialog();

        private void Update(object sender, RoutedEventArgs e)
        {
            if (lv_passport.SelectedIndex > -1)
                new Add(lv_passport.SelectedItem as Passport).ShowDialog();
            else
                MessageBox.Show("Выберите элемент для изменения");
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            if (lv_passport.SelectedIndex > -1)
            {
                Passports.Remove(lv_passport.SelectedItem as Passport);
                LoadPassport();
            }
            else
                MessageBox.Show("Выберите элемент для удаления");
        }
    }
}