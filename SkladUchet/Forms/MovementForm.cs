using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using SkladUchet.Data;

namespace SkladUchet.Forms
{
    public partial class MovementForm : Form
    {
        public MovementForm()
        {
            InitializeComponent();
            LoadCombos();
            LoadData();
        }

        // Загрузка списков
        private void LoadCombos()
        {
            // --- Для формы добавления ---
            var dtTmc = Db.Query("SELECT kod_tmc, naimenovanie FROM tovary ORDER BY naimenovanie");
            cbTmc.DataSource = dtTmc; cbTmc.DisplayMember = "naimenovanie"; cbTmc.ValueMember = "kod_tmc";

            var dtSklad = Db.Query("SELECT kod_sklada, nazvanie FROM sklad ORDER BY nazvanie");
            cbSklad.DataSource = dtSklad; cbSklad.DisplayMember = "nazvanie"; cbSklad.ValueMember = "kod_sklada";

            var dtKlad = Db.Query("SELECT tab_marka, fio FROM kladovshik ORDER BY fio");
            cbKlad.DataSource = dtKlad; cbKlad.DisplayMember = "fio"; cbKlad.ValueMember = "tab_marka";

            var dtOper = Db.Query("SELECT kod_operacii, nazvanie FROM operacii ORDER BY nazvanie");
            cbOper.DataSource = dtOper; cbOper.DisplayMember = "nazvanie"; cbOper.ValueMember = "kod_operacii";

            // --- Для фильтров (добавляем "Все") ---
            var dtFilterTmc = dtTmc.Copy(); dtFilterTmc.Rows.InsertAt(dtFilterTmc.NewRow(), 0);
            cbFilterTmc.DataSource = dtFilterTmc; cbFilterTmc.DisplayMember = "naimenovanie"; cbFilterTmc.ValueMember = "kod_tmc";
            cbFilterTmc.SelectedIndex = -1;

            var dtFilterSklad = dtSklad.Copy(); dtFilterSklad.Rows.InsertAt(dtFilterSklad.NewRow(), 0);
            cbFilterSklad.DataSource = dtFilterSklad; cbFilterSklad.DisplayMember = "nazvanie"; cbFilterSklad.ValueMember = "kod_sklada";
            cbFilterSklad.SelectedIndex = -1;

            var dtFilterKlad = dtKlad.Copy(); dtFilterKlad.Rows.InsertAt(dtFilterKlad.NewRow(), 0);
            cbFilterKlad.DataSource = dtFilterKlad; cbFilterKlad.DisplayMember = "fio"; cbFilterKlad.ValueMember = "tab_marka";
            cbFilterKlad.SelectedIndex = -1;

            var dtFilterOper = dtOper.Copy(); dtFilterOper.Rows.InsertAt(dtFilterOper.NewRow(), 0);
            cbFilterOper.DataSource = dtFilterOper; cbFilterOper.DisplayMember = "nazvanie"; cbFilterOper.ValueMember = "kod_operacii";
            cbFilterOper.SelectedIndex = -1;
        }

        private void LoadData()
        {
            var sql = @"
                SELECT b.id AS [ID], b.data_operacii AS [Дата], t.naimenovanie AS [ТМЦ], 
                       s.nazvanie AS [Склад], k.fio AS [Кладовщик], o.nazvanie AS [Операция], b.kolichestvo AS [Кол-во]
                FROM bazadvizheniya b
                JOIN tovary t ON b.kod_tmc = t.kod_tmc
                JOIN sklad s ON b.kod_sklada = s.kod_sklada
                JOIN kladovshik k ON b.tab_marka = k.tab_marka
                JOIN operacii o ON b.kod_operacii = o.kod_operacii
                ORDER BY b.data_operacii DESC, b.id DESC";

            SetGridData(sql);
        }

        private void SetGridData(string sql, params SqlParameter[] prms)
        {
            dgv.CurrentCell = null; // Фикс ошибки CurrencyManager
            dgv.DataSource = Db.Query(sql, prms);
            dgv.Columns["ID"].Visible = false;
            dgv.Columns["Дата"].DefaultCellStyle.Format = "dd.MM.yyyy";

            foreach (DataGridViewRow row in dgv.Rows)
            {
                var oper = row.Cells["Операция"].Value?.ToString();
                if (oper == "Приход") row.Cells["Кол-во"].Style.ForeColor = Color.Green;
                else if (oper == "Расход") row.Cells["Кол-во"].Style.ForeColor = Color.Red;
            }
            lblCount.Text = $"Найдено записей: {dgv.Rows.Count}";
        }

