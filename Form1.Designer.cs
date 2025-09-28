namespace EmployeeManagement
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabPage2 = new TabPage();
            departmentSectionGrid = new DataGridView();
            label2 = new Label();
            tabPage1 = new TabPage();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            NameArText = new Label();
            NameEnText = new Label();
            GenderText = new Label();
            NumberText = new Label();
            DepartmentText = new Label();
            NameArBox = new TextBox();
            NameEnBox = new TextBox();
            GenderBox = new TextBox();
            NumberBox = new TextBox();
            DepartmentBox = new TextBox();
            addBtn = new Button();
            Clearebtn = new Button();
            SectionText = new Label();
            SectionBox = new TextBox();
            tabControl1 = new TabControl();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)departmentSectionGrid).BeginInit();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(label2);
            tabPage2.Controls.Add(departmentSectionGrid);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1176, 531);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // departmentSectionGrid
            // 
            departmentSectionGrid.AllowUserToAddRows = false;
            departmentSectionGrid.AllowUserToDeleteRows = false;
            departmentSectionGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            departmentSectionGrid.Location = new Point(41, 94);
            departmentSectionGrid.Name = "departmentSectionGrid";
            departmentSectionGrid.ReadOnly = true;
            departmentSectionGrid.RowHeadersWidth = 62;
            departmentSectionGrid.Size = new Size(1078, 403);
            departmentSectionGrid.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 44);
            label2.Name = "label2";
            label2.Size = new Size(115, 25);
            label2.TabIndex = 1;
            label2.Text = "Departments";
            label2.Click += label2_Click;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(SectionBox);
            tabPage1.Controls.Add(DepartmentBox);
            tabPage1.Controls.Add(NumberBox);
            tabPage1.Controls.Add(GenderBox);
            tabPage1.Controls.Add(NameEnBox);
            tabPage1.Controls.Add(NameArBox);
            tabPage1.Controls.Add(SectionText);
            tabPage1.Controls.Add(Clearebtn);
            tabPage1.Controls.Add(addBtn);
            tabPage1.Controls.Add(DepartmentText);
            tabPage1.Controls.Add(NumberText);
            tabPage1.Controls.Add(GenderText);
            tabPage1.Controls.Add(NameEnText);
            tabPage1.Controls.Add(NameArText);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1176, 531);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(649, 561);
            dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(820, 27);
            label1.Name = "label1";
            label1.Size = new Size(157, 25);
            label1.TabIndex = 16;
            label1.Text = "Employee System ";
            // 
            // NameArText
            // 
            NameArText.AutoSize = true;
            NameArText.Location = new Point(781, 99);
            NameArText.Name = "NameArText";
            NameArText.Size = new Size(77, 25);
            NameArText.TabIndex = 17;
            NameArText.Text = "NameAr";
            // 
            // NameEnText
            // 
            NameEnText.AutoSize = true;
            NameEnText.Location = new Point(781, 162);
            NameEnText.Name = "NameEnText";
            NameEnText.Size = new Size(78, 25);
            NameEnText.TabIndex = 18;
            NameEnText.Text = "NameEn";
            // 
            // GenderText
            // 
            GenderText.AutoSize = true;
            GenderText.Location = new Point(781, 220);
            GenderText.Name = "GenderText";
            GenderText.Size = new Size(69, 25);
            GenderText.TabIndex = 19;
            GenderText.Text = "Gender";
            // 
            // NumberText
            // 
            NumberText.AutoSize = true;
            NumberText.Location = new Point(782, 283);
            NumberText.Name = "NumberText";
            NumberText.Size = new Size(77, 25);
            NumberText.TabIndex = 20;
            NumberText.Text = "Number";
            // 
            // DepartmentText
            // 
            DepartmentText.AutoSize = true;
            DepartmentText.Location = new Point(781, 337);
            DepartmentText.Name = "DepartmentText";
            DepartmentText.Size = new Size(107, 25);
            DepartmentText.TabIndex = 21;
            DepartmentText.Text = "Department\r\n";
            // 
            // NameArBox
            // 
            NameArBox.Location = new Point(904, 96);
            NameArBox.Name = "NameArBox";
            NameArBox.Size = new Size(150, 31);
            NameArBox.TabIndex = 22;
            // 
            // NameEnBox
            // 
            NameEnBox.Location = new Point(904, 162);
            NameEnBox.Name = "NameEnBox";
            NameEnBox.Size = new Size(150, 31);
            NameEnBox.TabIndex = 23;
            // 
            // GenderBox
            // 
            GenderBox.Location = new Point(904, 217);
            GenderBox.Name = "GenderBox";
            GenderBox.Size = new Size(150, 31);
            GenderBox.TabIndex = 24;
            // 
            // NumberBox
            // 
            NumberBox.Location = new Point(904, 277);
            NumberBox.Name = "NumberBox";
            NumberBox.Size = new Size(150, 31);
            NumberBox.TabIndex = 25;
            // 
            // DepartmentBox
            // 
            DepartmentBox.Location = new Point(904, 334);
            DepartmentBox.Name = "DepartmentBox";
            DepartmentBox.Size = new Size(150, 31);
            DepartmentBox.TabIndex = 26;
            // 
            // addBtn
            // 
            addBtn.Location = new Point(793, 450);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(112, 34);
            addBtn.TabIndex = 27;
            addBtn.Text = "Add";
            addBtn.UseVisualStyleBackColor = true;
            // 
            // Clearebtn
            // 
            Clearebtn.Location = new Point(942, 450);
            Clearebtn.Name = "Clearebtn";
            Clearebtn.Size = new Size(112, 34);
            Clearebtn.TabIndex = 28;
            Clearebtn.Text = "Cleare";
            Clearebtn.UseVisualStyleBackColor = true;
            // 
            // SectionText
            // 
            SectionText.AutoSize = true;
            SectionText.Location = new Point(782, 397);
            SectionText.Name = "SectionText";
            SectionText.Size = new Size(70, 25);
            SectionText.TabIndex = 29;
            SectionText.Text = "Section";
            // 
            // SectionBox
            // 
            SectionBox.Location = new Point(904, 391);
            SectionBox.Name = "SectionBox";
            SectionBox.Size = new Size(150, 31);
            SectionBox.TabIndex = 30;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(3, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1184, 569);
            tabControl1.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1187, 561);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Employee System ";
            Load += Form1_Load;
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)departmentSectionGrid).EndInit();
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TabPage tabPage2;
        private Label label2;
        private DataGridView departmentSectionGrid;
        private TabPage tabPage1;
        private TextBox SectionBox;
        private TextBox DepartmentBox;
        private TextBox NumberBox;
        private TextBox GenderBox;
        private TextBox NameEnBox;
        private TextBox NameArBox;
        private Label SectionText;
        private Button Clearebtn;
        private Button addBtn;
        private Label DepartmentText;
        private Label NumberText;
        private Label GenderText;
        private Label NameEnText;
        private Label NameArText;
        private Label label1;
        private DataGridView dataGridView1;
        private TabControl tabControl1;
    }
}
