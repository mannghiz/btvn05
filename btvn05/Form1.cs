using btvn05.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace btvn05
{
    public partial class Form1 : Form
    {
        // Khởi tạo Context để quản lý CSDL
        StudentContextDB context = new StudentContextDB();

        public Form1()
        {
            InitializeComponent();
        }

        // 1. Sự kiện Form Load: Tải dữ liệu khi mở phần mềm
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Lấy danh sách Khoa và Sinh viên từ CSDL
                List<Faculty> listFalcultys = context.Faculties.ToList();
                List<Student> listStudent = context.Students.ToList();

                FillFalcultyCombobox(listFalcultys);
                BindGrid(listStudent);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
            }
        }

        // Hàm đổ dữ liệu vào ComboBox Khoa
        private void FillFalcultyCombobox(List<Faculty> listFalcultys)
        {
            this.cmbFaculty.DataSource = listFalcultys;
            this.cmbFaculty.DisplayMember = "FacultyName"; // Tên hiển thị
            this.cmbFaculty.ValueMember = "FacultyID";     // Giá trị ngầm định
        }

        // Hàm đổ dữ liệu vào DataGridView
        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;

                // Hiển thị tên Khoa (kiểm tra null để tránh lỗi)
                if (item.Faculty != null)
                    dgvStudent.Rows[index].Cells[2].Value = item.Faculty.FacultyName;

                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore;
            }
        }

        // Hàm xóa trắng các ô nhập liệu
        private void ResetForm()
        {
            txtStudentID.Clear();
            txtFullName.Clear();
            txtAverageScore.Clear();
            cmbFaculty.SelectedIndex = 0;
        }

        // Hàm kiểm tra thông tin nhập vào (Validate)
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text) || string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtAverageScore.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtStudentID.Text.Length != 10)
            {
                MessageBox.Show("Mã số sinh viên phải có 10 kí tự!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            float score;
            if (!float.TryParse(txtAverageScore.Text, out score))
            {
                MessageBox.Show("Điểm trung bình phải là số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // 2. Nút THÊM
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                // Kiểm tra mã sinh viên đã tồn tại chưa
                Student dbStudent = context.Students.FirstOrDefault(p => p.StudentID == txtStudentID.Text);
                if (dbStudent != null)
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!", "Thông báo");
                    return;
                }

                // Tạo đối tượng sinh viên mới
                Student s = new Student();
                s.StudentID = txtStudentID.Text;
                s.FullName = txtFullName.Text;
                s.AverageScore = float.Parse(txtAverageScore.Text);
                s.FacultyID = int.Parse(cmbFaculty.SelectedValue.ToString());

                // Lưu vào CSDL
                context.Students.Add(s);
                context.SaveChanges();

                // Cập nhật lại giao diện
                BindGrid(context.Students.ToList());
                MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo");
                ResetForm();
            }
        }

        // 3. Nút SỬA
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                // Tìm sinh viên cần sửa theo Mã SV
                Student dbUpdate = context.Students.FirstOrDefault(p => p.StudentID == txtStudentID.Text);

                if (dbUpdate != null)
                {
                    dbUpdate.FullName = txtFullName.Text;
                    dbUpdate.AverageScore = float.Parse(txtAverageScore.Text);
                    dbUpdate.FacultyID = int.Parse(cmbFaculty.SelectedValue.ToString());

                    context.SaveChanges(); // Lưu thay đổi xuống DB

                    BindGrid(context.Students.ToList());
                    MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo");
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy MSSV cần sửa!", "Thông báo");
                }
            }
        }

        // 4. Nút XÓA
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Student dbDelete = context.Students.FirstOrDefault(p => p.StudentID == txtStudentID.Text);

            if (dbDelete != null)
            {
                DialogResult result = MessageBox.Show($"Bạn có muốn xóa sinh viên mã {dbDelete.StudentID}?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    context.Students.Remove(dbDelete);
                    context.SaveChanges();

                    ResetForm();
                    BindGrid(context.Students.ToList());
                    MessageBox.Show("Xóa sinh viên thành công!", "Thông báo");
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy MSSV cần xóa!", "Thông báo");
            }
        }

        // 5. Nút THOÁT
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 6. Sự kiện Click vào bảng -> Hiển thị lên các ô nhập liệu
        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudent.Rows[e.RowIndex];

                txtStudentID.Text = row.Cells[0].Value.ToString();
                txtFullName.Text = row.Cells[1].Value.ToString();
                cmbFaculty.Text = row.Cells[2].Value.ToString(); // Hiển thị tên khoa
                txtAverageScore.Text = row.Cells[3].Value.ToString();
            }
        }
    }
}