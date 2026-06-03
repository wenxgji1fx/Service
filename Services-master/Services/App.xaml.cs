using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Services;

namespace WpfApp1
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Создаём коллекцию сервисов.
            // В ней регистрируются зависимости приложения.
            var services = new ServiceCollection();

            // DialogService — Singleton.
            // Сервис диалоговых окон не хранит состояние пользователя,
            // поэтому один экземпляр используется всё время работы приложения.
            services.AddSingleton<IDialogService, DialogService>();

            // ViewModel — Transient.
            // Новый экземпляр ViewModel создаётся при каждом запросе из контейнера.
            services.AddTransient<ViewModel>();

            // MainWindow — Singleton.
            // Главное окно создаётся один раз, DataContext назначается через DI.
            services.AddSingleton<MainWindow>(serviceProvider =>
            {
                var window = new MainWindow();
                window.DataContext = serviceProvider.GetRequiredService<ViewModel>();
                return window;
            });

            var serviceProvider = services.BuildServiceProvider();

            var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}