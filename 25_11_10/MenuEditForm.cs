using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _25_11_10
{
    public partial class MenuEditForm : Form
    {
        // [DB 연결 문자열]
        // - 메뉴 수정/삭제 시 사용할 MySQL 연결 정보
        private string connStr = "server=223.130.151.111;port=3306;database=s5973181;uid=s5973181;pwd=s5973181;";

        public MenuEditForm()
        {
            InitializeComponent();
        }

        // [폼 로드 이벤트]
        // - 폼이 열릴 때 DB에서 커피 메뉴 목록을 읽어와 DataGridView에 표시
        private void MenuEditForm_Load(object sender, EventArgs e)
        {
            LoadCoffeeList();
        }

        // [메뉴 목록 로드 모듈]
        // - coffeeTBL 에서 coffee_id, coffee_name, price 컬럼을 읽어와 DataGridView에 바인딩
        // - 컬럼 헤더 텍스트 및 읽기 전용 여부 설정
        private void LoadCoffeeList()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string sql = "SELECT coffee_id, coffee_name, price FROM coffeeTBL ORDER BY coffee_id";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvCoffee.DataSource = dt;

                // 컬럼 헤더 텍스트 설정
                dgvCoffee.Columns["coffee_id"].HeaderText = "ID";
                dgvCoffee.Columns["coffee_name"].HeaderText = "메뉴명";
                dgvCoffee.Columns["price"].HeaderText = "가격";

                // PK(ID)는 사용자가 수정하지 못하도록 읽기 전용 처리
                dgvCoffee.Columns["coffee_id"].ReadOnly = true;
            }
        }

        // [저장 버튼 클릭 모듈]
        // - DataGridView(DataTable)에 반영된 변경 사항(수정된 행들)을 DB에 UPDATE
        // - 메뉴명(coffee_name), 가격(price) 둘 다 수정 가능
        // - 수정 완료 후 다시 목록을 로드하고, 메인 폼의 메뉴 버튼도 갱신
        private void btnSave_Click(object sender, EventArgs e)
        {
            DataTable dt = dgvCoffee.DataSource as DataTable;
            if (dt == null)
            {
                MessageBox.Show("수정할 데이터가 없습니다.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                // DataTable의 각 행을 확인하여 변경된 행만 UPDATE
                foreach (DataRow row in dt.Rows)
                {
                    if (row.RowState == DataRowState.Modified)
                    {
                        int coffeeId = Convert.ToInt32(row["coffee_id"]);
                        string coffeeName = row["coffee_name"].ToString().Trim();

                        // 가격 컬럼이 숫자인지 검사
                        if (!int.TryParse(row["price"].ToString(), out int price))
                        {
                            MessageBox.Show($"ID {coffeeId} 의 가격이 숫자가 아닙니다.");
                            continue;
                        }

                        string sql = @"
                            UPDATE coffeeTBL
                            SET coffee_name = @name,
                                price       = @price
                            WHERE coffee_id = @id";

                        using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@name", coffeeName);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@id", coffeeId);

                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            MessageBox.Show("메뉴가 성공적으로 수정되었습니다.");

            // 변경 내용을 다시 읽어 화면 갱신
            LoadCoffeeList();

            // 메인 폼(Form1)의 메뉴 버튼도 갱신 (Owner로 설정되어 있을 때만)
            if (this.Owner is Form1 mainForm)
            {
                mainForm.LoadCoffeeButtons();
            }
        }

        // [삭제 버튼 클릭 모듈]
        // - DataGridView에서 선택한 행(들)에 해당하는 커피 메뉴를 DB에서 삭제
        // - 기본 메뉴(예: ID 1,2,3)는 삭제 불가하게 제한
        // - 삭제 후 다시 목록을 로드하고, 메인 폼 메뉴 버튼도 갱신
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 삭제 대상이 선택되지 않은 경우
            if (dgvCoffee.SelectedRows.Count == 0)
            {
                MessageBox.Show("삭제할 메뉴를 선택하세요.");
                return;
            }

            // 삭제 의사 재확인
            DialogResult dr = MessageBox.Show(
                "선택한 메뉴를 삭제하시겠습니까?",
                "메뉴 삭제",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr != DialogResult.Yes)
                return;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                foreach (DataGridViewRow dgvr in dgvCoffee.SelectedRows)
                {
                    // 새 행(입력용 마지막 줄)은 무시
                    if (dgvr.IsNewRow)
                        continue;

                    object idObj = dgvr.Cells["coffee_id"].Value;
                    if (idObj == null)
                        continue;

                    int coffeeId = Convert.ToInt32(idObj);

                    // 기본 메뉴(예: 1,2,3)는 삭제 불가 처리 (원하면 조건 변경 가능)
                    if (coffeeId == 1 || coffeeId == 2 || coffeeId == 3)
                    {
                        MessageBox.Show($"기본 메뉴(ID {coffeeId})는 삭제할 수 없습니다.");
                        continue;
                    }

                    string sql = "DELETE FROM coffeeTBL WHERE coffee_id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", coffeeId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show("선택한 메뉴가 삭제되었습니다.");

            // 삭제 후 다시 목록을 로드하여 화면 갱신
            LoadCoffeeList();

            // 메인 폼(Form1)의 메뉴 버튼도 갱신
            if (this.Owner is Form1 mainForm)
            {
                mainForm.LoadCoffeeButtons();
            }
        }
    }
}
