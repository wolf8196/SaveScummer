using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MahApps.Metro.Controls;
using MediatR;
using MvvmDialogs;
using MvvmDialogs.FrameworkDialogs.FolderBrowser;
using MvvmDialogs.FrameworkDialogs.OpenFile;
using SaveScummer.Core;
using SaveScummer.Core.Abstractions;

namespace SaveScummer.ViewModels
{
    public partial class MainViewModel : ObservableObject,
        INotificationHandler<MonitorStatusChanged>,
        INotificationHandler<NotifyError>
    {
        private readonly IDialogService dialogService;
        private readonly ISettingsService settingsService;
        private readonly IDispatcher dispatcher;
        private readonly IMediator mediator;

        [ObservableProperty]
        private IReadOnlyList<BackupSourceKind> _sourceKinds = [BackupSourceKind.File, BackupSourceKind.Folder];

        [ObservableProperty]
        private BackupSourceKind _selectedSourceKind = BackupSourceKind.File;

        [ObservableProperty]
        private string sourcePath = string.Empty;

        [ObservableProperty]
        private string destinationPath = string.Empty;

        [ObservableProperty]
        private HotKey? backupHotKey;

        [ObservableProperty]
        private HotKey? restoreHotKey;

        [ObservableProperty]
        private bool isMonitoring = false;

        [ObservableProperty]
        private string status = string.Empty;

        [ObservableProperty]
        private bool isError = false;

        public MainViewModel(
            IDialogService dialogService,
            ISettingsService settingsService,
            IDispatcher dispatcher,
            IMediator mediator,
            BackupSettings settings)
        {
            this.dialogService = dialogService;
            this.settingsService = settingsService;
            this.dispatcher = dispatcher;
            this.mediator = mediator;
            SourcePath = settings.SourcePath;
            DestinationPath = settings.DestinationPath;
            BackupHotKey = settings.BackupHotKey;
            RestoreHotKey = settings.RestoreHotKey;
        }

        [RelayCommand]
        private void SelectedSourceKindChanged()
        {
            SourcePath = string.Empty;
        }

        [RelayCommand]
        private void BrowseSource()
        {
            if (SelectedSourceKind == BackupSourceKind.File)
            {
                var settings = new OpenFileDialogSettings
                {
                    CheckFileExists = true,
                    DereferenceLinks = true,
                    AddExtension = true,
                    InitialDirectory = string.IsNullOrEmpty(SourcePath)
                        ? string.Empty
                        : new FileInfo(SourcePath).Directory?.FullName ?? string.Empty,
                    Multiselect = false,
                    CheckPathExists = true,
                };

                var result = dialogService.ShowOpenFileDialog(this, settings);

                if (result == true)
                {
                    SourcePath = settings.FileName;
                }
            }
            else if (SelectedSourceKind == BackupSourceKind.Folder)
            {
                var settings = new FolderBrowserDialogSettings
                {
                    ShowNewFolderButton = true,
                };

                var result = dialogService.ShowFolderBrowserDialog(this, settings);

                if (result == true)
                {
                    SourcePath = settings.SelectedPath;
                }
            }
        }

        [RelayCommand]
        private void BrowseDestination()
        {
            var settings = new FolderBrowserDialogSettings
            {
                ShowNewFolderButton = true,
            };

            var result = dialogService.ShowFolderBrowserDialog(this, settings);

            if (result == true)
            {
                DestinationPath = settings.SelectedPath;
            }
        }

        [RelayCommand]
        private void Save()
        {
            try
            {
                var settings = new BackupSettings
                {
                    SourceKind = SelectedSourceKind,
                    SourcePath = SourcePath,
                    DestinationPath = DestinationPath,
                    BackupHotKey = BackupHotKey,
                    RestoreHotKey = RestoreHotKey
                };

                if (settingsService.Validate(settings))
                {
                    settingsService.Save(settings);
                }
                else
                {
                    Status = "Invalid settings. Please check your input.";
                    IsError = true;
                    return;
                }


                Status = "Settings saved successfully.";
                IsError = false;
            }
            catch (Exception ex)
            {
                Status = $"Failed to save settings. {ex.Message}";
                IsError = true;
            }
        }

        [RelayCommand]
        private void ToggleMonitoring()
        {
            mediator.Publish(new ChangeMonitorStatus { IsEnabled = IsMonitoring });
        }

        public Task Handle(MonitorStatusChanged notification, CancellationToken cancellationToken)
        {
            dispatcher.Invoke(() =>
            {
                IsMonitoring = notification.IsEnabled;
            });
            return Task.CompletedTask;
        }

        public Task Handle(NotifyError notification, CancellationToken cancellationToken)
        {
            dispatcher.Invoke(() =>
            {
                Status = notification.Error;
                IsError = true;
            });
            return Task.CompletedTask;
        }
    }
}