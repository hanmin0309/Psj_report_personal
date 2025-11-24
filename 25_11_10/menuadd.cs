
using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _25_11_10
{
    public partial class menuadd : Form
    {
        // [DB 연결 문자열]
        // - 메뉴 추가 시 사용할 MySQL 연결 정보
        string connStr = "server=223.130.151.111;port=3306;database=s5973181;uid=s5973181;pwd=s5973181;";

        public menuadd()
        {
            InitializeComponent();
        }

        // [폼 로드 이벤트]
        // - 현재는 별도 초기 작업 없음 (필요 시 향후 사용)
        private void menuadd_Load(object sender, EventArgs e)
        {
        }

        // [새 메뉴명 텍스트 변경 이벤트]
        // - 디자이너에서 연결되어 있어서 비워두지만 삭제하면 안 됨
        private void new_coffee_name_TextChanged(object sender, EventArgs e)
        {
        }

        // [새 메뉴 가격 텍스트 변경 이벤트]
        // - 디자이너에서 연결되어 있어서 비워두지만 삭제하면 안 됨
        private void new_Coffee_price_TextChanged(object sender, EventArgs e)
        {
        }

        // [추가하기 버튼 클릭 모듈]
        // - 1) 입력값 유효성 검사 (메뉴명, 가격)
        // - 2) coffeeTBL 에 INSERT (커피명, 가격)
        // - 3) LAST_INSERT_ID() 로 방금 추가된 coffee_id 가져오기
        // - 4) 성공 시 메시지 표시, 입력창 초기화
        // - 5) Owner(Form1)가 설정되어 있으면, 메인 폼의 LoadCoffeeButtons() 호출로 버튼 재배치
        private void button1_Click(object sender, EventArgs e)
        {
            // 1. 입력값 읽기
            string coffeeName = new_coffee_name.Text.Trim();       // 커피명 텍스트박스
            string coffeePriceText = new_Coffee_price.Text.Trim(); // 커피가격 텍스트박스

            // 2. 유효성 검사: 커피명
            if (string.IsNullOrEmpty(coffeeName))
            {
                MessageBox.Show("커피명을 입력해주세요.");
                new_coffee_name.Focus();
                return;
            }

            // 3. 유효성 검사: 커피 가격 공백
            if (string.IsNullOrEmpty(coffeePriceText))
            {
                MessageBox.Show("커피 가격을 입력해주세요.");
                new_Coffee_price.Focus();
                return;
            }

            // 4. 유효성 검사: 커피 가격 숫자 여부
            if (!int.TryParse(coffeePriceText, out int coffeePrice))
            {
                MessageBox.Show("커피 가격은 숫자로 입력해주세요.");
                new_Coffee_price.Focus();
                return;
            }

            // 5. DB에 새 메뉴 INSERT + 새로 생성된 coffee_id 가져오기
            string query =
                "INSERT INTO coffeeTBL (coffee_name, price) VALUES (@name, @price); SELECT LAST_INSERT_ID();";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", coffeeName);
                        cmd.Parameters.AddWithValue("@price", coffeePrice);

                        // ExecuteScalar 로 LAST_INSERT_ID() 값을 받아온다.
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            int newCoffeeId = Convert.ToInt32(result);

                            MessageBox.Show("커피가 성공적으로 추가되었습니다.");

                            // 6. 입력창 초기화
                            new_coffee_name.Clear();
                            new_Coffee_price.Clear();
                            new_coffee_name.Focus();

                            // 7. Owner(Form1)가 있으면, 전체 버튼을 다시 정렬
                            if (this.Owner is Form1 mainForm)
                            {
                                // (선택 1) 방금 추가한 메뉴만 버튼으로 추가하고 싶을 경우:
                                // mainForm.AddCoffeeButton(newCoffeeId, coffeeName);

                                // (선택 2) DB 전체 메뉴를 다시 읽어서 버튼들을 깔끔하게 재배치하고 싶을 경우:
                                mainForm.LoadCoffeeButtons();
                            }
                        }
                        else
                        {
                            MessageBox.Show("커피 추가에 실패했습니다.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB 오류: " + ex.Message);
            }
        }

        // [취소/닫기 버튼 클릭 모듈]
        // - 메뉴 추가 창을 닫는다.
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
