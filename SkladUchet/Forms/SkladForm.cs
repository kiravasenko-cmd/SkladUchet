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
    public partial class SkladForm : Form
    {
        private DataTable _table;
        private string _filterField = "kod";

        public SkladForm()
        {
            InitializeComponent();
            cbFilterField.Items.AddRange(new object[] { "Код", "Название" });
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

        private bool IsValidText(string text) => text.All(c => char.IsLetterOrDigit(c) || c == ' ' || c == '.' || c == ',' || c == '-' || c == '(' || c == ')' || c == '№');

        private void LoadData()
        {
            _table = Db.Query("SELECT kod_sklada AS kod, nazvanie AS nazvanie FROM sklad ORDER BY kod_sklada");
            dgv.DataSource = _table;
            dgv.Columns["kod"].HeaderText = "Код";
            dgv.Columns["nazvanie"].HeaderText = "Название склада";
            dgv.Columns["kod"].FillWeight = 20;
            dgv.Columns["nazvanie"].FillWeight = 80;
            dgv.Columns["kod"].ReadOnly = true;
            dgv.Columns["nazvanie"].ReadOnly = true;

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
            string newName = Interaction.InputBox("Введите название склада (до 150 символов):", "Добавление склада", "");
            newName = newName?.Trim() ?? "";

            if (newName.Length == 0) { MessageBox.Show("Название не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (newName.Length > 150) { MessageBox.Show("Название не должно превышать 150 символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!IsValidText(newName)) { MessageBox.Show("Название содержит недопустимые символы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                int count = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM sklad WHERE LOWER(nazvanie) = LOWER(@n)", new SqlParameter("@n", newName)));
                if (count > 0) { MessageBox.Show("Склад с таким названием уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                Db.Execute("INSERT INTO sklad (nazvanie) VALUES (@n)", new SqlParameter("@n", newName));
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

            var kod = dgv.CurrentRow.Cells["kod"].Value;
            var oldName = dgv.CurrentRow.Cells["nazvanie"].Value?.ToString() ?? "";

            string newName = Interaction.InputBox("Введите новое название склада:", "Изменение склада", oldName);
            newName = newName?.Trim() ?? "";

            if (newName == oldName || newName.Length == 0) return;
            if (newName.Length > 150) { MessageBox.Show("Название не должно превышать 150 символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!IsValidText(newName)) { MessageBox.Show("Название содержит недопустимые символы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                Db.Execute("UPDATE sklad SET nazvanie=@n WHERE kod_sklada=@k", new SqlParameter("@n", newName), new SqlParameter("@k", kod));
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

            var kod = dgv.CurrentRow.Cells["kod"].Value;
            var name = dgv.CurrentRow.Cells["nazvanie"].Value?.ToString() ?? "";

            if (kod == null || kod == DBNull.Value) return;

            if (MessageBox.Show($"Вы уверены, что хотите удалить склад «{name}»?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Db.Execute("DELETE FROM sklad WHERE kod_sklada=@k", new SqlParameter("@k", kod));
                LoadData();
            }
            catch { MessageBox.Show("Нельзя удалить, запись используется в движении.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSortInfo_Click(object sender, EventArgs e) => MessageBox.Show("Для сортировки кликните по шапке нужного столбца в таблице.", "Сортировка", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();
        private void txtFilterValue_TextChanged(object sender, EventArgs e) => ApplyFilter();

        private void cbFilterField_SelectedIndexChanged(object sender, EventArgs e)
        {
            _filterField = cbFilterField.SelectedIndex == 0 ? "kod" : "nazvanie";
            bool isNumeric = (_filterField == "kod");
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
            bool isNumeric = (_filterField == "kod");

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