using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using EmployeeManagementWinForms.Data;
using EmployeeManagementWinForms.Models;

namespace EmployeeManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            using (var db = new ApplicationDbContext())
            {
                var newEmployee = new Employee
                {
                    NameAR = NameArBox.Text,
                    NameEN = NameEnBox.Text,
                    Gender = GenderBox.Text,
                    MobileNo = NumberBox.Text,
                    Department = DepartmentBox.Text,
                    Section = SectionBox.Text
                };

                db.Employees.Add(newEmployee);
                db.SaveChanges();
            }

            LoadData();
            ClearForm();
        }
        private void Clearebtn_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

     
        private void LoadData()
        {
            using (var db = new ApplicationDbContext())
            {
                // Load employees for the main tab
                var employees = db.Employees.ToList();
                dataGridView1.DataSource = employees;

                // Load unique departments and sections for the second tab
                var departmentSections = db.Employees
                    .Select(e => new { e.Department, e.Section })
                    .Distinct()
                    .ToList();

                departmentSectionGrid.DataSource = departmentSections;
            }
        }

 
        private void ClearForm()
        {
            NameArBox.Text = "";
            NameEnBox.Text = "";
            GenderBox.Text = "";
            NumberBox.Text = "";
            DepartmentBox.Text = "";
            SectionBox.Text = "";
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}