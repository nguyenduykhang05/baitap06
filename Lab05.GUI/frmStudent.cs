using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Lab05.BUS;
using Lab05.DAL;

namespace Lab05.GUI
{
    public partial class frmStudent : Form
    {
        StudentService studentService = new StudentService();
        FacultyService facultyService = new FacultyService();

        string selectedImagePath = null;
        string currentStudentId = null;

        public frmStudent()
        {
            InitializeComponent();
        }

        private void frmStudent_Load(object sender, EventArgs e)
        {
            setGridViewStyle(dgvStudent);

            cmbFaculty.DataSource = facultyService.GetAll();
            cmbFaculty.DisplayMember = "FacultyName";
            cmbFaculty.ValueMember = "FacultyID";

            LoadStudents();
        }

        // ================= LOAD =================
        private void LoadStudents()
        {
            var list = chkUnregisterMajor.Checked
                ? studentService.GetAllHasNoMajor()
                : studentService.GetAll();

            BindGrid(list);
        }

        // ================= GRID =================
        private void BindGrid(List<Student> list)
        {
            dgvStudent.Rows.Clear();
            foreach (var s in list)
            {
                int r = dgvStudent.Rows.Add();
                dgvStudent.Rows[r].Cells["colMSSV"].Value = s.StudentID;
                dgvStudent.Rows[r].Cells["colHoTen"].Value = s.FullName;
                dgvStudent.Rows[r].Cells["colKhoa"].Value = s.Faculty?.FacultyName;
                dgvStudent.Rows[r].Cells["colDTB"].Value = s.AverageScore;
                dgvStudent.Rows[r].Cells["colChuyenNganh"].Value = s.Major?.Name;

                // CỘT ẨN
                dgvStudent.Rows[r].Cells["colFacultyID"].Value = s.FacultyID;
                dgvStudent.Rows[r].Cells["colAvatar"].Value = s.Avatar;
            }
        }

        private void chkUnregisterMajor_CheckedChanged(object sender, EventArgs e)
        {
            LoadStudents();
        }

        // ================= ADD / UPDATE =================
        private void btnAddUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Nhập MSSV và Họ tên");
                return;
            }

            Student s = new Student
            {
                StudentID = txtStudentID.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                FacultyID = (int)cmbFaculty.SelectedValue,
                AverageScore = double.Parse(txtAvg.Text),
                MajorID = null
            };

            if (!string.IsNullOrEmpty(selectedImagePath))
            {
                string ext = Path.GetExtension(selectedImagePath);
                string imgName = s.StudentID + ext;

                string folder = Path.Combine(
                    Directory.GetParent(Application.StartupPath).Parent.Parent.FullName,
                    "Images");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                File.Copy(selectedImagePath, Path.Combine(folder, imgName), true);
                s.Avatar = imgName;
            }

            studentService.InsertUpdate(s);
            LoadStudents();
            ClearForm();
        }

        // ================= DELETE =================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentStudentId == null) return;

            studentService.Delete(currentStudentId);
            LoadStudents();
            ClearForm();
        }

        // ================= GRID CLICK =================
        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvStudent.Rows[e.RowIndex];
            currentStudentId = row.Cells["colMSSV"].Value.ToString();

            txtStudentID.Text = currentStudentId;
            txtFullName.Text = row.Cells["colHoTen"].Value.ToString();
            txtAvg.Text = row.Cells["colDTB"].Value.ToString();

            cmbFaculty.SelectedValue = row.Cells["colFacultyID"].Value;

            ShowAvatar(row.Cells["colAvatar"].Value?.ToString());
        }

        // ================= AVATAR =================
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image|*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;
                picAvatar.Image = Image.FromFile(selectedImagePath);
            }
        }

        private void ShowAvatar(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                picAvatar.Image = null;
                return;
            }

            string path = Path.Combine(
                Directory.GetParent(Application.StartupPath).Parent.Parent.FullName,
                "Images", name);

            if (File.Exists(path))
                picAvatar.Image = Image.FromFile(path);
            else
                picAvatar.Image = null;
        }

        // ================= CLEAR =================
        private void ClearForm()
        {
            txtStudentID.Clear();
            txtFullName.Clear();
            txtAvg.Clear();
            cmbFaculty.SelectedIndex = 0;
            picAvatar.Image = null;
            selectedImagePath = null;
            currentStudentId = null;
        }

        public void setGridViewStyle(DataGridView dg)
        {
            dg.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dg.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
        }

        private void txtStudentID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}