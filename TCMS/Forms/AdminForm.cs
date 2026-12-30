using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using TCMS.Data;
using TCMS.Models;

namespace TCMS.Forms
{
    public partial class AdminForm : Form
    {
        private int selectedSecretaryId = 0;
        private int selectedTrainerId = 0;
        private int selectedCourseId = 0;
        public AdminForm()
        {
            InitializeComponent();
            LoadSecretaries();
            LoadTrainers();
            LoadCourses();
        }

        private void LoadSecretaries()
        {
            using var context = new TCMSContext();
            var r = context.Secretaries
                .Select(s => new { s.Id, s.Name, s.Address, s.Username, s.Password })
                .ToList();
            dgvSecretaries.DataSource = r;
        }
        private void LoadTrainers()
        {
            using var context = new TCMSContext();
            var r = context.Trainers
                .Select(t => new { t.Id, t.Name, t.Address, t.Salary })
                .ToList();
            dgvTrainers.DataSource = r;
            dgvTrainerCourses.DataSource = null;
            LoadTrainersCombo();
        }
        private void LoadTrainerCourses(int trainerId)
        {
            using var context = new TCMSContext();

            Trainer t = context.Trainers
                .Include(x => x.Courses)
                .Where(x => x.Id == trainerId)
                .Single();

            var r = t.Courses
                .Select(c => new { c.CourseId, c.Title, c.Description, c.Fee })
                .ToList();
            dgvTrainerCourses.DataSource = r;
        }
        private void LoadTrainersCombo()
        {
            using var context = new TCMSContext();
            var trainers = context.Trainers
                .Select(t => new { t.Id, t.Name })
                .ToList();
            cmbCrsTrainer.DataSource = trainers;
            cmbCrsTrainer.DisplayMember = "Name";
            cmbCrsTrainer.ValueMember = "Id";
        }
        private void LoadCourses()
        {
            using var context = new TCMSContext();
            var courses = context.Courses
                .Include(c => c.Trainer)
                .ToList();

            var r = courses
                .Select(c => new { c.CourseId, c.Title, c.Description, c.Fee, TrainerName = c.Trainer.Name })
                .ToList();
            dgvCourses.DataSource = r;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddSecretary_Click(object sender, EventArgs e)
        {
            string name = txtSecName.Text;
            string address = txtSecAddress.Text;
            string username = txtSecUsername.Text;
            string password = txtSecPassword.Text;

            if (name == "" || address == "" || username == "" || password == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            using var context = new TCMSContext();

            bool exists = context.Secretaries.Any(x => x.Username == username);
            if (exists)
            {
                MessageBox.Show("Username already exists");
                return;
            }

            Secretary newSecretary = new Secretary() { Name = name, Address = address, Username = username, Password = password };
            context.Secretaries.Add(newSecretary);
            context.SaveChanges();

            txtSecName.Clear();
            txtSecAddress.Clear();
            txtSecUsername.Clear();
            txtSecPassword.Clear();
            selectedSecretaryId = 0;
            LoadSecretaries();
            MessageBox.Show("Secretary added successfully");
        }

        private void dgvSecretaries_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvSecretaries.Rows[e.RowIndex];
            selectedSecretaryId = Convert.ToInt32(row.Cells["Id"].Value);
            txtSecName.Text = row.Cells["Name"].Value.ToString();
            txtSecAddress.Text = row.Cells["Address"].Value.ToString();
            txtSecUsername.Text = row.Cells["Username"].Value.ToString();
            txtSecPassword.Text = row.Cells["Password"].Value.ToString();
        }

        private void btnUpdateSecretary_Click(object sender, EventArgs e)
        {
            if (selectedSecretaryId == 0)
            {
                MessageBox.Show("Select a secretary from the table first");
                return;
            }

            string name = txtSecName.Text;
            string address = txtSecAddress.Text;
            string username = txtSecUsername.Text;
            string password = txtSecPassword.Text;

            if (name == "" || address == "" || username == "" || password == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            using var context = new TCMSContext();

            bool exists = context.Secretaries.Any(x => x.Username == username && x.Id != selectedSecretaryId);
            if (exists)
            {
                MessageBox.Show("Username already exists");
                return;
            }

            Secretary s = context.Secretaries.Where(x => x.Id == selectedSecretaryId).Single();
            s.Name = name;
            s.Address = address;
            s.Username = username;
            s.Password = password;
            context.SaveChanges();

            txtSecName.Clear();
            txtSecAddress.Clear();
            txtSecUsername.Clear();
            txtSecPassword.Clear();
            selectedSecretaryId = 0;
            LoadSecretaries();
            MessageBox.Show("Secretary updated successfully");
        }

        private void btnAddTrainer_Click(object sender, EventArgs e)
        {
            string name = txtTrName.Text;
            string address = txtTrAddress.Text;

            if (name == "" || address == "" || txtTrSalary.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            decimal salary;
            try
            {
                salary = Convert.ToDecimal(txtTrSalary.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Salary must be a number");
                return;
            }

            using var context = new TCMSContext();

            Trainer newTrainer = new Trainer() { Name = name, Address = address, Salary = salary };
            context.Trainers.Add(newTrainer);
            context.SaveChanges();

            txtTrName.Clear();
            txtTrAddress.Clear();
            txtTrSalary.Clear();
            selectedTrainerId = 0;
            LoadTrainers();
            MessageBox.Show("Trainer added successfully");
        }

        private void dgvTrainers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvTrainers.Rows[e.RowIndex];
            selectedTrainerId = Convert.ToInt32(row.Cells["Id"].Value);
            txtTrName.Text = row.Cells["Name"].Value.ToString();
            txtTrAddress.Text = row.Cells["Address"].Value.ToString();
            txtTrSalary.Text = row.Cells["Salary"].Value.ToString();
            LoadTrainerCourses(selectedTrainerId);
        }

        private void btnUpdateTrainer_Click(object sender, EventArgs e)
        {
            if (selectedTrainerId == 0)
            {
                MessageBox.Show("Select a trainer from the table first");
                return;
            }

            string name = txtTrName.Text;
            string address = txtTrAddress.Text;

            if (name == "" || address == "" || txtTrSalary.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            decimal salary;
            try
            {
                salary = Convert.ToDecimal(txtTrSalary.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Salary must be a number");
                return;
            }

            using var context = new TCMSContext();

            Trainer t = context.Trainers.Where(x => x.Id == selectedTrainerId).Single();
            t.Name = name;
            t.Address = address;
            t.Salary = salary;
            context.SaveChanges();

            txtTrName.Clear();
            txtTrAddress.Clear();
            txtTrSalary.Clear();
            selectedTrainerId = 0;
            LoadTrainers();
            MessageBox.Show("Trainer updated successfully");
        }

        private void btnDeleteTrainer_Click(object sender, EventArgs e)
        {
            if (selectedTrainerId == 0)
            {
                MessageBox.Show("Select a trainer from the table first");
                return;
            }

            using var context = new TCMSContext();

            Trainer t = context.Trainers.Where(x => x.Id == selectedTrainerId).Single();
            context.Entry(t).Collection(x => x.Courses).Load();

            if (t.Courses.Count() > 0)
            {
                MessageBox.Show("Cannot delete this trainer because he has courses");
                return;
            }

            context.Trainers.Remove(t);
            context.SaveChanges();

            txtTrName.Clear();
            txtTrAddress.Clear();
            txtTrSalary.Clear();
            selectedTrainerId = 0;
            LoadTrainers();
            MessageBox.Show("Trainer deleted successfully");

        }

        private void btnSearchTrainer_Click(object sender, EventArgs e)
        {
            string text = txtTrainerSearch.Text;

            using var context = new TCMSContext();
            var r = context.Trainers
                .Where(t => t.Name.Contains(text))
                .Select(t => new { t.Id, t.Name, t.Address, t.Salary })
                .ToList();
            dgvTrainers.DataSource = r;
        }

        private void btnAddCourse_Click(object sender, EventArgs e)
        {
            string title = txtCrsTitle.Text;
            string description = txtCrsDescription.Text;

            if (title == "" || description == "" || txtCrsFee.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            if (cmbCrsTrainer.SelectedValue == null)
            {
                MessageBox.Show("Please add a trainer first");
                return;
            }

            decimal fee;
            try
            {
                fee = Convert.ToDecimal(txtCrsFee.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Fee must be a number");
                return;
            }

            int trainerId = Convert.ToInt32(cmbCrsTrainer.SelectedValue);

            using var context = new TCMSContext();

            Course newCourse = new Course() { Title = title, Description = description, Fee = fee, TrainerId = trainerId };
            context.Courses.Add(newCourse);
            context.SaveChanges();

            txtCrsTitle.Clear();
            txtCrsDescription.Clear();
            txtCrsFee.Clear();
            selectedCourseId = 0;
            LoadCourses();
            MessageBox.Show("Course added successfully");
        }

        private void dgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvCourses.Rows[e.RowIndex];
            selectedCourseId = Convert.ToInt32(row.Cells["CourseId"].Value);
            txtCrsTitle.Text = row.Cells["Title"].Value.ToString();
            txtCrsDescription.Text = row.Cells["Description"].Value.ToString();
            txtCrsFee.Text = row.Cells["Fee"].Value.ToString();

            using var context = new TCMSContext();
            Course c = context.Courses.Where(x => x.CourseId == selectedCourseId).Single();
            cmbCrsTrainer.SelectedValue = c.TrainerId;
        }

        private void btnUpdateCourse_Click(object sender, EventArgs e)
        {
            if (selectedCourseId == 0)
            {
                MessageBox.Show("Select a course from the table first");
                return;
            }

            string title = txtCrsTitle.Text;
            string description = txtCrsDescription.Text;

            if (title == "" || description == "" || txtCrsFee.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            decimal fee;
            try
            {
                fee = Convert.ToDecimal(txtCrsFee.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Fee must be a number");
                return;
            }

            int trainerId = Convert.ToInt32(cmbCrsTrainer.SelectedValue);

            using var context = new TCMSContext();

            Course c = context.Courses.Where(x => x.CourseId == selectedCourseId).Single();
            c.Title = title;
            c.Description = description;
            c.Fee = fee;
            c.TrainerId = trainerId;
            context.SaveChanges();

            txtCrsTitle.Clear();
            txtCrsDescription.Clear();
            txtCrsFee.Clear();
            selectedCourseId = 0;
            LoadCourses();
            MessageBox.Show("Course updated successfully");
        }

        private void btnDeleteCourse_Click(object sender, EventArgs e)
        {
            if (selectedCourseId == 0)
            {
                MessageBox.Show("Select a course from the table first");
                return;
            }

            using var context = new TCMSContext();

            Course c = context.Courses.Where(x => x.CourseId == selectedCourseId).Single();
            context.Entry(c).Collection(x => x.Registrations).Load();
            context.Entry(c).Collection(x => x.TrainingGroups).Load();

            if (c.Registrations.Count() > 0 || c.TrainingGroups.Count() > 0)
            {
                MessageBox.Show("Cannot delete this course because it has registrations or training groups");
                return;
            }

            context.Courses.Remove(c);
            context.SaveChanges();

            txtCrsTitle.Clear();
            txtCrsDescription.Clear();
            txtCrsFee.Clear();
            selectedCourseId = 0;
            LoadCourses();
            MessageBox.Show("Course deleted successfully");
        }

        private void btnSearchCourse_Click(object sender, EventArgs e)
        {
            string text = txtCourseSearch.Text;

            using var context = new TCMSContext();
            var courses = context.Courses
                .Include(c => c.Trainer)
                .Where(c => c.Title.Contains(text))
                .ToList();

            var r = courses
                .Select(c => new { c.CourseId, c.Title, c.Description, c.Fee, TrainerName = c.Trainer.Name })
                .ToList();
            dgvCourses.DataSource = r;
        }

        private void btnRegPerCourse_Click(object sender, EventArgs e)
        {
            using var context = new TCMSContext();
            var r = context.Courses
                .Select(c => new { c.CourseId, c.Title, RegisteredTrainees = c.Registrations.Count() })
                .ToList();
            lblReportTitle.Text = "Registered trainees per course";
            dgvReports.DataSource = r;
        }

        private void btnPayPerCourse_Click(object sender, EventArgs e)
        {
            using var context = new TCMSContext();
            var r = context.Courses
                .Select(c => new { c.CourseId, c.Title, TotalPayments = context.Payments.Where(p => p.CourseId == c.CourseId).Sum(p => p.Amount) })
                .ToList();
            lblReportTitle.Text = "Total payments per course";
            dgvReports.DataSource = r;
        }

        private void btnTopCourse_Click(object sender, EventArgs e)
        {
            using var context = new TCMSContext();
            var counts = context.Courses
                .Select(c => new { c.CourseId, c.Title, RegisteredTrainees = c.Registrations.Count() })
                .ToList();

            lblReportTitle.Text = "Most registered course";

            if (counts.Count() == 0)
            {
                dgvReports.DataSource = null;
                MessageBox.Show("There are no courses yet");
                return;
            }

            int max = counts.Max(x => x.RegisteredTrainees);

            if (max == 0)
            {
                dgvReports.DataSource = null;
                MessageBox.Show("There are no registrations yet");
                return;
            }

            var r = counts.Where(x => x.RegisteredTrainees == max).ToList();
            dgvReports.DataSource = r;
        }
    }
}
