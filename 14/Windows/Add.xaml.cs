using _14.Classes;
using _14.Classes.Common;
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
using System.Windows.Shapes;
using System.Xml.Linq;

namespace _14.Windows
{
    /// <summary>
    /// Логика взаимодействия для Add.xaml
    /// </summary>
    public Classes.Passport EditPassports;

    public partial class Add : Window
    {
        public Passport EditPassports;

        public Add(Passport EditPassports)
        {
            InitializeComponent();

            if (EditPassports != null)
            {
                Name.Text = EditPassports.Name;
                FirstName.Text = EditPassports.FirstName;
                LastName.Text = EditPassports.LastName;
                Issued.Text = EditPassports.Issued;
                DateOfIssued.Text = EditPassports.DateOfIssued;
                DepartmentCode.Text = EditPassports.DepartmentCode;
                SeriesAndNumber.Text = EditPassports.SeriesAndNumber;
                DateOfBirth.Text = EditPassports.DateOfBirth;
                PlaceOfBirth.Text = EditPassports.PlaceOfBirth;

                this.EditPassports = EditPassports;
                BthAdd.Content = "Изменить";
            }
        }

        private void AddPassport(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Name.Text) || !CheckRegex.Match("^[а-яА-я]*$", Name.Text))
            {
                MessageBox.Show("Не правильно указано имя пользователя");
                return;
            }

            if (string.IsNullOrEmpty(FirstName.Text) || !CheckRegex.Match("^[а-яА-я]*$", FirstName.Text))
            {
                MessageBox.Show("Не правильно указано фамилия пользователя");
                return;
            }

            if (string.IsNullOrEmpty(LastName.Text) || !CheckRegex.Match("^[а-яА-я]*$", LastName.Text))
            {
                MessageBox.Show("Не правильно указано отчество пользователя");
                return;
            }

            if (EditPassports == null)
            {
                EditPassports = new Passport();
                MainWindow.init.Passports.Add(EditPassports);
            }

            EditPassports.Name = Name.Text;
            EditPassports.FirstName = FirstName.Text;
            EditPassports.LastName = LastName.Text;
            EditPassports.Issued = Issued.Text;
            EditPassports.DateOfIssued = DateOfIssued.Text;
            EditPassports.DepartmentCode = DepartmentCode.Text;
            EditPassports.SeriesAndNumber = SeriesAndNumber.Text;
            EditPassports.DateOfBirth = DateOfBirth.Text;
            EditPassports.PlaceOfBirth = PlaceOfBirth.Text;

            MainWindow.init.LoadPassport();
            this.Close();
        }
    }
}
