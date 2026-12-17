# Folder View Mode

English · [Русский](README.ru.md)

Set the view, sort order and grouping for a folder or an entire drive in Windows File Explorer. Apply the same settings to all subfolders without opening them one by one.

**[Download FolderViewMode.exe](https://github.com/Adollo-Labs/folder-view-mode/releases/latest/download/FolderViewMode.exe)** · [All releases](https://github.com/Adollo-Labs/folder-view-mode/releases)

<img src="docs/view-en.png" width="622" alt="Folder View Mode set to show large icons in D:\Photos and its subfolders, newest files first, with grouping off">

## Quick start

Run the portable EXE as a regular user on 64-bit Windows with .NET Framework 4.8. The app uses Russian when the Windows display language is Russian and English otherwise.

1. Drop a folder or drive into the window, click **Browse**, or paste a full path. You can also pass the path as the first command-line argument.
2. Select **Include all subfolders** to apply your settings throughout the folder tree.
3. Choose a view, sort order and grouping. Use **Keep current** for any setting you want to leave alone.
4. Close File Explorer tabs showing the affected folders so they cannot overwrite your changes. Click **Apply**, check the path and confirm. Reopen the folder to see the result.

To turn off grouping everywhere under Downloads while preserving each folder’s layout, select **Keep current** for both **View** and **Sort by**, then choose **No grouping**.

## Undo and privacy

**Undo last change** restores saved values that still match the last operation. Each application replaces the previous backup. The backup contains folder paths and view settings and stays on your computer at `%LOCALAPPDATA%\FolderView\last.xml`. This path is shared with version 1.0. Undo skips entries created later, including folders first opened after the change.

## How it works

Folder View Mode uses `SHGetViewStatePropertyBag` to identify the selected folder. It maps cached `BagMRU` entries to paths, updates matching views in `Bags` and sets `Inherit` defaults for subfolders without a saved view. The count shows unique folder paths updated. New subfolders can inherit the settings even after the app exits.

For network folders, use the same path you use in File Explorer. A mapped drive and a UNC path such as `\\server\share` can have separate views. Version 1.1.1 checks both local and roaming view caches and tracks them separately for undo. Earlier backups are still supported.

Changes affect the current user’s File Explorer settings in `HKCU`. The app leaves your files, `desktop.ini` and global templates alone. Windows may evict cached entries or reset them during updates. Libraries, special folders, network shares and alternate paths can use separate settings.

## Build and license

Run `build.cmd` from the source directory on Windows x64 with .NET Framework 4.8 to build `FolderViewMode.exe`. No additional packages are required.

[MIT License](LICENSE) © 2026 Adollo-Labs
