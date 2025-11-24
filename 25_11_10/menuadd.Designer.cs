namespace _25_11_10
{
    partial class menuadd
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.new_Coffen_label = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.new_coffee_name = new System.Windows.Forms.TextBox();
            this.new_Coffee_price = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // new_Coffen_label
            // 
            this.new_Coffen_label.AutoSize = true;
            this.new_Coffen_label.Location = new System.Drawing.Point(84, 68);
            this.new_Coffen_label.Name = "new_Coffen_label";
            this.new_Coffen_label.Size = new System.Drawing.Size(62, 15);
            this.new_Coffen_label.TabIndex = 0;
            this.new_Coffen_label.Text = "커피명 :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(69, 118);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "커피가격 :";
            // 
            // new_coffee_name
            // 
            this.new_coffee_name.Location = new System.Drawing.Point(163, 65);
            this.new_coffee_name.Name = "new_coffee_name";
            this.new_coffee_name.Size = new System.Drawing.Size(187, 25);
            this.new_coffee_name.TabIndex = 2;
            this.new_coffee_name.TextChanged += new System.EventHandler(this.new_coffee_name_TextChanged);
            // 
            // new_Coffee_price
            // 
            this.new_Coffee_price.Location = new System.Drawing.Point(163, 115);
            this.new_Coffee_price.Name = "new_Coffee_price";
            this.new_Coffee_price.Size = new System.Drawing.Size(187, 25);
            this.new_Coffee_price.TabIndex = 3;
            this.new_Coffee_price.TextChanged += new System.EventHandler(this.new_Coffee_price_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(163, 170);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(187, 65);
            this.button1.TabIndex = 4;
            this.button1.Text = "추가하기";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // menuadd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(476, 294);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.new_Coffee_price);
            this.Controls.Add(this.new_coffee_name);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.new_Coffen_label);
            this.Name = "menuadd";
            this.Text = "menuadd";
            this.Load += new System.EventHandler(this.menuadd_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label new_Coffen_label;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox new_coffee_name;
        private System.Windows.Forms.TextBox new_Coffee_price;
        private System.Windows.Forms.Button button1;
    }
}