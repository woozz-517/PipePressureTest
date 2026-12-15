namespace PipePressureTest
{
    partial class TestResultForm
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
            lblHistoryTitle = new Label();
            lvHistory = new ListView();
            colDateTime = new ColumnHeader();
            colEquipment = new ColumnHeader();
            colFluid = new ColumnHeader();
            colLine = new ColumnHeader();
            colInjectionPressure = new ColumnHeader();
            colFinalPressure = new ColumnHeader();
            colJudgment = new ColumnHeader();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblHistoryTitle
            // 
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Font = new Font("맑은 고딕", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblHistoryTitle.ForeColor = Color.FromArgb(23, 50, 79);
            lblHistoryTitle.Location = new Point(12, 15);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Size = new Size(159, 20);
            lblHistoryTitle.TabIndex = 0;
            lblHistoryTitle.Text = "테스트 검사 결과 목록";
            // 
            // lvHistory
            // 
            lvHistory.BackColor = Color.White;
            lvHistory.BorderStyle = BorderStyle.FixedSingle;
            lvHistory.Columns.AddRange(new ColumnHeader[] { colDateTime, colEquipment, colFluid, colLine, colInjectionPressure, colFinalPressure, colJudgment });
            lvHistory.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lvHistory.ForeColor = Color.FromArgb(30, 41, 59);
            lvHistory.FullRowSelect = true;
            lvHistory.GridLines = true;
            lvHistory.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvHistory.Location = new Point(10, 45);
            lvHistory.Margin = new Padding(3, 2, 3, 2);
            lvHistory.Name = "lvHistory";
            lvHistory.Size = new Size(762, 366);
            lvHistory.TabIndex = 1;
            lvHistory.UseCompatibleStateImageBehavior = false;
            lvHistory.View = View.Details;
            // 
            // colDateTime
            // 
            colDateTime.Text = "검사 일시";
            colDateTime.Width = 160;
            // 
            // colEquipment
            // 
            colEquipment.Text = "장비 번호";
            colEquipment.Width = 140;
            // 
            // colFluid
            // 
            colFluid.Text = "유체 종류";
            colFluid.Width = 89;
            // 
            // colLine
            // 
            colLine.Text = "배관 라인";
            colLine.Width = 80;
            // 
            // colInjectionPressure
            // 
            colInjectionPressure.Text = "주입 압력";
            colInjectionPressure.Width = 100;
            // 
            // colFinalPressure
            // 
            colFinalPressure.Text = "최종 압력";
            colFinalPressure.Width = 100;
            // 
            // colJudgment
            // 
            colJudgment.Text = "판정 결과";
            colJudgment.Width = 90;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(23, 105, 170);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(14, 72, 120);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(18, 88, 145);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(681, 420);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(92, 33);
            btnClose.TabIndex = 2;
            btnClose.Text = "닫기";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // TestResultForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(784, 461);
            ControlBox = false;
            Controls.Add(btnClose);
            Controls.Add(lvHistory);
            Controls.Add(lblHistoryTitle);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "TestResultForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "테스트 검사 결과 관리";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHistoryTitle;
        private ListView lvHistory;
        private ColumnHeader colDateTime;
        private ColumnHeader colEquipment;
        private ColumnHeader colFluid;
        private ColumnHeader colLine;
        private ColumnHeader colInjectionPressure;
        private ColumnHeader colFinalPressure;
        private ColumnHeader colJudgment;
        private Button btnClose;
    }
}