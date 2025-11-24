using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _25_11_10
{
    public partial class AdminLogin : Form
    {
        private bool _isLoginSuccess = false;

        public AdminLogin()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void f_login_btn_Click(object sender, EventArgs e)
        {
            string add = "223.130.151.111";
            string port_str = "3306";
            int port = int.Parse(port_str);
            string db = "s5973181";
            string id = DbIdBox.Text;
            string password = DbPwBox.Text;

            var dbconnector = new DBConnector(add, port, db, id, password);

            if (dbconnector.ConectionTest() == true)
            {
                _isLoginSuccess = true;
                state_Label.Text = "로그인에 성공하였습니다.";
                go_to_Form1_btn.Enabled = true;   // ✅ 관리페이지 버튼 활성화
            }
            else
            {
                _isLoginSuccess = false;
                state_Label.Text = "로그인에 실패하였습니다.";
                go_to_Form1_btn.Enabled = false;  // 실패 시 비활성화
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            _isLoginSuccess = false;
            state_Label.Text = "로그인을 해주세요.";
            go_to_Form1_btn.Enabled = false;      // 처음엔 비활성화
        }

        private void state_Label_Click(object sender, EventArgs e)
        {
            if (_isLoginSuccess)
            {
                state_Label.Text = "로그인에 성공하였습니다.";
            }
            else
            {
                state_Label.Text = "로그인에 실패하였습니다.";
            }
        }

        private void go_to_Form1_btn_Click(object sender, EventArgs e)
        {
            if (_isLoginSuccess == false)
            {
                MessageBox.Show("먼저 로그인을 성공해야 Form1으로 이동할 수 있습니다.");
                return;
            }

            Form1 form1 = new Form1();
            form1.FormClosed += (s, args) => this.Close();
            form1.Show();
            this.Hide();
        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void 메뉴MToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void 로그아웃OToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. 로그인 상태를 false로 변경
            _isLoginSuccess = false;

            // 2. 관리자 페이지 버튼 비활성화
            go_to_Form1_btn.Enabled = false;

            // 3. 상태 라벨에 로그아웃 표시
            state_Label.Text = "로그아웃 되었습니다. 다시 로그인 해주세요.";

            // 4. (선택) 아이디/비밀번호 입력창 초기화
            DbIdBox.Text = string.Empty;
            DbPwBox.Text = string.Empty;
        }

        private void logout_state_label_Click(object sender, EventArgs e)
        {
            logout_state_label.Text = "로그아웃 하셨습니다.";
        }
    }
}