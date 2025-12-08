namespace _25_11_10
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.ID_Box = new System.Windows.Forms.TextBox();
            this.PW_Box = new System.Windows.Forms.TextBox();
            this.ID_label = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.login_btn = new System.Windows.Forms.Button();
            this.log_out_btn = new System.Windows.Forms.Button();
            this.logout_label = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cafeMoca_btn = new System.Windows.Forms.Button();
            this.Latte_btn = new System.Windows.Forms.Button();
            this.Americano_btn = new System.Windows.Forms.Button();
            this.normal_state_label = new System.Windows.Forms.Label();
            this.dgvDailyResult = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.메뉴MToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.메뉴추가AToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.메뉴변경TToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.로그LToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.로그기록확인ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.통계ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.통계MToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.통계확인ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.통계확인ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.btnCartClear = new System.Windows.Forms.Button();
            this.btnCartRemove = new System.Windows.Forms.Button();
            this.btnOrder = new System.Windows.Forms.Button();
            this.lblCartTotal = new System.Windows.Forms.Label();
            this.colCoffeeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCoffeeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnOrderSearch = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDailyResult)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.SuspendLayout();
            // 
            // ID_Box
            // 
            this.ID_Box.Location = new System.Drawing.Point(111, 37);
            this.ID_Box.Name = "ID_Box";
            this.ID_Box.Size = new System.Drawing.Size(143, 25);
            this.ID_Box.TabIndex = 0;
            this.ID_Box.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // PW_Box
            // 
            this.PW_Box.Location = new System.Drawing.Point(327, 37);
            this.PW_Box.Name = "PW_Box";
            this.PW_Box.Size = new System.Drawing.Size(143, 25);
            this.PW_Box.TabIndex = 1;
            this.PW_Box.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // ID_label
            // 
            this.ID_label.AutoSize = true;
            this.ID_label.Location = new System.Drawing.Point(75, 40);
            this.ID_label.Name = "ID_label";
            this.ID_label.Size = new System.Drawing.Size(30, 15);
            this.ID_label.TabIndex = 2;
            this.ID_label.Text = "ID :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(280, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "PW :";
            // 
            // login_btn
            // 
            this.login_btn.Location = new System.Drawing.Point(496, 40);
            this.login_btn.Name = "login_btn";
            this.login_btn.Size = new System.Drawing.Size(75, 23);
            this.login_btn.TabIndex = 4;
            this.login_btn.Text = "로그인";
            this.login_btn.UseVisualStyleBackColor = true;
            this.login_btn.Click += new System.EventHandler(this.login_btn_Click);
            // 
            // log_out_btn
            // 
            this.log_out_btn.Location = new System.Drawing.Point(1067, 40);
            this.log_out_btn.Name = "log_out_btn";
            this.log_out_btn.Size = new System.Drawing.Size(75, 23);
            this.log_out_btn.TabIndex = 5;
            this.log_out_btn.Text = "로그아웃";
            this.log_out_btn.UseVisualStyleBackColor = true;
            this.log_out_btn.Click += new System.EventHandler(this.log_out_btn_Click_1);
            // 
            // logout_label
            // 
            this.logout_label.AutoSize = true;
            this.logout_label.Location = new System.Drawing.Point(811, 40);
            this.logout_label.Name = "logout_label";
            this.logout_label.Size = new System.Drawing.Size(12, 15);
            this.logout_label.TabIndex = 6;
            this.logout_label.Text = " ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cafeMoca_btn);
            this.groupBox1.Controls.Add(this.Latte_btn);
            this.groupBox1.Controls.Add(this.Americano_btn);
            this.groupBox1.Location = new System.Drawing.Point(110, 88);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(980, 216);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "캐셔용 화면";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // cafeMoca_btn
            // 
            this.cafeMoca_btn.Location = new System.Drawing.Point(300, 93);
            this.cafeMoca_btn.Name = "cafeMoca_btn";
            this.cafeMoca_btn.Size = new System.Drawing.Size(101, 99);
            this.cafeMoca_btn.TabIndex = 3;
            this.cafeMoca_btn.Text = "카페모카";
            this.cafeMoca_btn.UseVisualStyleBackColor = true;
            this.cafeMoca_btn.Click += new System.EventHandler(this.cafeMoca_btn_Click);
            // 
            // Latte_btn
            // 
            this.Latte_btn.Location = new System.Drawing.Point(172, 93);
            this.Latte_btn.Name = "Latte_btn";
            this.Latte_btn.Size = new System.Drawing.Size(101, 99);
            this.Latte_btn.TabIndex = 2;
            this.Latte_btn.Text = "라떼";
            this.Latte_btn.UseVisualStyleBackColor = true;
            this.Latte_btn.Click += new System.EventHandler(this.Latte_btn_Click);
            // 
            // Americano_btn
            // 
            this.Americano_btn.Location = new System.Drawing.Point(47, 93);
            this.Americano_btn.Name = "Americano_btn";
            this.Americano_btn.Size = new System.Drawing.Size(101, 99);
            this.Americano_btn.TabIndex = 1;
            this.Americano_btn.Text = "아메리카노";
            this.Americano_btn.UseVisualStyleBackColor = true;
            this.Americano_btn.Click += new System.EventHandler(this.Americano_btn_Click);
            // 
            // normal_state_label
            // 
            this.normal_state_label.AutoSize = true;
            this.normal_state_label.Location = new System.Drawing.Point(65, 325);
            this.normal_state_label.Name = "normal_state_label";
            this.normal_state_label.Size = new System.Drawing.Size(102, 15);
            this.normal_state_label.TabIndex = 8;
            this.normal_state_label.Text = "관리자용 화면";
            this.normal_state_label.Click += new System.EventHandler(this.label2_Click);
            // 
            // dgvDailyResult
            // 
            this.dgvDailyResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDailyResult.Location = new System.Drawing.Point(110, 362);
            this.dgvDailyResult.Name = "dgvDailyResult";
            this.dgvDailyResult.RowHeadersWidth = 51;
            this.dgvDailyResult.RowTemplate.Height = 27;
            this.dgvDailyResult.Size = new System.Drawing.Size(980, 150);
            this.dgvDailyResult.TabIndex = 9;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.메뉴MToolStripMenuItem,
            this.로그LToolStripMenuItem,
            this.통계ToolStripMenuItem,
            this.통계MToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1170, 28);
            this.menuStrip1.TabIndex = 10;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // 메뉴MToolStripMenuItem
            // 
            this.메뉴MToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.메뉴추가AToolStripMenuItem,
            this.메뉴변경TToolStripMenuItem});
            this.메뉴MToolStripMenuItem.Name = "메뉴MToolStripMenuItem";
            this.메뉴MToolStripMenuItem.Size = new System.Drawing.Size(77, 24);
            this.메뉴MToolStripMenuItem.Text = "메뉴(M)";
            // 
            // 메뉴추가AToolStripMenuItem
            // 
            this.메뉴추가AToolStripMenuItem.Name = "메뉴추가AToolStripMenuItem";
            this.메뉴추가AToolStripMenuItem.Size = new System.Drawing.Size(172, 26);
            this.메뉴추가AToolStripMenuItem.Text = "메뉴추가(A)";
            this.메뉴추가AToolStripMenuItem.Click += new System.EventHandler(this.메뉴추가AToolStripMenuItem_Click);
            // 
            // 메뉴변경TToolStripMenuItem
            // 
            this.메뉴변경TToolStripMenuItem.Name = "메뉴변경TToolStripMenuItem";
            this.메뉴변경TToolStripMenuItem.Size = new System.Drawing.Size(172, 26);
            this.메뉴변경TToolStripMenuItem.Text = "메뉴변경(T)";
            this.메뉴변경TToolStripMenuItem.Click += new System.EventHandler(this.메뉴변경TToolStripMenuItem_Click);
            // 
            // 로그LToolStripMenuItem
            // 
            this.로그LToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.로그기록확인ToolStripMenuItem});
            this.로그LToolStripMenuItem.Name = "로그LToolStripMenuItem";
            this.로그LToolStripMenuItem.Size = new System.Drawing.Size(70, 24);
            this.로그LToolStripMenuItem.Text = "로그(L)";
            // 
            // 로그기록확인ToolStripMenuItem
            // 
            this.로그기록확인ToolStripMenuItem.Name = "로그기록확인ToolStripMenuItem";
            this.로그기록확인ToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.로그기록확인ToolStripMenuItem.Text = "로그기록확인";
            this.로그기록확인ToolStripMenuItem.Click += new System.EventHandler(this.로그기록확인ToolStripMenuItem_Click);
            // 
            // 통계ToolStripMenuItem
            // 
            this.통계ToolStripMenuItem.Name = "통계ToolStripMenuItem";
            this.통계ToolStripMenuItem.Size = new System.Drawing.Size(14, 24);
            // 
            // 통계MToolStripMenuItem
            // 
            this.통계MToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.통계확인ToolStripMenuItem1});
            this.통계MToolStripMenuItem.Name = "통계MToolStripMenuItem";
            this.통계MToolStripMenuItem.Size = new System.Drawing.Size(77, 24);
            this.통계MToolStripMenuItem.Text = "통계(M)";
            // 
            // 통계확인ToolStripMenuItem1
            // 
            this.통계확인ToolStripMenuItem1.Name = "통계확인ToolStripMenuItem1";
            this.통계확인ToolStripMenuItem1.Size = new System.Drawing.Size(152, 26);
            this.통계확인ToolStripMenuItem1.Text = "통계확인";
            this.통계확인ToolStripMenuItem1.Click += new System.EventHandler(this.통계확인ToolStripMenuItem1_Click);
            // 
            // 통계확인ToolStripMenuItem
            // 
            this.통계확인ToolStripMenuItem.Name = "통계확인ToolStripMenuItem";
            this.통계확인ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.통계확인ToolStripMenuItem.Text = "통계확인";
            this.통계확인ToolStripMenuItem.Click += new System.EventHandler(this.통계확인ToolStripMenuItem_Click);
            // 
            // dgvCart
            // 
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCoffeeId,
            this.colCoffeeName,
            this.colAmount,
            this.colUnitPrice,
            this.colLineTotal});
            this.dgvCart.Location = new System.Drawing.Point(111, 362);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.RowHeadersWidth = 51;
            this.dgvCart.RowTemplate.Height = 27;
            this.dgvCart.Size = new System.Drawing.Size(980, 150);
            this.dgvCart.TabIndex = 11;
            this.dgvCart.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCart_CellContentClick);
            // 
            // btnCartClear
            // 
            this.btnCartClear.Location = new System.Drawing.Point(110, 518);
            this.btnCartClear.Name = "btnCartClear";
            this.btnCartClear.Size = new System.Drawing.Size(128, 59);
            this.btnCartClear.TabIndex = 12;
            this.btnCartClear.Text = "장바구니 비우기";
            this.btnCartClear.UseVisualStyleBackColor = true;
            this.btnCartClear.Click += new System.EventHandler(this.btnCartClear_Click);
            // 
            // btnCartRemove
            // 
            this.btnCartRemove.Location = new System.Drawing.Point(252, 518);
            this.btnCartRemove.Name = "btnCartRemove";
            this.btnCartRemove.Size = new System.Drawing.Size(131, 59);
            this.btnCartRemove.TabIndex = 13;
            this.btnCartRemove.Text = "선택 삭제";
            this.btnCartRemove.UseVisualStyleBackColor = true;
            this.btnCartRemove.Click += new System.EventHandler(this.btnCartRemove_Click);
            // 
            // btnOrder
            // 
            this.btnOrder.Location = new System.Drawing.Point(963, 518);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(128, 59);
            this.btnOrder.TabIndex = 14;
            this.btnOrder.Text = "주문";
            this.btnOrder.UseVisualStyleBackColor = true;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // lblCartTotal
            // 
            this.lblCartTotal.AutoSize = true;
            this.lblCartTotal.Font = new System.Drawing.Font("굴림", 15F);
            this.lblCartTotal.Location = new System.Drawing.Point(809, 532);
            this.lblCartTotal.Name = "lblCartTotal";
            this.lblCartTotal.Size = new System.Drawing.Size(124, 25);
            this.lblCartTotal.TabIndex = 15;
            this.lblCartTotal.Text = "합계 : 0원";
            // 
            // colCoffeeId
            // 
            this.colCoffeeId.HeaderText = "CoffeeID";
            this.colCoffeeId.MinimumWidth = 6;
            this.colCoffeeId.Name = "colCoffeeId";
            this.colCoffeeId.Visible = false;
            this.colCoffeeId.Width = 125;
            // 
            // colCoffeeName
            // 
            this.colCoffeeName.HeaderText = "메뉴명";
            this.colCoffeeName.MinimumWidth = 6;
            this.colCoffeeName.Name = "colCoffeeName";
            this.colCoffeeName.Width = 125;
            // 
            // colAmount
            // 
            this.colAmount.HeaderText = "수량";
            this.colAmount.MinimumWidth = 6;
            this.colAmount.Name = "colAmount";
            this.colAmount.Width = 125;
            // 
            // colUnitPrice
            // 
            this.colUnitPrice.HeaderText = "단가";
            this.colUnitPrice.MinimumWidth = 6;
            this.colUnitPrice.Name = "colUnitPrice";
            this.colUnitPrice.Width = 125;
            // 
            // colLineTotal
            // 
            this.colLineTotal.HeaderText = "금액";
            this.colLineTotal.MinimumWidth = 6;
            this.colLineTotal.Name = "colLineTotal";
            this.colLineTotal.Width = 125;
            // 
            // btnOrderSearch
            // 
            this.btnOrderSearch.Location = new System.Drawing.Point(661, 518);
            this.btnOrderSearch.Name = "btnOrderSearch";
            this.btnOrderSearch.Size = new System.Drawing.Size(128, 59);
            this.btnOrderSearch.TabIndex = 16;
            this.btnOrderSearch.Text = "지난 주문 검색";
            this.btnOrderSearch.UseVisualStyleBackColor = true;
            this.btnOrderSearch.Click += new System.EventHandler(this.btnOrderSearch_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1170, 598);
            this.Controls.Add(this.btnOrderSearch);
            this.Controls.Add(this.lblCartTotal);
            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.btnCartRemove);
            this.Controls.Add(this.btnCartClear);
            this.Controls.Add(this.dgvCart);
            this.Controls.Add(this.dgvDailyResult);
            this.Controls.Add(this.normal_state_label);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.logout_label);
            this.Controls.Add(this.log_out_btn);
            this.Controls.Add(this.login_btn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ID_label);
            this.Controls.Add(this.PW_Box);
            this.Controls.Add(this.ID_Box);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDailyResult)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox ID_Box;
        private System.Windows.Forms.TextBox PW_Box;
        private System.Windows.Forms.Label ID_label;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button login_btn;
        private System.Windows.Forms.Button log_out_btn;
        private System.Windows.Forms.Label logout_label;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button cafeMoca_btn;
        private System.Windows.Forms.Button Americano_btn;
        private System.Windows.Forms.Label normal_state_label;
        private System.Windows.Forms.DataGridView dgvDailyResult;
        private System.Windows.Forms.Button Latte_btn;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 메뉴MToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 메뉴추가AToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 메뉴변경TToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 로그LToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 로그기록확인ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 통계ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 통계확인ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 통계MToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 통계확인ToolStripMenuItem1;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCoffeeId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCoffeeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineTotal;
        private System.Windows.Forms.Button btnCartClear;
        private System.Windows.Forms.Button btnCartRemove;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Label lblCartTotal;
        private System.Windows.Forms.Button btnOrderSearch;
    }
}

