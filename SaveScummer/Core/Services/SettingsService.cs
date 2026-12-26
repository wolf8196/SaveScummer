using System.IO;
using MediatR;
using Newtonsoft.Json;
using SaveScummer.Core.Abstractions;

namespace SaveScummer.Core.Services
{
    public class SettingsService : ISettingsService
    {
        public const string SettingsFileName = "settings.json";

        private static readonly JsonSerializerSettings JsonSettings = new()
        {
            Formatting = Formatting.Indented
        };
        private readonly IMediator mediator;

        public SettingsService(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public void Save(BackupSettings settings)
        {
            var json = JsonConvert.SerializeObject(settings, JsonSettings);
            File.WriteAllText(SettingsFileName, json);
            mediator.Publish(new SettingsChangedMessage { Settings = settings }).Wait();
        }

        public BackupSettings Load()
        {
            if (!File.Exists(SettingsFileName))
            {
                return new BackupSettings();
            }

            return JsonConvert.DeserializeObject<BackupSettings>(File.ReadAllText(SettingsFileName));
        }

        public bool Validate(BackupSettings settings)
        {
            return settings.SourceKind != BackupSourceKind.Undefined
                && !string.IsNullOrEmpty(settings.SourcePath)
                && !string.IsNullOrEmpty(settings.DestinationPath)
                && settings.BackupHotKey != null
                && settings.RestoreHotKey != null;
        }
    }
}