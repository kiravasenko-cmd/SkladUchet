using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SkladUchet.Data;
using Microsoft.VisualBasic;

namespace SkladUchet.Forms
{
    public partial class KladovshikForm : Form
    {
        private DataTable _table;
        private string _filterField = "tab";

        public KladovshikForm()
        {
            InitializeComponent();
            cbFilterField.Items.AddRange(new object[] { "Табельный номер", "ФИО" });
            cbFilterField.SelectedIndex = 0;
            LoadData();
            ApplyRights();
        }

        /// <summary>Справочники изменяет только администратор.</summary>
        private void ApplyRights()
        {
            if (Session.CanEditReference) return;
            btnAdd.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Text = "Недоступно";
            btnDelete.Text = "Недоступно";
        }

        private bool IsValidFio(string text) => text.All(c => char.IsLetter(c) || c == ' ' || c == '-');

        private void LoadData()
        {
            _table = Db.Query("SELECT tab_marka AS tab, fio AS fio FROM kladovshik ORDER BY tab_marka");
            dgv.DataSource = _table;
            dgv.Columns["tab"].HeaderText = "Табельный номер";
            dgv.Columns["fio"].HeaderText = "ФИО";
            dgv.Columns["tab"].FillWeight = 30;
            dgv.Columns["fio"].FillWeight = 70;
            dgv.Columns["tab"].ReadOnly = true;
            dgv.Columns["fio"].ReadOnly = true;

            foreach (DataGridViewColumn col in dgv.Columns)
                if (col.Name != "btnSave") col.SortMode = DataGridViewColumnSortMode.Automatic;

            if (Session.CanEditReference && !dgv.Columns.Contains("btnSave"))
            {
                var btnCol = new DataGridViewButtonColumn();
                btnCol.Name = "btnSave"; btnCol.HeaderText = "Изм."; btnCol.Text = "✔"; btnCol.UseColumnTextForButtonValue = true;
                btnCol.Width = 50; btnCol.FillWeight = 10; btnCol.FlatStyle = FlatStyle.Flat;
                btnCol.DefaultCellStyle.BackColor = Color.FromArgb(74, 124, 96);
                btnCol.DefaultCellStyle.ForeColor = Color.White;
                btnCol.DefaultCellStyle.SelectionBackColor = Color.FromArgb(74, 124, 96);
                btnCol.DefaultCellStyle.SelectionForeColor = Color.White;
                btnCol.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                btnCol.SortMode = DataGridViewColumnSortMode.NotSortable;
                dgv.Columns.Add(btnCol);
            }

            dgv.CellContentClick -= Dgv_CellContentClick;
            dgv.CellContentClick += Dgv_CellContentClick;

            lblCount.Text = $"Записей: {_table.Rows.Count}";
            ApplyFilter();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!Session.CanEditReference)
            {
                MessageBox.Show("Добавление в справочники доступно только администратору.", "Недостаточно прав", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string input = Interaction.InputBox("Введите данные через запятую (Табельный номер, ФИО):\nПример: 123, Иванов Иван", "Добавление кладовщика", "");
            if (string.IsNullOrWhiteSpace(input)) return;

            var parts = input.Split(',');
            if (parts.Length != 2) { MessageBox.Show("Введите два значения через запятую: табельный номер и ФИО.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            string tab = parts[0].Trim();
            string fio = parts[1].Trim();

            if (tab.Length == 0) { MessageBox.Show("Табельный номер не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!int.TryParse(tab, out _)) { MessageBox.Show("Табельный номер должен состоять только из цифр.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (fio.Length == 0) { MessageBox.Show("ФИО не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (fio.Length > 200) { MessageBox.Show("ФИО не должно превышать 200 символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (fio.Split(' ').Length < 2) { MessageBox.Show("Введите хотя бы Имя и Фамилию.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!IsValidFio(fio)) { MessageBox.Show("ФИО содержит недопустимые символы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                int exists = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM kladovshik WHERE tab_marka=@t", new SqlParameter("@t", tab)));
                if (exists > 0) { MessageBox.Show("Кладовщик с таким табельным номером уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                Db.Execute("INSERT INTO kladovshik (tab_marka, fio) VALUES (@t, @f)", new SqlParameter("@t", tab), new SqlParameter("@f", fio));
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!Session.CanEditReference)
            {
                MessageBox.Show("Изменение справочников доступно только администратору.", "Недостаточно прав", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dgv.CurrentRow == null) { MessageBox.Show("Выберите строку для изменения.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            var tab = dgv.CurrentRow.Cells["tab"].Value?.ToString() ?? "";
            var oldFio = dgv.CurrentRow.Cells["fio"].Value?.ToString() ?? "";

            string newFio = Interaction.InputBox($"Введите новое ФИО для табельного номера {tab}:", "Изменение ФИО", oldFio);
            newFio = newFio?.Trim() ?? "";

            if (newFio == oldFio || newFio.Length == 0) return;
            if (newFio.Length > 200) { MessageBox.Show("ФИО не должно превышать 200 символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (newFio.Split(' ').Length < 2) { MessageBox.Show("Введите хотя бы Имя и Фамилию.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!IsValidFio(newFio)) { MessageBox.Show("ФИО содержит недопустимые символы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                Db.Execute("UPDATE kladovshik SET fio=@f WHERE tab_marka=@t", new SqlParameter("@f", newFio), new SqlParameter("@t", tab));
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv.Columns[e.ColumnIndex].Name != "btnSave") return;
            btnEdit_Click(sender, e);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!Session.CanEditReference)
            {
                MessageBox.Show("Удаление справочников доступно только администратору.", "Недостаточно прав", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dgv.CurrentRow == null) { MessageBox.Show("Выберите строку для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            var tab = dgv.CurrentRow.Cells["tab"].Value?.ToString() ?? "";
            var fio = dgv.CurrentRow.Cells["fio"].Value?.ToString() ?? "";

            if (tab.Length == 0) return;

            if (MessageBox.Show($"Вы уверены, что хотите удалить кладовщика «{fio}» (таб. {tab})?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Db.Execute("DELETE FROM kladovshik WHERE tab_marka=@t", new SqlParameter("@t", tab));
                LoadData();
            }
            catch { MessageBox.Show("Нельзя удалить, запись используется в движении.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSortInfo_Click(object sender, EventArgs e) => MessageBox.Show("Для сортировки кликните по шапке нужного столбца в таблице.", "Сортировка", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();
        private void txtFilterValue_TextChanged(object sender, EventArgs e) => ApplyFilter();

        private void cbFilterField_SelectedIndexChanged(object sender, EventArgs e)
        {
            _filterField = cbFilterField.SelectedIndex == 0 ? "tab" : "fio";
            bool isNumeric = (_filterField == "tab"); // Табельный номер - числовой
            lblFilterTo.Visible = isNumeric;
            txtFilterValueTo.Visible = isNumeric;
            txtFilterValue.Clear();
            txtFilterValueTo.Clear();
            ApplyFilter();
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Clear(); txtFilterValue.Clear(); txtFilterValueTo.Clear(); ApplyFilter();
        }

        private void btnRefresh_Click(object sender, EventArgs e) { btnResetFilter_Click(sender, e); LoadData(); }

        private void ApplyFilter()
        {
            if (_table == null) return;
            dgv.CurrentCell = null;
            dgv.ClearSelection();

            var gq = txtSearch.Text.Trim().ToLowerInvariant();
            var fq = txtFilterValue.Text.Trim().ToLowerInvariant();
            var fqTo = txtFilterValueTo.Text.Trim().ToLowerInvariant();
            int vis = 0;
            bool isNumeric = (_filterField == "tab"); // Табельный номер - числовой

            if (isNumeric && fq.Length > 0 && fqTo.Length > 0)
            {
                if (int.TryParse(fq, out int from) && int.TryParse(fqTo, out int to))
                {
                    if (from > to)
                    {
                        MessageBox.Show("Начало диапазона не может быть больше конца.", "Ошибка фильтрации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            foreach (DataGridViewRow row in dgv.Rows)
            {
                bool match = true;
                foreach (DataGridViewCell cell in row.Cells) if (dgv.Columns[cell.ColumnIndex].Name != "btnSave") cell.Style.BackColor = Color.White;

                if (gq.Length > 0)
                {
                    bool any = false;
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (dgv.Columns[cell.ColumnIndex].Name == "btnSave") continue;
                        if ((cell.Value?.ToString() ?? "").ToLower().Contains(gq)) { any = true; cell.Style.BackColor = Color.Yellow; }
                    }
                    match &= any;
                }

                if (isNumeric)
                {
                    var valStr = row.Cells[_filterField]?.Value?.ToString() ?? "";
                    if (int.TryParse(valStr, out int val))
                    {
                        if (fq.Length > 0 && int.TryParse(fq, out int fromVal) && val < fromVal) match = false;
                        if (fqTo.Length > 0 && int.TryParse(fqTo, out int toVal) && val > toVal) match = false;
                        if (match && (fq.Length > 0 || fqTo.Length > 0)) row.Cells[_filterField].Style.BackColor = Color.LightGreen;
                    }
                    else match = false;
                }
                else
                {
                    if (fq.Length > 0)
                    {
                        var val = row.Cells[_filterField]?.Value?.ToString()?.ToLower() ?? "";
                        if (!val.Contains(fq)) match = false;
                        else row.Cells[_filterField].Style.BackColor = Color.LightGreen;
                    }
                }

                row.Visible = match;
                if (match) vis++;
            }
            lblCount.Text = $"Показано: {vis} / {_table.Rows.Count}";
        }
    }
}