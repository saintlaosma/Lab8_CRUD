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
            dataGridViewStudents = new DataGridView();
            labelGroup = new Label();
            comboBoxGroup = new ComboBox();
            labelSearch = new Label();
            textBoxSearch = new TextBox();
            buttonRefresh = new Button();
            buttonSortGrade = new Button();
            labelStatus = new Label();
            buttonSortAge = new Button();
            buttonSortName = new Button();
            labelExcellentCount = new Label();
            button1 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewStudents
            // 
            dataGridViewStudents.AllowUserToAddRows = false;
            dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStudents.Location = new Point(18, 58);
            dataGridViewStudents.Margin = new Padding(4, 3, 4, 3);
            dataGridViewStudents.Name = "dataGridViewStudents";
            dataGridViewStudents.ReadOnly = true;
            dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStudents.Size = new Size(793, 427);
            dataGridViewStudents.TabIndex = 8;
            // 
            // labelGroup
            // 
            labelGroup.AutoSize = true;
            labelGroup.Location = new Point(18, 21);
            labelGroup.Margin = new Padding(4, 0, 4, 0);
            labelGroup.Name = "labelGroup";
            labelGroup.Size = new Size(49, 15);
            labelGroup.TabIndex = 0;
            labelGroup.Text = "Группа:";
            // 
            // comboBoxGroup
            // 
            comboBoxGroup.FormattingEnabled = true;
            comboBoxGroup.Location = new Point(79, 17);
            comboBoxGroup.Margin = new Padding(4, 3, 4, 3);
            comboBoxGroup.Name = "comboBoxGroup";
            comboBoxGroup.Size = new Size(163, 23);
            comboBoxGroup.TabIndex = 1;
            comboBoxGroup.SelectedIndexChanged += comboBoxGroup_SelectedIndexChanged;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(280, 21);
            labelSearch.Margin = new Padding(4, 0, 4, 0);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(92, 15);
            labelSearch.TabIndex = 2;
            labelSearch.Text = "Поиск по ФИО:";
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(388, 17);
            textBoxSearch.Margin = new Padding(4, 3, 4, 3);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(256, 23);
            textBoxSearch.TabIndex = 3;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Location = new Point(828, 14);
            buttonRefresh.Margin = new Padding(4, 3, 4, 3);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(187, 32);
            buttonRefresh.TabIndex = 4;
            buttonRefresh.Text = "Обновить";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += buttonRefresh_Click;
            // 
            // buttonSortGrade
            // 
            buttonSortGrade.Location = new Point(828, 53);
            buttonSortGrade.Margin = new Padding(4, 3, 4, 3);
            buttonSortGrade.Name = "buttonSortGrade";
            buttonSortGrade.Size = new Size(187, 32);
            buttonSortGrade.TabIndex = 5;
            buttonSortGrade.Text = "Сортировать по баллу";
            buttonSortGrade.UseVisualStyleBackColor = true;
            buttonSortGrade.Click += buttonSortGrade_Click;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(18, 498);
            labelStatus.Margin = new Padding(4, 0, 4, 0);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(45, 15);
            labelStatus.TabIndex = 9;
            labelStatus.Text = "Готово";
            // 
            // buttonSortAge
            // 
            buttonSortAge.Location = new Point(828, 92);
            buttonSortAge.Margin = new Padding(4, 3, 4, 3);
            buttonSortAge.Name = "buttonSortAge";
            buttonSortAge.Size = new Size(187, 32);
            buttonSortAge.TabIndex = 6;
            buttonSortAge.Text = "Сортировать по возрасту";
            buttonSortAge.UseVisualStyleBackColor = true;
            buttonSortAge.Click += buttonSortAge_Click;
            // 
            // buttonSortName
            // 
            buttonSortName.Location = new Point(828, 132);
            buttonSortName.Margin = new Padding(4, 3, 4, 3);
            buttonSortName.Name = "buttonSortName";
            buttonSortName.Size = new Size(187, 32);
            buttonSortName.TabIndex = 7;
            buttonSortName.Text = "Сортировать по ФИО";
            buttonSortName.UseVisualStyleBackColor = true;
            buttonSortName.Click += buttonSortName_Click;
            // 
            // labelExcellentCount
            // 
            labelExcellentCount.AutoSize = true;
            labelExcellentCount.Location = new Point(280, 498);
            labelExcellentCount.Margin = new Padding(4, 0, 4, 0);
            labelExcellentCount.Name = "labelExcellentCount";
            labelExcellentCount.Size = new Size(162, 15);
            labelExcellentCount.TabIndex = 10;
            labelExcellentCount.Text = "Отличников (балл >= 4.5): 0";
            // 
            // button1
            // 
            button1.Location = new Point(828, 170);
            button1.Name = "button1";
            button1.Size = new Size(187, 27);
            button1.TabIndex = 11;
            button1.Text = "Сортировка по группам";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(888, 224);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 12;
            button2.Text = "Кнопка";
            button2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1031, 532);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(labelExcellentCount);
            Controls.Add(labelStatus);
            Controls.Add(dataGridViewStudents);
            Controls.Add(buttonSortName);
            Controls.Add(buttonSortAge);
            Controls.Add(buttonSortGrade);
            Controls.Add(buttonRefresh);
            Controls.Add(textBoxSearch);
            Controls.Add(labelSearch);
            Controls.Add(comboBoxGroup);
            Controls.Add(labelGroup);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Лабораторная работа №7 — Студенты";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Button button1;
        private Button button2;
    }
}
