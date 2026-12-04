using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Лаба7
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Server=DESKTOP-1KVDPDI\SQLEXPRESS;Database=StudentDB;Trusted_Connection=True;";
        private DataTable studentsTable;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadGroups();
            LoadStudents();
        }

        private void LoadGroups()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT DISTINCT GroupName FROM Students ORDER BY GroupName";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable groupsTable = new DataTable();
                    adapter.Fill(groupsTable);

                    DataRow allRow = groupsTable.NewRow();
                    allRow["GroupName"] = "Все группы";
                    groupsTable.Rows.InsertAt(allRow, 0);

                    comboBoxGroup.DataSource = groupsTable;
                    comboBoxGroup.DisplayMember = "GroupName";
                    comboBoxGroup.ValueMember = "GroupName";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки групп: " + ex.Message);
            }
        }

        private void LoadStudents(string groupFilter = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Students";

                    if (!string.IsNullOrEmpty(groupFilter) && groupFilter != "Все группы")
                    {
                        query += " WHERE GroupName = @GroupName";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (!string.IsNullOrEmpty(groupFilter) && groupFilter != "Все группы")
                    {
                        cmd.Parameters.AddWithValue("@GroupName", groupFilter);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    studentsTable = new DataTable();
                    adapter.Fill(studentsTable);

                    dataGridViewStudents.DataSource = studentsTable;
                    ApplySearchFilter();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки студентов: " + ex.Message);
            }
        }

        private void ApplySearchFilter()
        {
            if (studentsTable == null) return;

            string searchText = textBoxSearch.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(searchText))
            {
                studentsTable.DefaultView.RowFilter = "";
            }
            else
            {
                studentsTable.DefaultView.RowFilter = $"FullName LIKE '%{searchText}%'";
            }

            UpdateCounters();
        }

        // Обновление статуса и счётчика отличников (Шаг 7)
        private void UpdateCounters()
        {
            if (studentsTable == null) return;

            labelStatus.Text = $"Показано записей: {studentsTable.DefaultView.Count}";

            int excellentCount = 0;
            foreach (DataRowView rowView in studentsTable.DefaultView)
            {
                if (rowView["AverageGrade"] != DBNull.Value && Convert.ToDouble(rowView["AverageGrade"]) >= 4.5)
                {
                    excellentCount++;
                }
            }

            labelExcellentCount.Text = $"Отличников (балл >= 4.5): {excellentCount}";
        }

        private void comboBoxGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxGroup.SelectedValue != null)
            {
                LoadStudents(comboBoxGroup.SelectedValue.ToString());
            }
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearchFilter();
        }

        private void buttonSortGrade_Click(object sender, EventArgs e)
        {
            if (studentsTable != null)
            {
                studentsTable.DefaultView.Sort = "AverageGrade DESC";
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            textBoxSearch.Clear();
            if (comboBoxGroup.Items.Count > 0)
            {
                comboBoxGroup.SelectedIndex = 0;
            }
            LoadStudents();
            if (studentsTable != null)
            {
                studentsTable.DefaultView.Sort = "";
            }
        }

        // 1. Сортировать по возрасту (по возрастанию) — Шаг 7
        private void buttonSortAge_Click(object sender, EventArgs e)
        {
            if (studentsTable != null)
            {
                studentsTable.DefaultView.Sort = "Age ASC";
            }
        }

        // 2. Сортировать по ФИО (по алфавиту) — Шаг 7
        private void buttonSortName_Click(object sender, EventArgs e)
        {
            if (studentsTable != null)
            {
                studentsTable.DefaultView.Sort = "FullName ASC";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
