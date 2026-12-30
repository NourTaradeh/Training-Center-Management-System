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
    public partial class SecretaryForm : Form
    {
        private int selectedTraineeId = 0;
        private int selectedGroupId = 0;
        private int allocTraineeId = 0;
        private int allocGroupId = 0;
        public SecretaryForm()
        {
            InitializeComponent();
            LoadTrainees();
            LoadGroupCourses();
            LoadRegCourses();
            LoadAllocCourses();
            LoadPayCourses();
        }
        private void LoadTrainees()
        {
            using var context = new TCMSContext();
            var r = context.Trainees
                .Select(t => new { t.Id, t.Name, t.Address, t.Phone })
                .ToList();
            dgvTrainees.DataSource = r;
            dgvTraineeCourses.DataSource = null;
            LoadRegTrainees();
            LoadPayTrainees();
        }
        private void LoadTraineeCourses(int traineeId)  
        {
            using var context = new TCMSContext();
            var registrations = context.Registrations
                .Include(x => x.Course)
                .Where(x => x.TraineeId == traineeId)
                .ToList();

            var r = registrations
                .Select(x => new { x.CourseId, x.Course.Title, x.Course.Fee, x.RegistrationDate })
                .ToList();
            dgvTraineeCourses.DataSource = r;
        }
        private void LoadGroupCourses()
        {
            using var context = new TCMSContext();
            var courses = context.Courses
                .Select(c => new { c.CourseId, c.Title })
                .ToList();
            cmbGroupCourse.DataSource = courses;
            cmbGroupCourse.DisplayMember = "Title";
            cmbGroupCourse.ValueMember = "CourseId";
        }
        private void LoadGroups(int courseId)
        {
            using var context = new TCMSContext();
            var r = context.TrainingGroups
                .Where(g => g.CourseId == courseId)
                .Select(g => new { g.GroupId, CourseTitle = g.Course.Title, g.Time, g.Room })
                .ToList();
            dgvGroups.DataSource = r;
            selectedGroupId = 0;
        }
        private void LoadRegCourses()
        {
            using var context = new TCMSContext();
            var courses = context.Courses
                .Select(c => new { c.CourseId, c.Title })
                .ToList();
            cmbRegCourse.DataSource = courses;
            cmbRegCourse.DisplayMember = "Title";
            cmbRegCourse.ValueMember = "CourseId";
        }
        private void LoadRegTrainees()
        {
            using var context = new TCMSContext();
            var trainees = context.Trainees
                .Select(t => new { t.Id, t.Name })
                .ToList();
            cmbRegTrainee.DataSource = trainees;
            cmbRegTrainee.DisplayMember = "Name";
            cmbRegTrainee.ValueMember = "Id";
        }
        private void LoadRegistered(int courseId)
        {
            using var context = new TCMSContext();
            var registrations = context.Registrations
                .Include(x => x.Trainee)
                .Where(x => x.CourseId == courseId)
                .ToList();

            var r = registrations
                .Select(x => new { x.TraineeId, x.Trainee.Name, x.Trainee.Phone, x.RegistrationDate })
                .ToList();
            dgvRegistered.DataSource = r;
        }
        private void LoadAllocCourses()
        {
            using var context = new TCMSContext();
            var courses = context.Courses
                .Select(c => new { c.CourseId, c.Title })
                .ToList();
            cmbAllocCourse.DataSource = courses;
            cmbAllocCourse.DisplayMember = "Title";
            cmbAllocCourse.ValueMember = "CourseId";
        }
        private void LoadAllocation(int courseId)
        {
            using var context = new TCMSContext();

            var unassigned = context.Registrations
                .Where(x => x.CourseId == courseId && !x.Trainee.TrainingGroups.Any(g => g.CourseId == courseId))
                .Select(x => new { x.TraineeId, x.Trainee.Name, x.Trainee.Phone })
                .ToList();
            dgvUnassigned.DataSource = unassigned;

            var groups = context.TrainingGroups
                .Where(g => g.CourseId == courseId)
                .Select(g => new { g.GroupId, g.Time, g.Room, TraineesCount = g.Trainees.Count() })
                .ToList();
            dgvAllocGroups.DataSource = groups;

            dgvGroupTrainees.DataSource = null;
            dgvTraineeGroups.DataSource = null;
            allocTraineeId = 0;
            allocGroupId = 0;
        }
        private void LoadGroupTrainees(int groupId)
        {
            using var context = new TCMSContext();
            TrainingGroup group = context.TrainingGroups
                .Include(g => g.Trainees)
                .Where(g => g.GroupId == groupId)
                .Single();

            var r = group.Trainees
                .Select(t => new { TraineeId = t.Id, t.Name, t.Phone })
                .ToList();
            dgvGroupTrainees.DataSource = r;
        }
        private void LoadTraineeGroups(int traineeId)
        {
            using var context = new TCMSContext();
            var r = context.TrainingGroups
                .Where(g => g.Trainees.Any(t => t.Id == traineeId))
                .Select(g => new { CourseTitle = g.Course.Title, g.Time, g.Room })
                .ToList();
            dgvTraineeGroups.DataSource = r;
        }
        private void LoadPayTrainees()
        {
            using var context = new TCMSContext();
            var trainees = context.Trainees
                .Select(t => new { t.Id, t.Name })
                .ToList();
            cmbPayTrainee.DataSource = trainees;
            cmbPayTrainee.DisplayMember = "Name";
            cmbPayTrainee.ValueMember = "Id";
        }

        private void LoadPayCourses()
        {
            using var context = new TCMSContext();
            var courses = context.Courses
                .Select(c => new { c.CourseId, c.Title })
                .ToList();
            cmbPayCourse.DataSource = courses;
            cmbPayCourse.DisplayMember = "Title";
            cmbPayCourse.ValueMember = "CourseId";
        }
        private void LoadPayments(int traineeId, int courseId)
        {
            using var context = new TCMSContext();
            Registration reg = context.Registrations
                .Include(x => x.Course)
                .Include(x => x.Payments)
                .Where(x => x.TraineeId == traineeId && x.CourseId == courseId)
                .Single();

            decimal fee = reg.Course.Fee;
            decimal paid = reg.Payments.Sum(p => p.Amount);
            decimal remaining = fee - paid;

            lblFee.Text = "Course fee: " + fee;
            lblPaid.Text = "Total paid: " + paid;
            lblRemaining.Text = "Remaining: " + remaining;

            var r = reg.Payments
                .Select(p => new { p.PaymentId, p.PaymentDate, p.Amount })
                .ToList();
            dgvPayments.DataSource = r;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddTrainee_Click(object sender, EventArgs e)
        {
            string name = txtTraineeName.Text;
            string address = txtTraineeAddress.Text;
            string phone = txtTraineePhone.Text;

            if (name == "" || address == "" || phone == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            using var context = new TCMSContext();

            Trainee newTrainee = new Trainee() { Name = name, Address = address, Phone = phone };
            context.Trainees.Add(newTrainee);
            context.SaveChanges();

            txtTraineeName.Clear();
            txtTraineeAddress.Clear();
            txtTraineePhone.Clear();
            selectedTraineeId = 0;
            LoadTrainees();
            MessageBox.Show("Trainee added successfully");
        }

        private void dgvTrainees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvTrainees.Rows[e.RowIndex];
            selectedTraineeId = Convert.ToInt32(row.Cells["Id"].Value);
            txtTraineeName.Text = row.Cells["Name"].Value.ToString();
            txtTraineeAddress.Text = row.Cells["Address"].Value.ToString();
            txtTraineePhone.Text = row.Cells["Phone"].Value.ToString();
            LoadTraineeCourses(selectedTraineeId);
        }

        private void btnUpdateTrainee_Click(object sender, EventArgs e)
        {
            if (selectedTraineeId == 0)
            {
                MessageBox.Show("Select a trainee from the table first");
                return;
            }

            string name = txtTraineeName.Text;
            string address = txtTraineeAddress.Text;
            string phone = txtTraineePhone.Text;

            if (name == "" || address == "" || phone == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            using var context = new TCMSContext();

            Trainee t = context.Trainees.Where(x => x.Id == selectedTraineeId).Single();
            t.Name = name;
            t.Address = address;
            t.Phone = phone;
            context.SaveChanges();

            txtTraineeName.Clear();
            txtTraineeAddress.Clear();
            txtTraineePhone.Clear();
            selectedTraineeId = 0;
            LoadTrainees();
            MessageBox.Show("Trainee updated successfully");
        }

        private void btnSearchTrainee_Click(object sender, EventArgs e)
        {
            string text = txtTraineeSearch.Text;

            using var context = new TCMSContext();
            var r = context.Trainees
                .Where(t => t.Name.Contains(text))
                .Select(t => new { t.Id, t.Name, t.Address, t.Phone })
                .ToList();
            dgvTrainees.DataSource = r;
        }

        private void btnShowGroups_Click(object sender, EventArgs e)
        {
            if (cmbGroupCourse.SelectedValue == null)
            {
                MessageBox.Show("There are no courses yet");
                return;
            }

            int courseId = Convert.ToInt32(cmbGroupCourse.SelectedValue);
            LoadGroups(courseId);
        }

        private void btnAddGroup_Click(object sender, EventArgs e)
        {
            if (cmbGroupCourse.SelectedValue == null)
            {
                MessageBox.Show("There are no courses yet");
                return;
            }

            string time = txtGroupTime.Text;
            string room = txtGroupRoom.Text;

            if (time == "" || room == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            int courseId = Convert.ToInt32(cmbGroupCourse.SelectedValue);

            using var context = new TCMSContext();

            TrainingGroup newGroup = new TrainingGroup() { Time = time, Room = room, CourseId = courseId };
            context.TrainingGroups.Add(newGroup);
            context.SaveChanges();

            txtGroupTime.Clear();
            txtGroupRoom.Clear();
            LoadGroups(courseId);
            MessageBox.Show("Training group added successfully");
        }

        private void dgvGroups_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvGroups.Rows[e.RowIndex];
            selectedGroupId = Convert.ToInt32(row.Cells["GroupId"].Value);
            txtGroupTime.Text = row.Cells["Time"].Value.ToString();
            txtGroupRoom.Text = row.Cells["Room"].Value.ToString();
        }

        private void btnUpdateGroup_Click(object sender, EventArgs e)
        {
            if (selectedGroupId == 0)
            {
                MessageBox.Show("Select a training group from the table first");
                return;
            }

            string time = txtGroupTime.Text;
            string room = txtGroupRoom.Text;

            if (time == "" || room == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            using var context = new TCMSContext();

            TrainingGroup g = context.TrainingGroups.Where(x => x.GroupId == selectedGroupId).Single();
            g.Time = time;
            g.Room = room;
            context.SaveChanges();

            txtGroupTime.Clear();
            txtGroupRoom.Clear();
            LoadGroups(g.CourseId);
            MessageBox.Show("Training group updated successfully");
        }

        private void btnShowRegistered_Click(object sender, EventArgs e)
        {
            if (cmbRegCourse.SelectedValue == null)
            {
                MessageBox.Show("There are no courses yet");
                return;
            }

            int courseId = Convert.ToInt32(cmbRegCourse.SelectedValue);
            LoadRegistered(courseId);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (cmbRegCourse.SelectedValue == null || cmbRegTrainee.SelectedValue == null)
            {
                MessageBox.Show("Please select a course and a trainee");
                return;
            }

            int courseId = Convert.ToInt32(cmbRegCourse.SelectedValue);
            int traineeId = Convert.ToInt32(cmbRegTrainee.SelectedValue);

            using var context = new TCMSContext();

            bool exists = context.Registrations.Any(x => x.TraineeId == traineeId && x.CourseId == courseId);
            if (exists)
            {
                MessageBox.Show("This trainee is already registered in this course");
                return;
            }

            Registration newRegistration = new Registration() { TraineeId = traineeId, CourseId = courseId, RegistrationDate = dtpRegDate.Value.Date };
            context.Registrations.Add(newRegistration);
            context.SaveChanges();

            LoadRegistered(courseId);
            MessageBox.Show("Trainee registered successfully");
        }

        private void btnShowAllocation_Click(object sender, EventArgs e)
        {
            if (cmbAllocCourse.SelectedValue == null)
            {
                MessageBox.Show("There are no courses yet");
                return;
            }

            int courseId = Convert.ToInt32(cmbAllocCourse.SelectedValue);
            LoadAllocation(courseId);
        }

        private void dgvAllocGroups_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvAllocGroups.Rows[e.RowIndex];
            allocGroupId = Convert.ToInt32(row.Cells["GroupId"].Value);
            LoadGroupTrainees(allocGroupId);
        }

        private void dgvUnassigned_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvUnassigned.Rows[e.RowIndex];
            allocTraineeId = Convert.ToInt32(row.Cells["TraineeId"].Value);
            LoadTraineeGroups(allocTraineeId);
        }

        private void dgvGroupTrainees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvGroupTrainees.Rows[e.RowIndex];
            allocTraineeId = Convert.ToInt32(row.Cells["TraineeId"].Value);
            LoadTraineeGroups(allocTraineeId);
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (allocTraineeId == 0 || allocGroupId == 0)
            {
                MessageBox.Show("Select a trainee and a group first");
                return;
            }

            using var context = new TCMSContext();

            TrainingGroup group = context.TrainingGroups.Where(g => g.GroupId == allocGroupId).Single();
            Trainee trainee = context.Trainees.Where(t => t.Id == allocTraineeId).Single();
            context.Entry(trainee).Collection(t => t.TrainingGroups).Load();

            if (trainee.TrainingGroups.Any(g => g.CourseId == group.CourseId))
            {
                MessageBox.Show("This trainee is already assigned to a group of this course");
                return;
            }

            trainee.TrainingGroups.Add(group);
            context.SaveChanges();

            LoadAllocation(group.CourseId);
            MessageBox.Show("Trainee assigned successfully");
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (allocTraineeId == 0 || allocGroupId == 0)
            {
                MessageBox.Show("Select a group and a trainee first");
                return;
            }

            using var context = new TCMSContext();

            TrainingGroup group = context.TrainingGroups.Where(g => g.GroupId == allocGroupId).Single();
            Trainee trainee = context.Trainees.Where(t => t.Id == allocTraineeId).Single();
            context.Entry(trainee).Collection(t => t.TrainingGroups).Load();

            if (!trainee.TrainingGroups.Any(g => g.GroupId == allocGroupId))
            {
                MessageBox.Show("This trainee is not in the selected group");
                return;
            }

            trainee.TrainingGroups.Remove(group);
            context.SaveChanges();

            LoadAllocation(group.CourseId);
            MessageBox.Show("Trainee removed from the group successfully");
        }

        private void btnShowPayments_Click(object sender, EventArgs e)
        {
            if (cmbPayTrainee.SelectedValue == null || cmbPayCourse.SelectedValue == null)
            {
                MessageBox.Show("Please select a trainee and a course");
                return;
            }

            int traineeId = Convert.ToInt32(cmbPayTrainee.SelectedValue);
            int courseId = Convert.ToInt32(cmbPayCourse.SelectedValue);

            using var context = new TCMSContext();
            bool registered = context.Registrations.Any(x => x.TraineeId == traineeId && x.CourseId == courseId);
            if (!registered)
            {
                lblFee.Text = "Course fee:";
                lblPaid.Text = "Total paid:";
                lblRemaining.Text = "Remaining:";
                dgvPayments.DataSource = null;
                MessageBox.Show("This trainee is not registered in this course");
                return;
            }

            LoadPayments(traineeId, courseId);
        }

        private void btnAddPayment_Click(object sender, EventArgs e)
        {
            if (cmbPayTrainee.SelectedValue == null || cmbPayCourse.SelectedValue == null)
            {
                MessageBox.Show("Please select a trainee and a course");
                return;
            }

            decimal amount;
            try
            {
                amount = Convert.ToDecimal(txtPayAmount.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Amount must be a number");
                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show("Amount must be greater than zero");
                return;
            }

            int traineeId = Convert.ToInt32(cmbPayTrainee.SelectedValue);
            int courseId = Convert.ToInt32(cmbPayCourse.SelectedValue);

            using var context = new TCMSContext();

            bool registered = context.Registrations.Any(x => x.TraineeId == traineeId && x.CourseId == courseId);
            if (!registered)
            {
                MessageBox.Show("This trainee is not registered in this course");
                return;
            }

            Registration reg = context.Registrations
                .Include(x => x.Course)
                .Include(x => x.Payments)
                .Where(x => x.TraineeId == traineeId && x.CourseId == courseId)
                .Single();

            decimal remaining = reg.Course.Fee - reg.Payments.Sum(p => p.Amount);
            if (amount > remaining)
            {
                MessageBox.Show("Amount exceeds the remaining balance: " + remaining);
                return;
            }

            Payment newPayment = new Payment() { PaymentDate = dtpPayDate.Value.Date, Amount = amount, TraineeId = traineeId, CourseId = courseId };
            context.Payments.Add(newPayment);
            context.SaveChanges();

            txtPayAmount.Clear();
            LoadPayments(traineeId, courseId);
            MessageBox.Show("Payment added successfully");
        }
    }
}
