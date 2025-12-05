using System.Windows;
using MosaicSystem.Core;
using MosaicSystem.Pages;
using MosaicSystem.Services;
using MosaicSystem.Auth;

namespace MosaicSystem
{
    public partial class MainWindow : Window
    {
        public DatabaseService DatabaseService { get; private set; }
        public NotificationService NotificationService { get; private set; }

        private readonly ProductionCalculator _productionCalculator;
        private readonly UserSession _currentUser;

        public MainWindow(UserSession user)
        {
            InitializeComponent();
            _currentUser = user;

            var connectionString = "Server=ADCLG1;Database=Назимов Н.А.;Trusted_Connection=True;TrustServerCertificate=True;";
            DatabaseService = new DatabaseService(connectionString);
            _productionCalculator = new ProductionCalculator(connectionString);
            NotificationService = new NotificationService(DatabaseService);

            ContentFrame.Navigate(new HomePage());

            if (_currentUser.Role == UserRole.Analit)
            {
                EmployeesNavButton.IsEnabled = false;
                EmployeesNavButton.Visibility = Visibility.Collapsed;
            }
        }

        private void OnProductsNavClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new ProductsPage(DatabaseService));
        }

        private void OnMaterialsNavClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new MaterialsPage(DatabaseService));
        }

        private void OnProductionNavClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new ProductionPage(DatabaseService));
        }

        private void OnEmployeesNavClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new EmployeesPage(DatabaseService));
        }

        private void OnPartnersNavClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new PartnersPage(DatabaseService));
        }

        private void OnReportsNavClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new ReportsPage(DatabaseService));
        }

        private void OnCalculatorNavClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new CalculatorPage(_productionCalculator));
        }
    }
}