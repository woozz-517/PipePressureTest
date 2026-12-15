namespace PipePressureTest
{
    partial class LoginForm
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
            tbPassword = new TextBox();
            lblAccessLevel = new Label();
            lblPassword = new Label();
            btnCancel = new Button();
            btnOperator = new Button();
            btnAdministrator = new Button();
            pnlLoginAction = new Panel();
            btnLogin = new Button();
            pnlLoginFooter = new Panel();
            pnlLine2 = new Panel();
            lblVersion = new Label();
            lblLoginTitle = new Label();
            pnlLoginInput = new Panel();
            pnlLine1 = new Panel();
            lblAccessLevelValue = new Label();
            pnlLoginMode = new Panel();
            pnlLoginHeader = new Panel();
            lblPasswordValue = new Label();
            lblPasswordTitle = new Label();
            lblLoginHeaderSubTitle = new Label();
            lblLoginHeaderTitle = new Label();
            pnlLoginAction.SuspendLayout();
            pnlLoginFooter.SuspendLayout();
            pnlLoginInput.SuspendLayout();
            pnlLoginMode.SuspendLayout();
            pnlLoginHeader.SuspendLayout();
            SuspendLayout();
            // 
            // tbPassword
            // 
            tbPassword.BackColor = Color.White;
            tbPassword.BorderStyle = BorderStyle.FixedSingle;
            tbPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            tbPassword.ForeColor = Color.FromArgb(30, 41, 59);
            tbPassword.Location = new Point(356, 66);
            tbPassword.Name = "tbPassword";
            tbPassword.Size = new Size(316, 25);
            tbPassword.TabIndex = 0;
            tbPassword.UseSystemPasswordChar = true;
            // 
            // lblAccessLevel
            // 
            lblAccessLevel.AutoSize = true;
            lblAccessLevel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblAccessLevel.ForeColor = Color.FromArgb(100, 116, 139);
            lblAccessLevel.Location = new Point(161, 25);
            lblAccessLevel.Name = "lblAccessLevel";
            lblAccessLevel.Size = new Size(73, 15);
            lblAccessLevel.TabIndex = 1;
            lblAccessLevel.Text = "Access Level";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblPassword.ForeColor = Color.FromArgb(100, 116, 139);
            lblPassword.Location = new Point(161, 69);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(57, 15);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(174, 186, 202);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 243, 247);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
            btnCancel.Location = new Point(672, 14);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(96, 41);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOperator
            // 
            btnOperator.BackColor = Color.White;
            btnOperator.Cursor = Cursors.Hand;
            btnOperator.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnOperator.FlatAppearance.MouseDownBackColor = Color.FromArgb(217, 229, 245);
            btnOperator.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 252);
            btnOperator.FlatStyle = FlatStyle.Flat;
            btnOperator.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnOperator.ForeColor = Color.Black;
            btnOperator.Location = new Point(70, 108);
            btnOperator.Name = "btnOperator";
            btnOperator.Size = new Size(311, 107);
            btnOperator.TabIndex = 4;
            btnOperator.Text = "Operator";
            btnOperator.UseVisualStyleBackColor = false;
            btnOperator.Click += btnOperator_Click;
            // 
            // btnAdministrator
            // 
            btnAdministrator.BackColor = Color.White;
            btnAdministrator.Cursor = Cursors.Hand;
            btnAdministrator.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnAdministrator.FlatAppearance.MouseDownBackColor = Color.FromArgb(217, 229, 245);
            btnAdministrator.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 252);
            btnAdministrator.FlatStyle = FlatStyle.Flat;
            btnAdministrator.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnAdministrator.ForeColor = Color.Black;
            btnAdministrator.Location = new Point(417, 108);
            btnAdministrator.Name = "btnAdministrator";
            btnAdministrator.Size = new Size(311, 107);
            btnAdministrator.TabIndex = 4;
            btnAdministrator.Text = "Administrator";
            btnAdministrator.UseVisualStyleBackColor = false;
            btnAdministrator.Click += btnAdministrator_Click;
            // 
            // pnlLoginAction
            // 
            pnlLoginAction.BackColor = Color.FromArgb(248, 250, 252);
            pnlLoginAction.Controls.Add(btnLogin);
            pnlLoginAction.Controls.Add(pnlLoginFooter);
            pnlLoginAction.Controls.Add(btnCancel);
            pnlLoginAction.Dock = DockStyle.Bottom;
            pnlLoginAction.Location = new Point(0, 363);
            pnlLoginAction.Name = "pnlLoginAction";
            pnlLoginAction.Size = new Size(784, 98);
            pnlLoginAction.TabIndex = 5;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(23, 105, 170);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(14, 72, 120);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(18, 88, 145);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(546, 14);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(96, 41);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Log in";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // pnlLoginFooter
            // 
            pnlLoginFooter.BackColor = Color.FromArgb(39, 57, 86);
            pnlLoginFooter.Controls.Add(pnlLine2);
            pnlLoginFooter.Controls.Add(lblVersion);
            pnlLoginFooter.Controls.Add(lblLoginTitle);
            pnlLoginFooter.Dock = DockStyle.Bottom;
            pnlLoginFooter.Location = new Point(0, 66);
            pnlLoginFooter.Name = "pnlLoginFooter";
            pnlLoginFooter.Size = new Size(784, 32);
            pnlLoginFooter.TabIndex = 0;
            // 
            // pnlLine2
            // 
            pnlLine2.BackColor = Color.FromArgb(203, 213, 225);
            pnlLine2.Dock = DockStyle.Top;
            pnlLine2.ForeColor = SystemColors.Control;
            pnlLine2.Location = new Point(0, 0);
            pnlLine2.Name = "pnlLine2";
            pnlLine2.Size = new Size(784, 1);
            pnlLine2.TabIndex = 3;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
            lblVersion.ForeColor = Color.FromArgb(185, 201, 217);
            lblVersion.Location = new Point(707, 9);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(45, 13);
            lblVersion.TabIndex = 1;
            lblVersion.Text = "v1.2.3.0";
            // 
            // lblLoginTitle
            // 
            lblLoginTitle.AutoSize = true;
            lblLoginTitle.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
            lblLoginTitle.ForeColor = Color.FromArgb(185, 201, 217);
            lblLoginTitle.Location = new Point(33, 9);
            lblLoginTitle.Name = "lblLoginTitle";
            lblLoginTitle.Size = new Size(216, 13);
            lblLoginTitle.TabIndex = 0;
            lblLoginTitle.Text = "Semiconductor Pipe Pressure Test System";
            // 
            // pnlLoginInput
            // 
            pnlLoginInput.BackColor = Color.White;
            pnlLoginInput.Controls.Add(pnlLine1);
            pnlLoginInput.Controls.Add(lblAccessLevelValue);
            pnlLoginInput.Controls.Add(lblAccessLevel);
            pnlLoginInput.Controls.Add(lblPassword);
            pnlLoginInput.Controls.Add(tbPassword);
            pnlLoginInput.Dock = DockStyle.Bottom;
            pnlLoginInput.Location = new Point(0, 250);
            pnlLoginInput.Name = "pnlLoginInput";
            pnlLoginInput.Size = new Size(784, 113);
            pnlLoginInput.TabIndex = 5;
            // 
            // pnlLine1
            // 
            pnlLine1.BackColor = Color.FromArgb(203, 213, 225);
            pnlLine1.ForeColor = SystemColors.Control;
            pnlLine1.Location = new Point(142, 0);
            pnlLine1.Name = "pnlLine1";
            pnlLine1.Size = new Size(500, 1);
            pnlLine1.TabIndex = 3;
            // 
            // lblAccessLevelValue
            // 
            lblAccessLevelValue.AutoSize = true;
            lblAccessLevelValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblAccessLevelValue.ForeColor = Color.FromArgb(23, 105, 170);
            lblAccessLevelValue.Location = new Point(356, 25);
            lblAccessLevelValue.Name = "lblAccessLevelValue";
            lblAccessLevelValue.Size = new Size(0, 19);
            lblAccessLevelValue.TabIndex = 2;
            // 
            // pnlLoginMode
            // 
            pnlLoginMode.BackColor = Color.FromArgb(248, 250, 252);
            pnlLoginMode.Controls.Add(pnlLoginHeader);
            pnlLoginMode.Controls.Add(btnOperator);
            pnlLoginMode.Controls.Add(btnAdministrator);
            pnlLoginMode.Dock = DockStyle.Fill;
            pnlLoginMode.ForeColor = Color.Black;
            pnlLoginMode.Location = new Point(0, 0);
            pnlLoginMode.Name = "pnlLoginMode";
            pnlLoginMode.Size = new Size(784, 250);
            pnlLoginMode.TabIndex = 5;
            // 
            // pnlLoginHeader
            // 
            pnlLoginHeader.BackColor = Color.FromArgb(39, 57, 86);
            pnlLoginHeader.Controls.Add(lblPasswordValue);
            pnlLoginHeader.Controls.Add(lblPasswordTitle);
            pnlLoginHeader.Controls.Add(lblLoginHeaderSubTitle);
            pnlLoginHeader.Controls.Add(lblLoginHeaderTitle);
            pnlLoginHeader.Dock = DockStyle.Top;
            pnlLoginHeader.Location = new Point(0, 0);
            pnlLoginHeader.Name = "pnlLoginHeader";
            pnlLoginHeader.Size = new Size(784, 90);
            pnlLoginHeader.TabIndex = 5;
            // 
            // lblPasswordValue
            // 
            lblPasswordValue.AutoSize = true;
            lblPasswordValue.BackColor = Color.Transparent;
            lblPasswordValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblPasswordValue.ForeColor = Color.FromArgb(210, 220, 232);
            lblPasswordValue.Location = new Point(682, 55);
            lblPasswordValue.Name = "lblPasswordValue";
            lblPasswordValue.Size = new Size(12, 15);
            lblPasswordValue.TabIndex = 0;
            lblPasswordValue.Text = "-";
            lblPasswordValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPasswordTitle
            // 
            lblPasswordTitle.AutoSize = true;
            lblPasswordTitle.BackColor = Color.Transparent;
            lblPasswordTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblPasswordTitle.ForeColor = Color.FromArgb(210, 220, 232);
            lblPasswordTitle.Location = new Point(642, 55);
            lblPasswordTitle.Name = "lblPasswordTitle";
            lblPasswordTitle.Size = new Size(34, 15);
            lblPasswordTitle.TabIndex = 0;
            lblPasswordTitle.Text = "PW : ";
            lblPasswordTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLoginHeaderSubTitle
            // 
            lblLoginHeaderSubTitle.AutoSize = true;
            lblLoginHeaderSubTitle.BackColor = Color.Transparent;
            lblLoginHeaderSubTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblLoginHeaderSubTitle.ForeColor = Color.FromArgb(210, 220, 232);
            lblLoginHeaderSubTitle.Location = new Point(21, 44);
            lblLoginHeaderSubTitle.Name = "lblLoginHeaderSubTitle";
            lblLoginHeaderSubTitle.Size = new Size(225, 15);
            lblLoginHeaderSubTitle.TabIndex = 0;
            lblLoginHeaderSubTitle.Text = "Semiconductor Pipe Pressure Test System";
            lblLoginHeaderSubTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLoginHeaderTitle
            // 
            lblLoginHeaderTitle.AutoSize = true;
            lblLoginHeaderTitle.BackColor = Color.Transparent;
            lblLoginHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblLoginHeaderTitle.ForeColor = Color.White;
            lblLoginHeaderTitle.Location = new Point(21, 17);
            lblLoginHeaderTitle.Name = "lblLoginHeaderTitle";
            lblLoginHeaderTitle.Size = new Size(124, 21);
            lblLoginHeaderTitle.TabIndex = 0;
            lblLoginHeaderTitle.Text = "SYSTEM LOGIN";
            lblLoginHeaderTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LoginForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(784, 461);
            ControlBox = false;
            Controls.Add(pnlLoginMode);
            Controls.Add(pnlLoginInput);
            Controls.Add(pnlLoginAction);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "System Login";
            pnlLoginAction.ResumeLayout(false);
            pnlLoginFooter.ResumeLayout(false);
            pnlLoginFooter.PerformLayout();
            pnlLoginInput.ResumeLayout(false);
            pnlLoginInput.PerformLayout();
            pnlLoginMode.ResumeLayout(false);
            pnlLoginHeader.ResumeLayout(false);
            pnlLoginHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TextBox tbPassword;
        private Label lblAccessLevel;
        private Label lblPassword;
        private Button btnCancel;
        private Button btnOperator;
        private Button btnAdministrator;
        private Panel pnlLoginAction;
        private Panel pnlLoginInput;
        private Panel pnlLoginMode;
        private Button button3;
        private Panel pnlLoginFooter;
        private Label lblLoginTitle;
        private Label lblVersion;
        private Panel pnlLine1;
        private Label lblAccessLevelValue;
        private Button btnLogin;
        private Panel pnlLine2;
        private Panel pnlLoginHeader;
        private Label lblLoginHeaderSubTitle;
        private Label lblLoginHeaderTitle;
        private Label lblPasswordValue;
        private Label lblPasswordTitle;
    }
}