        // Ввод только цифр в количество
        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.' && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        // --- ДОБАВЛЕНИЕ С ПРОВЕРКАМИ ---
        private void btnAddMovement_Click(object sender, EventArgs e)
        {
            if (cbTmc.SelectedValue == null || cbSklad.SelectedValue == null ||
                cbKlad.SelectedValue == null || cbOper.SelectedValue == null)
            {
                MessageBox.Show("Убедитесь, что все справочники заполнены.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string qtyStr = txtQty.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(qtyStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal qty) || qty <= 0)
            {
                MessageBox.Show("Введите корректное количество (больше 0).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var sql = "INSERT INTO bazadvizheniya (kod_tmc, kod_sklada, tab_marka, kod_operacii, data_operacii, kolichestvo) " +
                          "VALUES (@t, @s, @k, @o, @d, @q)";

                Db.Execute(sql,
                    new SqlParameter("@t", cbTmc.SelectedValue),
                    new SqlParameter("@s", cbSklad.SelectedValue),
                    new SqlParameter("@k", cbKlad.SelectedValue),
                    new SqlParameter("@o", cbOper.SelectedValue),
                    new SqlParameter("@d", dtpDate.Value.Date),
                    new SqlParameter("@q", qty)
                );

                LoadData();
                txtQty.Text = "1";
            }
            catch (Exception ex) { MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // --- ФИЛЬТРАЦИЯ (ДИНАМИЧЕСКАЯ) ---
        private void btnFilter_Click(object sender, EventArgs e)
        {
            // ПРОВЕРКА: дата "с" не может быть позже даты "по"
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("Дата начала периода не может быть позже даты окончания.",
                    "Ошибка фильтрации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var sql = @"
                SELECT b.id AS [ID], b.data_operacii AS [Дата], t.naimenovanie AS [ТМЦ], 
                       s.nazvanie AS [Склад], k.fio AS [Кладовщик], o.nazvanie AS [Операция], b.kolichestvo AS [Кол-во]
                FROM bazadvizheniya b
                JOIN tovary t ON b.kod_tmc = t.kod_tmc
                JOIN sklad s ON b.kod_sklada = s.kod_sklada
                JOIN kladovshik k ON b.tab_marka = k.tab_marka
                JOIN operacii o ON b.kod_operacii = o.kod_operacii
                WHERE b.data_operacii >= @from AND b.data_operacii <= @to";

            var prms = new System.Collections.Generic.List<SqlParameter>();
            prms.Add(new SqlParameter("@from", dtpFrom.Value.Date));
            prms.Add(new SqlParameter("@to", dtpTo.Value.Date.AddDays(1).AddSeconds(-1))); // До конца дня

            if (cbFilterTmc.SelectedValue != null && cbFilterTmc.SelectedIndex > -1)
            { sql += " AND b.kod_tmc = @ftmc"; prms.Add(new SqlParameter("@ftmc", cbFilterTmc.SelectedValue)); }

            if (cbFilterSklad.SelectedValue != null && cbFilterSklad.SelectedIndex > -1)
            { sql += " AND b.kod_sklada = @fskl"; prms.Add(new SqlParameter("@fskl", cbFilterSklad.SelectedValue)); }

            if (cbFilterKlad.SelectedValue != null && cbFilterKlad.SelectedIndex > -1)
            { sql += " AND b.tab_marka = @fklad"; prms.Add(new SqlParameter("@fklad", cbFilterKlad.SelectedValue)); }

            if (cbFilterOper.SelectedValue != null && cbFilterOper.SelectedIndex > -1)
            { sql += " AND b.kod_operacii = @foper"; prms.Add(new SqlParameter("@foper", cbFilterOper.SelectedValue)); }

            sql += " ORDER BY b.data_operacii DESC, b.id DESC";

            SetGridData(sql, prms.ToArray());
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        // --- УДАЛЕНИЕ ---
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Выберите запись для удаления."); return; }

            var id = dgv.CurrentRow.Cells["ID"].Value;
            var date = dgv.CurrentRow.Cells["Дата"].Value;

            if (MessageBox.Show($"Вы уверены, что хотите удалить движение от {date:dd.MM.yyyy}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Db.Execute("DELETE FROM bazadvizheniya WHERE id=@id", new SqlParameter("@id", id));
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();
    }
}