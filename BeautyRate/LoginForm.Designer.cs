namespace BeautyRate
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            txtAdminPassword = new TextBox();
            label4 = new Label();
            btnLoginAdmin = new Button();
            label3 = new Label();
            btnLoginUser = new Button();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(260, 40);
            label1.Name = "label1";
            label1.Size = new Size(220, 50);
            label1.TabIndex = 0;
            label1.Text = "BeautyRate";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(275, 90);
            label2.Name = "label2";
            label2.Size = new Size(177, 25);
            label2.TabIndex = 1;
            label2.Text = "Оцените наш салон!";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(224, 224, 224);
            groupBox1.Controls.Add(panel1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnLoginAdmin);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnLoginUser);
            groupBox1.Location = new Point(150, 140);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(400, 289);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Вход";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 192, 255);
            panel1.Controls.Add(txtAdminPassword);
            panel1.Location = new Point(50, 169);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(3);
            panel1.Size = new Size(300, 32);
            panel1.TabIndex = 6;
            // 
            // txtAdminPassword
            // 
            txtAdminPassword.Location = new Point(0, 0);
            txtAdminPassword.Name = "txtAdminPassword";
            txtAdminPassword.Size = new Size(300, 27);
            txtAdminPassword.TabIndex = 4;
            txtAdminPassword.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            label4.ForeColor = Color.Gray;
            label4.Location = new Point(50, 114);
            label4.Name = "label4";
            label4.Size = new Size(300, 20);
            label4.TabIndex = 5;
            label4.Text = "—— ИЛИ ——";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLoginAdmin
            // 
            btnLoginAdmin.BackColor = Color.Silver;
            btnLoginAdmin.FlatAppearance.BorderSize = 0;
            btnLoginAdmin.FlatStyle = FlatStyle.Flat;
            btnLoginAdmin.Location = new Point(50, 207);
            btnLoginAdmin.Name = "btnLoginAdmin";
            btnLoginAdmin.Size = new Size(300, 40);
            btnLoginAdmin.TabIndex = 3;
            btnLoginAdmin.Text = "Войти как администратор";
            btnLoginAdmin.UseVisualStyleBackColor = false;
            btnLoginAdmin.Click += btnLoginAdmin_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(6, 146);
            label3.Name = "label3";
            label3.Size = new Size(185, 20);
            label3.TabIndex = 1;
            label3.Text = "Пароль администратора:";
            label3.Click += label3_Click;
            // 
            // btnLoginUser
            // 
            btnLoginUser.BackColor = Color.FromArgb(255, 128, 255);
            btnLoginUser.FlatAppearance.BorderSize = 0;
            btnLoginUser.FlatStyle = FlatStyle.Flat;
            btnLoginUser.ForeColor = Color.White;
            btnLoginUser.Location = new Point(50, 35);
            btnLoginUser.Name = "btnLoginUser";
            btnLoginUser.Size = new Size(300, 45);
            btnLoginUser.TabIndex = 0;
            btnLoginUser.Text = "Войти как пользователь";
            btnLoginUser.UseVisualStyleBackColor = false;
            btnLoginUser.Click += btnLoginUser_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(700, 500);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BeautyRate - Вход";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
        private Label label3;
        private Button btnLoginUser;
        private Button btnLoginAdmin;
        private TextBox txtAdminPassword;
        private Label label4;
        private Panel panel1;
    }
}
