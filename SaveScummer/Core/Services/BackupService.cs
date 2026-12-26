using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using NHotkey;
using NHotkey.Wpf;
using SaveScummer.Core.Abstractions;

namespace SaveScummer.Core.Services
{
    public class BackupService : INotificationHandler<SettingsChangedMessage>, INotificationHandler<ChangeMonitorStatus>
    {
        private const string TimestampFormat = "yyyy-MM-dd-HH-mm-ss";

        private readonly ISettingsService settingsService;
        private readonly ITimeService timeProvider;
        private readonly IMediator mediator;

        private BackupSettings settings;

        public BackupService(
            ISettingsService settingsService,
            ITimeService timeProvider,
            IMediator mediator,
            BackupSettings settings)
        {
            this.settingsService = settingsService;
            this.timeProvider = timeProvider;
            this.mediator = mediator;
            this.settings = settings;
            StartMonitor(settings);
        }

        public Task Handle(SettingsChangedMessage notification, CancellationToken cancellationToken)
        {
            settings = notification.Settings;
            StartMonitor(settings);
            return Task.CompletedTask;
        }

        public Task Handle(ChangeMonitorStatus notification, CancellationToken cancellationToken)
        {
            if (notification.IsEnabled)
            {
                StartMonitor(settings);
            }
            else
            {
                StopMonitor();
            }
            return Task.CompletedTask;
        }

        private void Restore(object? sender, HotkeyEventArgs e)
        {
            Task.Run(() =>
            {
                try
                {
                    var current = settings;
                    if (current.SourceKind == BackupSourceKind.File)
                    {
                        RestoreFile(current);
                    }
                }
                catch (Exception ex)
                {
                    mediator.Publish(new NotifyError { Error = $"Failure during restore. Error: {ex.Message}" }).Wait();
                }
            });
        }

        private void Backup(object? sender, HotkeyEventArgs e)
        {
            Task.Run(() =>
            {
                try
                {
                    var timestamp = timeProvider.Now.ToString(TimestampFormat);
                    var current = settings;

                    if (current.SourceKind == BackupSourceKind.File)
                    {
                        CopyFile(current, timestamp);
                    }
                    else
                    {
                        var dir = new DirectoryInfo(current.SourcePath);

                        if (!dir.Exists)
                        {
                            return;
                        }

                        var copyName = $"{dir.Name}_{timestamp}";

                        CopyDirectory(current.SourcePath, Path.Combine(current.DestinationPath, copyName));
                    }
                }
                catch (Exception ex)
                {
                    mediator.Publish(new NotifyError { Error = $"Failure during backup. Error: {ex.Message}" }).Wait();
                }
            });
        }

        private void StartMonitor(BackupSettings settings)
        {
            if (settingsService.Validate(settings))
            {
                HotkeyManager.Current.AddOrReplace(
                    "Backup",
                    settings.BackupHotKey!.Key,
                    settings.BackupHotKey!.ModifierKeys,
                    Backup);
                HotkeyManager.Current.AddOrReplace(
                    "Restore",
                    settings.RestoreHotKey!.Key,
                    settings.RestoreHotKey!.ModifierKeys,
                    Restore);
                mediator.Publish(new MonitorStatusChanged { IsEnabled = true }).Wait();
            }
            else
            {
                mediator.Publish(new MonitorStatusChanged { IsEnabled = false }).Wait();
            }
        }

        private void StopMonitor()
        {
            HotkeyManager.Current.Remove("Backup");
            HotkeyManager.Current.Remove("Restore");
            mediator.Publish(new MonitorStatusChanged { IsEnabled = false }).Wait();
        }

        private static void CopyFile(BackupSettings settings, string timestamp)
        {
            if (!File.Exists(settings.SourcePath))
            {
                return;
            }

            var copyName = $"{Path.GetFileNameWithoutExtension(settings.SourcePath)}_{timestamp}{Path.GetExtension(settings.SourcePath)}";
            File.Copy(
                settings.SourcePath,
                Path.Combine(settings.DestinationPath, copyName),
                true);
        }

        private static void CopyDirectory(string sourceDir, string destinationDir)
        {
            var dir = new DirectoryInfo(sourceDir);

            var dirs = dir.GetDirectories();

            Directory.CreateDirectory(destinationDir);

            foreach (FileInfo file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                file.CopyTo(targetFilePath);
            }

            foreach (DirectoryInfo subDir in dirs)
            {
                string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                CopyDirectory(subDir.FullName, newDestinationDir);
            }
        }

        private static void RestoreFile(BackupSettings settings)
        {
            var sourceName = Path.GetFileNameWithoutExtension(settings.SourcePath);
            var extension = Path.GetExtension(settings.SourcePath);
            var prefix = $"{sourceName}_";

            var latest = Directory.EnumerateFiles(settings.DestinationPath)
                .Where(candicate => extension.Equals(Path.GetExtension(candicate), StringComparison.OrdinalIgnoreCase))
                .Select(candidate => new { Path = candidate, FileName = Path.GetFileNameWithoutExtension(candidate) })
                .Where(candidate => candidate.FileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .Select(candidate => new { candidate.Path, Timestamp = candidate.FileName.Substring(prefix.Length) })
                .Where(candidate => DateTime.TryParseExact(candidate.Timestamp, TimestampFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                .Select(candidate => new { candidate.Path, Timestamp = DateTime.ParseExact(candidate.Timestamp, TimestampFormat, CultureInfo.InvariantCulture) })
                .OrderByDescending(candidate => candidate.Timestamp)
                .FirstOrDefault();

            if (latest != null)
            {
                File.Copy(latest.Path, settings.SourcePath, true);
            }
        }
    }
}