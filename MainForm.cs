using System.Text.Json;

namespace MyFormOption
{
    public partial class MainForm : Form
    {
        // Шлях до файлу налаштувань
        private readonly string _settingsPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

        private bool isDarkMode = false;

        public MainForm()
        {
            InitializeComponent();

            //Завантажити тему з файлу при запуску
            LoadThemeFromSettings();
        }

        private void LoadThemeFromSettings() //Читання теми з appsettings.json
        {
            try
            {
                if (!File.Exists(_settingsPath))
                {
                    //Файл не знайдено, потрібно зберегти дефолтне значення "light"
                    SaveThemeToSettings("light");
                    return;
                }

                string json = File.ReadAllText(_settingsPath);
                using JsonDocument doc = JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("theme", out JsonElement themeElement))
                {
                    string? theme = themeElement.GetString();
                    isDarkMode = theme?.ToLower() == "dark";
                    ApplyTheme();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка читання налаштувань: {ex.Message}",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SaveThemeToSettings(string theme) //Запис теми у appsettings.json
        {
            try
            {
                var settings = new { theme };
                string json = JsonSerializer.Serialize(settings,
                    new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(_settingsPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка збереження налаштувань: {ex.Message}",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ApplyTheme() //Застосування теми до форми
        {
            if (isDarkMode)
            {
                BackColor = Color.FromArgb(26, 26, 26);
                btnChangeStyles.BackColor = Color.Gray;
                btnChangeStyles.ForeColor = Color.White;
            }
            else
            {
                BackColor = SystemColors.Control;
                btnChangeStyles.BackColor = SystemColors.Control;
                btnChangeStyles.ForeColor = Color.Black;
            }
        }

        private void btnChangeStyles_Click(object sender, EventArgs e) //Обробник кнопки
        {
            isDarkMode = !isDarkMode; //Перемикає режим
            ApplyTheme(); //Застосовує тему до елементів форми
            SaveThemeToSettings(isDarkMode ? "dark" : "light"); // Зберігає нове значення у appsettings.json
        }
    }
}
