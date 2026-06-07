using System;
using System.Data;
using System.IO;          // Крок 3: Підключаємо бібліотеку вводу/виводу
using System.Windows.Forms;
using System.Xml.Linq;

namespace XML_2 // назва вашого простору імен
{
    public partial class Form1 : Form
{
    // Шлях до XML-файлу (має лежати ТУТ, всередині класу, але ПОЗА конструктором)
    private string xmlPath = Path.Combine(Application.StartupPath, "data.xml");

    // Це єдиний правильний конструктор вашої форми
    public Form1()
    {
        InitializeComponent();

        // Налаштування ComboBox за замовчуванням
        if (cmbActive.Items.Count > 0) cmbActive.SelectedIndex = 0;
    }

    // Далі йдуть ваші методи кнопок (btnAdd_Click, btnEdit_Click і т.д.)...        // ==========================================
    // Крок 4: Кнопка "Додати"
    // ==========================================
    private void btnAdd_Click(object sender, EventArgs e)
        {
            // Перевіряємо, чи ввів користувач текст
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Будь ласка, введіть ім'я!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Додаємо новий рядок із трьох компонентів у DataGridView
            dataGridView1.Rows.Add(txtName.Text, numAge.Value.ToString(), cmbActive.SelectedItem.ToString());

            ClearInputs(); // Очищуємо поля після додавання
        }

        // ==========================================
        // Крок 5: Кнопка "Редагувати"
        // ==========================================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Перевіряємо, чи вибрано рядок для редагування
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                int index = dataGridView1.CurrentRow.Index;

                // Перезаписуємо дані у вибраному рядку
                dataGridView1.Rows[index].Cells[0].Value = txtName.Text;
                dataGridView1.Rows[index].Cells[1].Value = numAge.Value.ToString();
                dataGridView1.Rows[index].Cells[2].Value = cmbActive.SelectedItem.ToString();

                MessageBox.Show("Дані успішно оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Оберіть рядок у таблиці для редагування.", "Помилка");
            }
        }

        // ==========================================
        // Крок 6: Кнопка "Видалити"
        // ==========================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                // Видаляємо поточний вибраний рядок
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
            }
            else
            {
                MessageBox.Show("Оберіть рядок для видалення.", "Помилка");
            }
        }

        // ==========================================
        // Крок 7: Синхронізація (Клік по клітинці DataGridView)
        // Подія: CellClick або SelectionChanged для DataGridView
        // ==========================================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Перевіряємо, що клікнули по існуючому рядку, а не по заголовку
            if (e.RowIndex >= 0 && !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Підвантажуємо дані з рядка назад у компоненти
                txtName.Text = row.Cells[0].Value?.ToString() ?? "";

                // Конвертуємо значення для NumericUpDown
                if (decimal.TryParse(row.Cells[1].Value?.ToString(), out decimal age))
                    numAge.Value = age;

                // Встановлюємо значення ComboBox
                string activeValue = row.Cells[2].Value?.ToString();
                if (cmbActive.Items.Contains(activeValue))
                    cmbActive.SelectedItem = activeValue;
            }
        }

        // ==========================================
        // Крок 8: Кнопка "Зберегти в XML"
        // ==========================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = new DataSet("Data");
                DataTable dt = new DataTable("User");

                // Створюємо структуру таблиці (3 стовпці)
                dt.Columns.Add("Name");
                dt.Columns.Add("Age");
                dt.Columns.Add("Active");

                // Переносимо дані з DataGridView до DataTable
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        dt.Rows.Add(row.Cells[0].Value, row.Cells[1].Value, row.Cells[2].Value);
                    }
                }

                ds.Tables.Add(dt);

                // Записуємо у файл XML
                ds.WriteXml(xmlPath);
                MessageBox.Show("Дані успішно збережено в XML!", "Збереження", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при збереженні: {ex.Message}", "Помилка");
            }
        }

        // ==========================================
        // Крок 9: Кнопка "Завантажити з XML"
        // ==========================================
        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (!File.Exists(xmlPath))
            {
                MessageBox.Show("XML-файл ще не створено. Спочатку збережіть якісь дані.", "Файл відсутній");
                return;
            }

            try
            {
                DataSet ds = new DataSet();
                ds.ReadXml(xmlPath);

                // Очищаємо таблицю перед завантаженням нових даних
                dataGridView1.Rows.Clear();

                // Читаємо дані з DataTable назад у DataGridView
                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        dataGridView1.Rows.Add(row["Name"], row["Age"], row["Active"]);
                    }
                }
                MessageBox.Show("Дані успішно завантажено з XML!", "Завантаження", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при читанні файлу: {ex.Message}", "Помилка");
            }
        }

        // ==========================================
        // Крок 10: Кнопка "Очистити таблицю"
        // ==========================================
        private void btnClear_Click(object sender, EventArgs e)
        {
            // Очищення всіх рядків таблиці
            dataGridView1.Rows.Clear();
            // Очищення полів введення
            ClearInputs();
        }

        // Допоміжний метод для очищення полів введення
        private void ClearInputs()
        {
            txtName.Clear();
            numAge.Value = numAge.Minimum;
            if (cmbActive.Items.Count > 0) cmbActive.SelectedIndex = 0;
        }
    }
}