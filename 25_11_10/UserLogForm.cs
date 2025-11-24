using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _25_11_10
{
    public partial class UserLogForm : Form
    {
        // Form1과 같은 연결문자열 사용
        private string connStr = "server=223.130.151.111;port=3306;database=s5973181;uid=s5973181;pwd=s5973181;";

        public UserLogForm()
        {
            InitializeComponent();
        }

        // 폼이 켜질 때 userLogTBL 내용을 전부 DataGridView에 뿌린다
        private void UserLogForm_Load(object sender, EventArgs e)
        {
            LoadLogData();
        }

        private void LoadLogData()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        log_id      AS '로그ID',
                        user_id     AS '유저ID',
                        login_time  AS '로그인시간',
                        logout_time AS '로그아웃시간'
                    FROM userLogTBL
                    ORDER BY log_id DESC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvUserLog.DataSource = dt;
                }
            }
        }
    }
}