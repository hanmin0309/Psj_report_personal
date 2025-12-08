using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace _25_11_10
{
    public partial class Form1 : Form
    {
        // [장바구니용 클래스 & 리스트]
        class CartItem
        {
            public int CoffeeId { get; set; }
            public string CoffeeName { get; set; }
            public int UnitPrice { get; set; }
            public int Amount { get; set; }

            public int LineTotal => UnitPrice * Amount;
        }

        // 장바구니 목록
        private System.Collections.Generic.List<CartItem> cart = new System.Collections.Generic.List<CartItem>();

        // [DB 연결 문자열 및 현재 로그인 사용자]
        string connStr = "server=223.130.151.111;port=3306;database=s5973181;uid=s5973181;pwd=s5973181;";
        string currentUser = "";   // 로그인 안 했으면 guest 처리

        public Form1()
        {
            InitializeComponent();
        }

        // [폼 로드 시 초기 처리]
        // - 프로그램 시작 시 DB에서 커피 메뉴 목록을 읽어와 버튼들(메뉴 버튼들)을 동적으로 생성
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadCoffeeButtons();

            dgvDailyResult.Visible = false;
            normal_state_label.Text = "주문목록";
            btnOrderSearch.Visible = false;
            // 기본값: admin이 아닌 상태이므로 카트는 항상 보이게
            dgvCart.Visible = true;
        }

        // [메뉴 버튼 동적 생성 모듈]
        // - DB의 coffeeTBL 에 있는 커피 목록을 읽어서
        //   기본 버튼(아메리카노, 카페모카, 라떼)을 제외한 나머지 메뉴들을 동적 버튼으로 생성
        // - 기존에 동적 생성했던 버튼을 모두 지우고, 다시 같은 간격으로 재배치
        public void LoadCoffeeButtons()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string sql = "SELECT coffee_id, coffee_name FROM coffeeTBL ORDER BY coffee_id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    // 기본 메뉴 버튼들이 올라가 있는 부모 컨트롤 (예: 패널 또는 폼)
                    var parent = cafeMoca_btn.Parent;

                    // 1. 기존 동적 버튼 제거
                    //    - Americano_btn, cafeMoca_btn, Latte_btn 이 아닌 버튼들 중
                    //      Tag에 int(coffee_id)가 들어가 있는 버튼만 제거
                    for (int i = parent.Controls.Count - 1; i >= 0; i--)
                    {
                        Control c = parent.Controls[i];
                        if (c is Button b &&
                            b != Americano_btn &&
                            b != cafeMoca_btn &&
                            b != Latte_btn &&
                            b.Tag is int)
                        {
                            parent.Controls.Remove(b);
                            b.Dispose();
                        }
                    }

                    // 2. DB에서 읽은 커피 목록을 바탕으로 새 동적 버튼 생성
                    int margin = 10;  // 버튼 사이 여백
                    int idx = 0;      // 추가 메뉴의 인덱스 (0,1,2,...)

                    while (reader.Read())
                    {
                        int coffeeId = reader.GetInt32("coffee_id");
                        string coffeeName = reader.GetString("coffee_name");

                        // 기본 메뉴(예: 1:아메리카노, 2:카페모카, 3:라떼)는 이미 폼에 존재하므로 동적 생성 대상에서 제외
                        if (coffeeId == 1 || coffeeId == 2 || coffeeId == 3)
                            continue;

                        Button btn = new Button();
                        btn.Text = coffeeName;
                        btn.Tag = coffeeId;  // 이 버튼이 어떤 커피를 나타내는지 구분하기 위해 coffee_id 저장

                        // 카페모카 버튼의 스타일을 복사
                        btn.Width = cafeMoca_btn.Width;
                        btn.Height = cafeMoca_btn.Height;
                        btn.Font = cafeMoca_btn.Font;
                        btn.BackColor = cafeMoca_btn.BackColor;

                        btn.Parent = parent;

                        // 카페모카 버튼 오른쪽부터 일정 간격으로 버튼 배치
                        btn.Left = cafeMoca_btn.Right + margin + idx * (btn.Width + margin);
                        btn.Top = cafeMoca_btn.Top;

                        // 버튼 클릭 시 해당 coffee_id 로 SellCoffee 호출
                        btn.Click += (s, e) =>
                        {
                            int id = (int)((Button)s).Tag;
                            AddToCart(id);
                        };

                        parent.Controls.Add(btn);
                        idx++;
                    }
                }
            }
        }

        //이제 SellCoffee는 옛 유산
        private void SellCoffee(int coffee_id)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                try
                {
                    // 1. 해당 커피의 가격 조회
                    string psql = "SELECT price FROM coffeeTBL WHERE coffee_id = @cid";
                    MySqlCommand pcmd = new MySqlCommand(psql, conn);
                    pcmd.Parameters.AddWithValue("@cid", coffee_id);
                    object priceObj = pcmd.ExecuteScalar();

                    if (priceObj == null)
                    {
                        MessageBox.Show("해당 커피 가격을 찾을 수 없습니다.");
                        return;
                    }

                    int price = Convert.ToInt32(priceObj);

                    // 2. 판매 기록 INSERT
                    string sql = @"
                        INSERT INTO salesTBL
                            (user_id, coffee_id, amount, price, sale_time)
                        VALUES
                            (@uid, @cid, 1, @price, NOW())";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);

                    // 로그인한 사용자가 없으면 guest 로 기록
                    string userId = string.IsNullOrEmpty(currentUser) ? "guest" : currentUser;
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@cid", coffee_id);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("판매 완료!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("오류: " + ex.Message);
                }
            }
        }

        // [로그인 처리 모듈]
        // - ID, PW를 입력받아 userTBL 에서 검증
        // - 로그인 성공 시 currentUser 설정 및 화면에 로그인 상태 표시
        // - userLogTBL 에 로그인 시간 기록 INSERT
        private void login_btn_Click(object sender, EventArgs e)
        {
            string id = ID_Box.Text.Trim();
            string pw = PW_Box.Text.Trim();   // 비밀번호 텍스트박스 이름이 다르면 맞게 변경 필요

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(pw))
            {
                MessageBox.Show("ID와 PW를 모두 입력하세요.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                try
                {
                    // 1) userTBL 에서 ID/PW 확인
                    string sql = "SELECT COUNT(*) FROM userTBL WHERE ID = @id AND PW = @pw";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@pw", pw);

                        int cnt = Convert.ToInt32(cmd.ExecuteScalar());
                        if (cnt == 1)
                        {
                            // 로그인 성공
                            currentUser = id;
                            logout_label.Text = $"{currentUser} 님 로그인 중";

                            // admin 이면 관리자용 그리드 표시
                            if (currentUser == "admin")
                            {
                                dgvDailyResult.Visible = true;
                                normal_state_label.Text = "관리자용 화면";

                                dgvCart.Visible = false; // 어드민은 카트볼필요X
                                btnOrderSearch.Visible = true;
                            }
                            else
                            {
                                dgvDailyResult.Visible = false;
                                normal_state_label.Text = "주문목록";

                                dgvCart.Visible = true;
                                btnOrderSearch.Visible = false;
                            }

                            // 2) 로그인 로그 기록 (userLogTBL INSERT)
                            string logSql = "INSERT INTO userLogTBL (user_id, login_time) VALUES (@user_id, @login_time)";
                            using (MySqlCommand logCmd = new MySqlCommand(logSql, conn))
                            {
                                logCmd.Parameters.AddWithValue("@user_id", currentUser);
                                logCmd.Parameters.AddWithValue("@login_time", DateTime.Now);
                                logCmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            MessageBox.Show("ID 또는 PW가 틀렸습니다.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("로그인 중 오류: " + ex.Message);
                }
            }
        }

        // [로그아웃 처리 모듈]
        // - 현재 로그인한 사용자가 있으면
        //   userLogTBL 에서 해당 사용자 가장 최근 로그인 행을 찾아 logout_time 업데이트
        // - 화면의 로그인 상태 초기화
        private void log_out_btn_Click(object sender, EventArgs e)
        {
         
        }

        // [개별 메뉴 버튼 클릭 처리 모듈]
        // - 각 기본 메뉴 버튼 클릭 시 해당 coffee_id를 넘겨 SellCoffee 호출

        // 아메리카노 버튼 클릭 (coffee_id = 1 가정)
        private void Americano_btn_Click(object sender, EventArgs e)
        {
            AddToCart(1);
        }

        // 라떼 버튼 클릭 (coffee_id = 3 가정)
        private void Latte_btn_Click(object sender, EventArgs e)
        {
            AddToCart(3);

        }

        // 카페모카 버튼 클릭 (coffee_id = 2 가정)
        private void cafeMoca_btn_Click(object sender, EventArgs e)
        {
            AddToCart(2);

        }

        // [메뉴 추가 모듈 호출]
        // - 상단 메뉴의 "메뉴추가(A)" 클릭 시 메뉴 추가 전용 폼(menuadd)을 모달로 띄운다.
        // - menuadd 폼에서 DB에 메뉴를 INSERT 한 뒤 돌아오면, LoadCoffeeButtons()를 다시 호출하여 버튼 재정렬
        private void 메뉴추가AToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuadd f = new menuadd();
            f.Owner = this;   // menuadd에서 Form1의 LoadCoffeeButtons 호출을 위함
            f.StartPosition = FormStartPosition.CenterParent;
            f.ShowDialog();

            // menuadd에서 DB에 메뉴가 추가되었을 수 있으므로
            // 돌아온 뒤 전체 버튼을 다시 정렬
            LoadCoffeeButtons();
        }

        // [동적 메뉴 버튼 한 개만 실시간 추가하는 함수]
        // - 필요 시 menuadd 폼 등에서 바로 호출해서 새 버튼을 즉시 화면에 추가할 수 있음
        // - 전체를 재정렬하려면 LoadCoffeeButtons() 호출 추천
        public void AddCoffeeButton(int coffeeId, string coffeeName)
        {
            Button btn = new Button();

            btn.Text = coffeeName;
            btn.Tag = coffeeId;

            btn.Width = cafeMoca_btn.Width;
            btn.Height = cafeMoca_btn.Height;
            btn.Font = cafeMoca_btn.Font;
            btn.BackColor = cafeMoca_btn.BackColor;

            btn.Parent = cafeMoca_btn.Parent;

            // 임시로 카페모카 오른쪽에 하나 붙이기 (나중에 LoadCoffeeButtons로 전체 재정렬 가능)
            int margin = 10;
            btn.Left = cafeMoca_btn.Right + margin;
            btn.Top = cafeMoca_btn.Top;

            btn.Click += (s, e) =>
            {
                int id = (int)((Button)s).Tag;
                AddToCart(id);
            };

            cafeMoca_btn.Parent.Controls.Add(btn);
        }

        // [기타 디자이너용 빈 이벤트 핸들러들]
        // - 디자이너에서 이벤트가 연결되어 있어서, 비어 있어도 제거하면 안 되는 핸들러들

        // ID 텍스트박스 TextChanged 이벤트
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        // PW 텍스트박스 TextChanged 이벤트
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        // groupBox1 Enter 이벤트
        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        // label2 Click 이벤트
        private void label2_Click(object sender, EventArgs e)
        {
            if (currentUser == "admin")
            {
                // 관리자: 시간별 주문 검색 + 취소도 가능
                OrderSearchForm f = new OrderSearchForm();
                f.StartPosition = FormStartPosition.CenterParent;
                f.ShowDialog();
            }
            else
            {
                // 일반 사용자도 지난 주문 목록만 보고 싶다면 여기서 열어도 됨
                OrderSearchForm f = new OrderSearchForm();
                f.StartPosition = FormStartPosition.CenterParent;
                f.ShowDialog();
            }
        }

        // menuStrip1 ItemClicked 이벤트
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        // day_avg_combo SelectedIndexChanged 이벤트
        private void day_avg_combo_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        // [메뉴 변경(수정/삭제) 폼 호출]
        // - 상단 메뉴의 "메뉴변경(T)" 클릭 시 MenuEditForm 을 띄운다.
        // - MenuEditForm 에서 메뉴명/가격 수정, 메뉴 삭제 등의 기능을 구현
        private void 메뉴변경TToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MenuEditForm f = new MenuEditForm();
            f.Owner = this;   // 수정/삭제 후 메인폼 버튼 갱신을 위해 Owner 설정
            f.StartPosition = FormStartPosition.CenterParent;
            f.ShowDialog();
        }

        // [로그 기록 확인 폼 호출]
        // - 관리자(admin)만 접근 가능
        // - userLogTBL 을 조회하는 UserLogForm 띄움
        private void 로그기록확인ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentUser != "admin")
            {
                MessageBox.Show("관리자만 볼 수 있습니다.");
                return;
            }

            UserLogForm f = new UserLogForm();
            f.StartPosition = FormStartPosition.CenterParent;
            f.ShowDialog();
        }

        // xToolStripMenuItem 클릭 이벤트 (현재 기능 없음, 추후 확장용)
        private void xToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        // [통계 확인 폼 호출 - 1]
        // - 관리자(admin)만 접근 가능
        // - 매출/판매 통계용 StatsForm 을 띄움
        private void 통계확인ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentUser != "admin")
            {
                MessageBox.Show("관리자만 볼 수 있습니다.");
                return;
            }

            StatsForm f = new StatsForm();
            f.StartPosition = FormStartPosition.CenterParent;
            f.ShowDialog();
        }

        // [통계 확인 폼 호출 - 2]
        // - 동일한 StatsForm 을 여는 또 다른 메뉴 항목
        private void 통계확인ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (currentUser != "admin")
            {
                MessageBox.Show("관리자만 볼 수 있습니다.");
                return;
            }

            StatsForm f = new StatsForm();
            f.StartPosition = FormStartPosition.CenterParent;
            f.ShowDialog();
        }

        private void log_out_btn_Click_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentUser))
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    try
                    {
                        // 1) 현재 유저의 가장 최근 로그인 로그에 logout_time 업데이트
                        string sql = @"
                            UPDATE userLogTBL
                            SET logout_time = @logout_time
                            WHERE user_id = @user_id
                            ORDER BY log_id DESC
                            LIMIT 1";

                        using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@logout_time", DateTime.Now);
                            cmd.Parameters.AddWithValue("@user_id", currentUser);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("로그아웃 기록 중 오류: " + ex.Message);
                    }
                }
            }

            // 2) 화면 상태 초기화
            currentUser = "";
            logout_label.Text = "";

            // 관리자용 그리드 다시 숨김
            dgvDailyResult.Visible = false;
            normal_state_label.Text = "주문목록";

            dgvCart.Visible = true;
            btnOrderSearch.Visible = false;
        }

        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        // [장바구니 그리드 갱신]
        private void RefreshCartGrid()
        {
            dgvCart.Rows.Clear();

            int total = 0;
            foreach (var item in cart)
            {
                int rowIdx = dgvCart.Rows.Add();
                var row = dgvCart.Rows[rowIdx];

                row.Cells["colCoffeeId"].Value = item.CoffeeId;
                row.Cells["colCoffeeName"].Value = item.CoffeeName;
                row.Cells["colAmount"].Value = item.Amount;
                row.Cells["colUnitPrice"].Value = item.UnitPrice;
                row.Cells["colLineTotal"].Value = item.LineTotal;

                total += item.LineTotal;
            }

            if (lblCartTotal != null)
            {
                lblCartTotal.Text = $"합계: {total}원";
            }
        }

        // [커피를 장바구니에 추가]
        private void AddToCart(int coffeeId)
        {
            string coffeeName = "";
            int unitPrice = 0;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT coffee_name, price FROM coffeeTBL WHERE coffee_id = @cid";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", coffeeId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            coffeeName = reader.GetString("coffee_name");
                            unitPrice = reader.GetInt32("price");
                        }
                        else
                        {
                            MessageBox.Show("해당 커피 정보를 찾을 수 없습니다.");
                            return;
                        }
                    }
                }
            }

            // 같은 커피가 이미 있으면 수량만 +1
            var exist = cart.Find(x => x.CoffeeId == coffeeId);
            if (exist != null)
            {
                exist.Amount++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    CoffeeId = coffeeId,
                    CoffeeName = coffeeName,
                    UnitPrice = unitPrice,
                    Amount = 1
                });
            }

            RefreshCartGrid();
        }

        private void btnCartClear_Click(object sender, EventArgs e)
        {
            cart.Clear();
            RefreshCartGrid();
        }

        private void btnCartRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("삭제할 항목을 선택하세요.");
                return;
            }

            foreach (DataGridViewRow row in dgvCart.SelectedRows)
            {
                if (row.Index >= 0 && row.Index < cart.Count)
                {
                    cart.RemoveAt(row.Index);
                }
            }

            RefreshCartGrid();
        }

        // [새 주문번호(1~10 롤링) 가져오기]
        private int GetNextOrderId(MySqlConnection conn)
        {
            string sql = "SELECT IFNULL(MAX(order_id), 0) FROM salesTBL";
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                object result = cmd.ExecuteScalar();
                int last = Convert.ToInt32(result);
                int next = (last % 10) + 1;   // 1~10 반복
                return next;
            }
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("장바구니가 비어 있습니다.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                // 1. 새 주문번호 가져오기 (1~10 롤링)
                int newOrderId = GetNextOrderId(conn);

                // 2. 로그인 사용자 (없으면 guest)
                string userId = string.IsNullOrEmpty(currentUser) ? "guest" : currentUser;

                using (MySqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var item in cart)
                        {
                            string sql = @"
                                INSERT INTO salesTBL
                                    (user_id, coffee_id, amount, price, sale_time, order_id, status)
                                VALUES
                                    (@uid, @cid, @amount, @price, NOW(), @order_id, 'NORMAL')";

                            using (MySqlCommand cmd = new MySqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@uid", userId);
                                cmd.Parameters.AddWithValue("@cid", item.CoffeeId);
                                cmd.Parameters.AddWithValue("@amount", item.Amount);
                                cmd.Parameters.AddWithValue("@price", item.UnitPrice);
                                cmd.Parameters.AddWithValue("@order_id", newOrderId);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();

                        MessageBox.Show($"주문이 완료되었습니다. 주문번호: {newOrderId}");

                        cart.Clear();
                        RefreshCartGrid();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("주문 중 오류: " + ex.Message);
                    }
                }
            }
        }

        private void btnOrderSearch_Click(object sender, EventArgs e)
        {
            //if (currentUser == "admin")
            //{
            //    btnOrder.Visible = true;
            //    //normal_state_label.Text = "관리자용 화면";

            //    dgvCart.Visible = false; // 어드민은 카트볼필요X
            //}
            //else
            //{
            //    btnOrder.Visible = false;
            //    //normal_state_label.Text = "주문목록";

            //    //dgvCart.Visible = true;
            //}
            OrderSearchForm f = new OrderSearchForm();
            f.StartPosition = FormStartPosition.CenterParent;
            f.ShowDialog();
        }
    }
}