using System;
using MahApps.Metro.Controls;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MvvmDialogs;
using SaveScummer.Core;
using SaveScummer.Core.Abstractions;
using SaveScummer.Core.Services;
using SaveScummer.ViewModels;
using SignalApp.Utils.Wpf;

namespace SaveScummer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        private readonly IServiceProvider serviceProvider;

        public MainWindow()
        {
            InitializeComponent();
            var services = new ServiceCollection();
            services.AddSingleton<ISettingsService, SettingsService>();
            services.AddSingleton<ITimeService, TimeService>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<IDispatcher, SynchronizationContextDispatcher>();
            services.AddSingleton<BackupService>();
            services.AddSingleton<MainViewModel>();
            services.AddLogging();
            services.AddMediatR(c =>
            {
                c.Lifetime = ServiceLifetime.Singleton;
                c.AutoRegisterRequestProcessors = false;
                c.RegisterGenericHandlers = false;
                c.TypeEvaluator = static _ => false;
                c.RegisterServicesFromAssembly(typeof(MainWindow).Assembly);
            });
            services.AddSingleton<INotificationHandler<MonitorStatusChanged>>(sp => sp.GetRequiredService<MainViewModel>());
            services.AddSingleton<INotificationHandler<SettingsChangedMessage>>(sp => sp.GetRequiredService<BackupService>());
            services.AddSingleton<INotificationHandler<ChangeMonitorStatus>>(sp => sp.GetRequiredService<BackupService>());
            services.AddSingleton(sp => sp.GetRequiredService<ISettingsService>().Load());
            serviceProvider = services.BuildServiceProvider();
            _ = serviceProvider.GetRequiredService<BackupService>();
            var vm = serviceProvider.GetRequiredService<MainViewModel>();
            DataContext = vm;
        }
    }
}