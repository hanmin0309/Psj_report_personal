
using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _25_11_10
{
    public partial class StatsForm : Form
    {
        // [DB 연결 문자열]
        // - 통계 조회 시 사용할 MySQL 연결 정보
        private string connStr = "server=223.130.151.111;port=3306;database=s5973181;uid=s5973181;pwd=s5973181;";

        public StatsForm()
        {
            InitializeComponent();
        }

        // [폼 로드 이벤트]
        // - 기본 날짜를 오늘로 설정
        // - 통계 종류 콤보박스 기본 선택값 지정
        // - 초기 통계 로드
        private void StatsForm_Load(object sender, EventArgs e)
        {
            dtpStatDate.Value = DateTime.Today;

            // 콤보박스에 항목이 있는 경우 첫 번째 항목 기본 선택
            if (cmbStatType.Items.Count > 0)
                cmbStatType.SelectedIndex = 0;

            LoadStats();
        }

        // [통계 조회 핵심 모듈]
        // - cmbStatType 선택값과 dtpStatDate 값을 기준으로
        //   salesTBL / coffeeTBL 에서 집계 쿼리를 수행하고
        //   결과를 DataGridView(dgvStats)에 바인딩
        //
        // 지원하는 통계 유형:
        //  1) "사용자별 일일 판매량/액"
        //  2) "커피별 일일 판매량/액"
        //  3) "커피별 월별 판매량/액"
        private void LoadStats()
        {
            // 통계 종류가 선택되어 있지 않으면 아무 것도 하지 않음
            if (cmbStatType.SelectedItem == null)
                return;

            string selected = cmbStatType.SelectedItem.ToString();
            DateTime dt = dtpStatDate.Value.Date;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string sql = "";
                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = conn;

                // 1) 사용자별 일일 판매량/판매액
                if (selected == "사용자별 일일 판매량/액")
                {
                    sql = @"
                            SELECT 
                                user_id AS '사용자',
                                SUM(amount) AS '일일_판매량',
                                SUM(amount * price)  AS '일일_판매액'
                            FROM salesTBL
                            WHERE DATE(sale_time) = @date
                                AND status = 'NORMAL'
                            GROUP BY user_id
                            ORDER BY user_id;";

                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@date", dt);

                    //cmd.CommandText = sql;
                    //cmd.Parameters.AddWithValue("@date", dt);
                }
                // 2) 커피별 일일 판매량/판매액
                else if (selected == "커피별 일일 판매량/액")
                {
                    sql = @"
                            SELECT 
                                c.coffee_name AS '커피종류',
                                SUM(s.amount) AS '일일_판매량',
                                SUM(s.amount * s.price)  AS '일일_판매액'
                            FROM salesTBL s
                            JOIN coffeeTBL c
                              ON s.coffee_id = c.coffee_id
                            WHERE DATE(s.sale_time) = @date
                                AND status = 'NORMAL'
                            GROUP BY c.coffee_name
                            ORDER BY c.coffee_name;";

                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@date", dt);

                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@date", dt);
                }
                // 3) 커피별 월별 판매량/판매액
                else if (selected == "커피별 월별 판매량/액")
                {
                    sql = @"
                        SELECT 
                            c.coffee_name AS '커피종류',
                            DATE_FORMAT(s.sale_time, '%Y-%m') AS '년월',
                            SUM(s.amount) AS '월별_판매량',
                            SUM(s.amount * s.price)  AS '월별_판매액'
                        FROM salesTBL s
                        JOIN coffeeTBL c
                          ON s.coffee_id = c.coffee_id
                        WHERE YEAR(s.sale_time) = @year
                           AND MONTH(s.sale_time) = @month
                           AND status = 'NORMAL'
                        GROUP BY c.coffee_name, DATE_FORMAT(s.sale_time, '%Y-%m')
                        ORDER BY c.coffee_name;";


                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@year", dt.Year);
                    cmd.Parameters.AddWithValue("@month", dt.Month);
                }
                else
                {
                    // 정의되지 않은 선택값인 경우 처리하지 않음
                    return;
                }

                // 쿼리 결과 DataTable로 받아서 그리드에 바인딩
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable table = new DataTable();
                da.Fill(table);

                dgvStats.DataSource = table;
            }
        }

        // [조회 버튼 클릭 이벤트 (버전 1)]
        // - 명시적으로 조회 버튼을 눌렀을 때 통계 재조회
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStats();
        }

        // [콤보박스 선택 변경 이벤트]
        // - 통계 종류(사용자별/커피별/월별 등)가 변경될 때 자동으로 통계 재조회
        private void cmbStatType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStats();
        }

        // [날짜 선택 변경 이벤트]
        // - 기준 날짜가 바뀔 때 자동으로 통계 재조회
        private void dtpStatDate_ValueChanged(object sender, EventArgs e)
        {
            LoadStats();
        }

        // [조회 버튼 클릭 이벤트 (버전 2)]
        // - 디자이너에서 btnSearch_Click_1 에도 연결되어 있는 경우를 대비한 중복 핸들러
        // - 기능은 동일하게 LoadStats() 호출
        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            LoadStats();
        }
    }
}
