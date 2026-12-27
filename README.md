# SaveScummer

Small and simple app for save scumming.
Creates backups of selected file or folder and restores the last one via configured hotkeys.

<!-- screenshot: replace with an image of the window, e.g. docs/screenshot.png -->
![Screenshot](screenshot.png)

## Use

1. Choose a source (a file or a folder) and a destination folder.
2. Set a backup shortcut and a restore shortcut.
3. Click **Save**. Monitoring for hotkey presses turns on when the settings are valid. You can turn it off with the switch.
4. Press the backup shortcut to copy the save. Each copy is named with a timestamp (e.g `save_2026-12-27-18-30-00.dat`)
5. Press the restore shortcut to copy the newest file backup back over the original file.

Settings are stored in `settings.json` next to the app exe.