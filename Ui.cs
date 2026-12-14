using System.Globalization;

// Capture the Windows UI language once for both the form and its worker.
internal static class Ui
{
    internal static readonly bool Russian =
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ru";

    internal static readonly string NoSlot = Russian
        ? "Проводник не выделил запись для этой папки."
        : "File Explorer could not create a view entry for this folder.";
    internal static readonly string Unknown = Russian
        ? "Неизвестный формат "
        : "Unknown format for ";
    internal static readonly string Unavailable = Russian
        ? "Папка недоступна."
        : "The folder is unavailable.";
    internal static readonly string Select = Russian
        ? "Выберите хотя бы один параметр."
        : "Choose at least one setting.";
    internal static readonly string Unverified = Russian
        ? "Не удалось подтвердить путь в кэше Проводника. Изменения не внесены."
        : "Could not verify the path in the File Explorer cache. No changes were made.";
    internal static readonly string Already = Russian
        ? "Утилита уже открыта."
        : "Folder View Mode is already running.";
    internal static readonly string Heading = Russian
        ? "Вид папок в Проводнике"
        : "Folder views in File Explorer";
    internal static readonly string Hint = Russian
        ? "Перетащите папку или диск в окно либо укажите путь."
        : "Drop a folder or drive here, or enter its path.";
    internal static readonly string Browse = Russian
        ? "Обзор…"
        : "Browse…";
    internal static readonly string Choose = Russian
        ? "Выберите папку или диск"
        : "Select a folder or drive";
    internal static readonly string Recursive = Russian
        ? "Включая подпапки на всех уровнях"
        : "Include all subfolders";
    internal static readonly string Columns = Russian
        ? "Имя|Дата изменения|Дата создания|Размер|Тип элемента|Расширение файла|Дата доступа|Путь к папке|Продолжительность|Дата съёмки|Размеры изображения|Оценка"
        : "Name|Date modified|Date created|Size|Item type|File extension|Date accessed|Folder path|Length|Date taken|Dimensions|Rating";
    internal static readonly string Directions = Russian
        ? "По возрастанию|По убыванию"
        : "Ascending|Descending";
    internal static readonly string View = Russian
        ? "Вид"
        : "View";
    internal static readonly string Modes = Russian
        ? "Не менять|Таблица|Список|Мелкие значки|Обычные значки|Крупные значки|Огромные значки|Плитка|Содержимое"
        : "Keep current|Details|List|Small icons|Medium icons|Large icons|Extra large icons|Tiles|Content";
    internal static readonly string Sort = Russian
        ? "Сортировка"
        : "Sort by";
    internal static readonly string Keep = Russian
        ? "Не менять|"
        : "Keep current|";
    internal static readonly string Group = Russian
        ? "Группировка"
        : "Group by";
    internal static readonly string Grouping = Russian
        ? "Не менять|Без группировки|"
        : "Keep current|No grouping|";
    internal static readonly string Warning = Russian
        ? "Перед применением закройте вкладки этой папки и её подпапок.\nОткрытые окна могут перезаписать выбранные настройки."
        : "Close File Explorer tabs for this folder and its subfolders first.\nOpen tabs can overwrite your changes.";
    internal static readonly string Undo = Russian
        ? "Отменить последнее применение"
        : "Undo last change";
    internal static readonly string Apply = Russian
        ? "Применить"
        : "Apply";
    internal static readonly string Drop = Russian
        ? "Перетащите одну папку или диск."
        : "Drop one folder or drive at a time.";
    internal static readonly string FullPath = Russian
        ? "Укажите полный путь к папке или диску."
        : "Enter the full path to a folder or drive.";
    internal static readonly string RestorePrompt = Russian
        ? "Восстановить параметры из последней копии?"
        : "Restore settings from the last backup?";
    internal static readonly string TreePrompt = Russian
        ? "Применить настройки к папке и всем её подпапкам?"
        : "Apply these settings to this folder and all its subfolders?";
    internal static readonly string FolderPrompt = Russian
        ? "Применить настройки только к этой папке?"
        : "Apply these settings to this folder only?";
    internal static readonly string RestoreNote = Russian
        ? "Будут восстановлены только сохранённые значения, которые с тех пор не менялись."
        : "Only settings that still match the last applied values will be restored.";
    internal static readonly string Overwrite = Russian
        ? "При применении предыдущая копия для отмены будет заменена."
        : "This will replace the previous undo backup.";
    internal static readonly string Progress = Russian
        ? "Обработка настроек Проводника…"
        : "Updating File Explorer settings…";
    internal static readonly string Failed = Russian
        ? "Операция не завершена."
        : "The operation could not be completed.";
    internal static readonly string Done = Russian
        ? "Готово. Записей папок: {0}. {1}"
        : "Done. Folder entries updated: {0}. {1}";
    internal static readonly string Inherited = Russian
        ? "Включено наследование для подпапок."
        : "Subfolders inherit these settings.";
    internal static readonly string Single = Russian
        ? "Подпапки не менялись."
        : "Subfolders were left unchanged.";
    internal static readonly string Restored = Russian
        ? "Восстановлено параметров: {0}. Пропущено: {1}."
        : "Settings restored: {0}. Skipped: {1}.";
}
