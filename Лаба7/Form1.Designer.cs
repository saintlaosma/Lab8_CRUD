namespace Лаба7
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dataGridViewStudents;
        private System.Windows.Forms.Label labelGroup;
        private System.Windows.Forms.ComboBox comboBoxGroup;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Button buttonSortGrade;
        private System.Windows.Forms.Label labelStatus;

        // Новые элементы из Шага 7
        private System.Windows.Forms.Button buttonSortAge;
        private System.Windows.Forms.Button buttonSortName;
        private System.Windows.Forms.Label labelExcellentCount;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewStudents = new System.Windows.Forms.DataGridView();
            this.labelGroup = new System.Windows.Forms.Label();
            this.comboBoxGroup = new System.Windows.Forms.ComboBox();
            this.labelSearch = new System.Windows.Forms.Label();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.buttonSortGrade = new System.Windows.Forms.Button();
            this.labelStatus = new System.Windows.Forms.Label();
            this.buttonSortAge = new System.Windows.Forms.Button();
            this.buttonSortName = new System.Windows.Forms.Button();
            this.labelExcellentCount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStudents)).BeginInit();
            this.SuspendLayout();

            // labelGroup
            this.labelGroup.AutoSize = true;
            this.labelGroup.Location = new System.Drawing.Point(15, 18);
            this.labelGroup.Name = "labelGroup";
            this.labelGroup.Size = new System.Drawing.Size(47, 13);
            this.labelGroup.TabIndex = 0;
            this.labelGroup.Text = "Группа:";

            // comboBoxGroup
            this.comboBoxGroup.FormattingEnabled = true;
            this.comboBoxGroup.Location = new System.Drawing.Point(68, 15);
            this.comboBoxGroup.Name = "comboBoxGroup";
            this.comboBoxGroup.Size = new System.Drawing.Size(140, 21);
            this.comboBoxGroup.TabIndex = 1;
            this.comboBoxGroup.SelectedIndexChanged += new System.EventHandler(this.comboBoxGroup_SelectedIndexChanged);

            // labelSearch
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(240, 18);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(87, 13);
            this.labelSearch.TabIndex = 2;
            this.labelSearch.Text = "Поиск по ФИО:";

            // textBoxSearch
            this.textBoxSearch.Location = new System.Drawing.Point(333, 15);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(220, 20);
            this.textBoxSearch.TabIndex = 3;
            this.textBoxSearch.TextChanged += new System.EventHandler(this.textBoxSearch_TextChanged);

            // buttonRefresh
            this.buttonRefresh.Location = new System.Drawing.Point(710, 12);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(160, 28);
            this.buttonRefresh.TabIndex = 4;
            this.buttonRefresh.Text = "Обновить";
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);

            // buttonSortGrade
            this.buttonSortGrade.Location = new System.Drawing.Point(710, 46);
            this.buttonSortGrade.Name = "buttonSortGrade";
            this.buttonSortGrade.Size = new System.Drawing.Size(160, 28);
            this.buttonSortGrade.TabIndex = 5;
            this.buttonSortGrade.Text = "Сортировать по баллу";
            this.buttonSortGrade.UseVisualStyleBackColor = true;
            this.buttonSortGrade.Click += new System.EventHandler(this.buttonSortGrade_Click);

            // buttonSortAge (Шаг 7)
            this.buttonSortAge.Location = new System.Drawing.Point(710, 80);
            this.buttonSortAge.Name = "buttonSortAge";
            this.buttonSortAge.Size = new System.Drawing.Size(160, 28);
            this.buttonSortAge.TabIndex = 6;
            this.buttonSortAge.Text = "Сортировать по возрасту";
            this.buttonSortAge.UseVisualStyleBackColor = true;
            this.buttonSortAge.Click += new System.EventHandler(this.buttonSortAge_Click);

            // buttonSortName (Шаг 7)
            this.buttonSortName.Location = new System.Drawing.Point(710, 114);
            this.buttonSortName.Name = "buttonSortName";
            this.buttonSortName.Size = new System.Drawing.Size(160, 28);
            this.buttonSortName.TabIndex = 7;
            this.buttonSortName.Text = "Сортировать по ФИО";
            this.buttonSortName.UseVisualStyleBackColor = true;
            this.buttonSortName.Click += new System.EventHandler(this.buttonSortName_Click);

            // dataGridViewStudents
            this.dataGridViewStudents.AllowUserToAddRows = false;
            this.dataGridViewStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewStudents.Location = new System.Drawing.Point(15, 50);
            this.dataGridViewStudents.Name = "dataGridViewStudents";
            this.dataGridViewStudents.ReadOnly = true;
            this.dataGridViewStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewStudents.Size = new System.Drawing.Size(680, 370);
            this.dataGridViewStudents.TabIndex = 8;

            // labelStatus
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(15, 432);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(44, 13);
            this.labelStatus.TabIndex = 9;
            this.labelStatus.Text = "Готово";

            // labelExcellentCount (Шаг 7)
            this.labelExcellentCount.AutoSize = true;
            this.labelExcellentCount.Location = new System.Drawing.Point(240, 432);
            this.labelExcellentCount.Name = "labelExcellentCount";
            this.labelExcellentCount.Size = new System.Drawing.Size(140, 13);
            this.labelExcellentCount.TabIndex = 10;
            this.labelExcellentCount.Text = "Отличников (балл >= 4.5): 0";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 461);
            this.Controls.Add(this.labelExcellentCount);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.dataGridViewStudents);
            this.Controls.Add(this.buttonSortName);
            this.Controls.Add(this.buttonSortAge);
            this.Controls.Add(this.buttonSortGrade);
            this.Controls.Add(this.buttonRefresh);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.labelSearch);
            this.Controls.Add(this.comboBoxGroup);
            this.Controls.Add(this.labelGroup);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная работа №7 — Студенты";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
