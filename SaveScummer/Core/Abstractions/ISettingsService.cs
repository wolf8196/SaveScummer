namespace SaveScummer.Core.Abstractions
{
    public interface ISettingsService
    {
        BackupSettings Load();
        void Save(BackupSettings settings);
        bool Validate(BackupSettings settings);
    }
}