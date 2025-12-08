using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _25_11_10
{
    public partial class OrderSearchForm : Form
    {
        private string connStr = "server=223.130.151.111;port=3306;database=s5973181;uid=s5973181;pwd=s5973181;";

        public OrderSearchForm()
        {
            InitializeComponent();
        }

        private void OrderSearchForm_Load(object sender, EventArgs e)
        {
            // 기본값: 오늘 00:00 ~ 지금
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Now;
        }

        // [검색 버튼 클릭] - 시간 범위 내 주문 목록 로드
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        // [주문 목록 로드] - order_id / 시간 / 유저 / 총잔수 / 총금액 / 상태
        private void LoadOrders()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        order_id,
                        MIN(sale_time)               AS order_time,
                        user_id,
                        SUM(amount)                  AS total_amount,
                        SUM(amount * price)          AS total_price,
                        CASE 
                            WHEN MIN(status) = 'CANCELED' THEN 'CANCELED'
                            ELSE 'NORMAL'
                        END AS status
                    FROM salesTBL
                    WHERE sale_time BETWEEN @from AND @to
                    GROUP BY order_id, user_id
                    HAVING status = 'NORMAL'  
                    ORDER BY order_time DESC;";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@from", dtpFrom.Value);
                    cmd.Parameters.AddWithValue("@to", dtpTo.Value);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvOrders.DataSource = dt;
                }
            }
        }

        // [주문 목록에서 행 선택 시 상세 보기]
        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
                return;

            object oidObj = dgvOrders.CurrentRow.Cells["order_id"].Value;
            if (oidObj == null || oidObj == DBNull.Value)
                return;

            int orderId = Convert.ToInt32(oidObj);
            LoadOrderDetails(orderId);
        }

        // [선택된 주문의 상세 로드]
        private void LoadOrderDetails(int orderId)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
                    SELECT
                        s.sale_id,
                        c.coffee_name,
                        s.amount,
                        s.price,
                        (s.amount * s.price) AS line_total,
                        s.status,
                        s.sale_time
                    FROM salesTBL s
                    JOIN coffeeTBL c ON s.coffee_id = c.coffee_id
                    WHERE s.order_id = @oid
                        AND s.status = 'NORMAL'
                    ORDER BY s.sale_id;";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@oid", orderId);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvOrderDetails.DataSource = dt;
                }
            }
        }

        // [주문 취소 버튼] - status='CANCELED'로 변경
        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            // 0) 어떤 주문을 취소할지 order_id 가져오기
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("취소할 주문을 선택하세요.");
                return;
            }

            object oidObj = dgvOrders.CurrentRow.Cells["order_id"].Value;
            if (oidObj == null || oidObj == DBNull.Value)
            {
                MessageBox.Show("유효한 주문이 아닙니다.");
                return;
            }

            int orderId = Convert.ToInt32(oidObj);

            var result = MessageBox.Show(
                $"주문번호 {orderId} 를 취소하시겠습니까?",
                "주문 취소",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            // 1) 여기부터 네가 가져온 트랜잭션 코드 넣기
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // (1) 해당 주문의 행들을 취소 테이블에 먼저 복사
                        string insertSql = @"
                    INSERT INTO salesCancelTBL
                        (sale_id, order_id, user_id, coffee_id, amount, price, sale_time, cancel_time)
                    SELECT
                        sale_id, order_id, user_id, coffee_id, amount, price, sale_time, NOW()
                    FROM salesTBL
                    WHERE order_id = @oid;";

                        using (MySqlCommand cmd = new MySqlCommand(insertSql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@oid", orderId);
                            cmd.ExecuteNonQuery();
                        }

                        // (2) 그 다음에 원본 테이블에서 해당 주문 삭제
                        string deleteSql = "DELETE FROM salesTBL WHERE order_id = @oid;";
                        using (MySqlCommand cmd = new MySqlCommand(deleteSql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@oid", orderId);
                            cmd.ExecuteNonQuery();
                        }

                        // (3) 둘 다 성공하면 커밋
                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        // 하나라도 실패하면 롤백
                        tran.Rollback();
                        MessageBox.Show("주문 취소 중 오류: " + ex.Message);
                        return;
                    }
                }
            }

            MessageBox.Show("주문이 취소되었습니다.");

            // 2) 그리드 갱신 (위/아래 전부 다시 로드)
            LoadOrders();
            LoadOrderDetails(orderId);
        }
    }
}