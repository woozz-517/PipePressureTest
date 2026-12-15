namespace PipePressureTest
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        // 로그인 모드 생성자, 필드
        string accessLevel;
        public MainForm(string accessLevel)
        {
            InitializeComponent();

            this.accessLevel = accessLevel;
        }

        // 결과 관리 폼 객체
        ResultForm resultform = new ResultForm();
        //테스트 결과 관리 폼 객체
        TestResultForm testResultForm = new TestResultForm();

        // 필드
        double standardPressure = 0;
        double currentPressure = 0;
        double injectionPressure = 0;
        DateTime startTime;

        int pressureTestTime = 0;

        string judgmentResult = "";

        // 검사 진행 필드
        Random random = new Random();
        double pressureDropRate = 0;
        double finalPressure = 0;
        double allowedPressureDropRate = 5.0;

        // 폼 로드
        private void MainForm_Load(object sender, EventArgs e)
        {
            SetSystemStatus("SYSTEM READY", Color.DodgerBlue);
            lblCurrentTimeValue.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            lblSystemMessageValue.Text = "검사 조건을 설정하세요.";
            lblSimulationMessage.Text = "시뮬레이션 대기";

            if (accessLevel == "Operator")
            {
                pnlNormalMode.Visible = true;
                pnlAdminMode.Visible = false;
            }
            else if (accessLevel == "Administrator")
            {
                pnlNormalMode.Visible = false;
                pnlAdminMode.Visible = true;
            }
        }

        // 시스템 상태 변경 메서드
        private void SetSystemStatus(string status, Color color)
        {
            lblSystemStatus.Text = status;
            lblSystemLamp.ForeColor = color;
        }

        // 조작자 검사 조건 메서드
        private void SystemMessage()
        {
            if (cbNormalEquiment.Text != "" &&
                cbNormalFluid.Text != "" &&
                cbNormalLine.Text != "" &&
                nudNormalInjectionPressure.Value > 0)
            {
                lblSystemMessageValue.Text = "검사 준비가 완료되었습니다.";
            }
            else
            {
                lblSystemMessageValue.Text = "검사 조건을 설정하세요.";
            }
        }

        // 관리자 검사 조건 메서드
        private void AdminSystemMessage()
        {
            if (cbAdminEquipment.Text != "" &&
                cbAdminFluid.Text != "" &&
                cbAdminLine.Text != "" &&
                nudAdminInjectionPressure.Value > 0)
            {
                lblSystemMessageValue.Text = "검사 준비가 완료되었습니다.";
            }
            else
            {
                lblSystemMessageValue.Text = "검사 조건을 설정하세요.";
            }
        }

        // 해더 날짜 타이머
        private void timerCurrentTime_Tick(object sender, EventArgs e)
        {
            lblCurrentTimeValue.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        //////////// 일반 모드
        // 장비 번호
        private void cbNormalEquiment_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbNormalFluid.Items.Clear();
            cbNormalLine.Items.Clear();
            cbNormalFluid.Text = "";
            cbNormalLine.Text = "";
            lblNormalStandardPressureValue.Text = "-";
            standardPressure = 0;

            switch (cbNormalEquiment.SelectedIndex)
            {
                case 0:
                case 1:
                case 2:
                    cbNormalFluid.Items.Add("CDA");
                    cbNormalFluid.Items.Add("PN2");
                    cbNormalFluid.Items.Add("PAr");
                    cbNormalFluid.Items.Add("SiH4");
                    cbNormalFluid.Items.Add("NH3");
                    break;

                case 3:
                    cbNormalFluid.Items.Add("GN2");
                    cbNormalFluid.Items.Add("CDA");
                    cbNormalFluid.Items.Add("PN2");
                    cbNormalFluid.Items.Add("PO2");
                    cbNormalFluid.Items.Add("PAr");
                    break;

                case 4:
                case 5:
                    cbNormalFluid.Items.Add("PN2");
                    cbNormalFluid.Items.Add("PHe");
                    cbNormalFluid.Items.Add("PAr");
                    cbNormalFluid.Items.Add("C4F6");
                    cbNormalFluid.Items.Add("CF4");
                    break;
            }
            SystemMessage();
        }

        // 유체 종류
        private void cbNormalFluid_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbNormalLine.Items.Clear();
            cbNormalLine.Text = "";
            lblNormalStandardPressureValue.Text = "-";
            standardPressure = 0;

            switch (cbNormalEquiment.SelectedIndex)
            {
                case 0:
                    switch (cbNormalFluid.Text)
                    {
                        case "CDA":
                            cbNormalLine.Items.Add("B1");
                            cbNormalLine.Items.Add("B4");
                            cbNormalLine.Items.Add("B7");

                            standardPressure = 6;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PN2":
                            cbNormalLine.Items.Add("B2");
                            cbNormalLine.Items.Add("B5");
                            cbNormalLine.Items.Add("B8");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PAr":
                            cbNormalLine.Items.Add("B3");
                            cbNormalLine.Items.Add("B6");
                            cbNormalLine.Items.Add("B9");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "SiH4":
                            cbNormalLine.Items.Add("T1");
                            cbNormalLine.Items.Add("T3");

                            standardPressure = 10;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "NH3":
                            cbNormalLine.Items.Add("T2");
                            cbNormalLine.Items.Add("T4");

                            standardPressure = 10;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;
                    }
                    break;

                case 1:
                    switch (cbNormalFluid.Text)
                    {
                        case "CDA":
                            cbNormalLine.Items.Add("B1");
                            cbNormalLine.Items.Add("B4");

                            standardPressure = 6;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PN2":
                            cbNormalLine.Items.Add("B2");
                            cbNormalLine.Items.Add("B5");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PAr":
                            cbNormalLine.Items.Add("B3");
                            cbNormalLine.Items.Add("B6");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "SiH4":
                            cbNormalLine.Items.Add("T1");
                            cbNormalLine.Items.Add("T3");

                            standardPressure = 10;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "NH3":
                            cbNormalLine.Items.Add("T2");
                            cbNormalLine.Items.Add("T4");

                            standardPressure = 10;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;
                    }
                    break;

                case 2:
                    switch (cbNormalFluid.Text)
                    {
                        case "CDA":
                            cbNormalLine.Items.Add("B1");
                            cbNormalLine.Items.Add("B4");
                            cbNormalLine.Items.Add("B7");

                            standardPressure = 6;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PN2":
                            cbNormalLine.Items.Add("B2");
                            cbNormalLine.Items.Add("B5");
                            cbNormalLine.Items.Add("B8");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PAr":
                            cbNormalLine.Items.Add("B3");
                            cbNormalLine.Items.Add("B6");
                            cbNormalLine.Items.Add("B9");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "SiH4":
                            cbNormalLine.Items.Add("T1");
                            cbNormalLine.Items.Add("T3");

                            standardPressure = 10;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "NH3":
                            cbNormalLine.Items.Add("T2");
                            cbNormalLine.Items.Add("T4");

                            standardPressure = 10;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;
                    }
                    break;

                case 3:
                    switch (cbNormalFluid.Text)
                    {
                        case "GN2":
                            cbNormalLine.Items.Add("B1");
                            cbNormalLine.Items.Add("B6");

                            standardPressure = 6;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "CDA":
                            cbNormalLine.Items.Add("B2");
                            cbNormalLine.Items.Add("B7");

                            standardPressure = 6;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PN2":
                            cbNormalLine.Items.Add("B3");
                            cbNormalLine.Items.Add("B8");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PO2":
                            cbNormalLine.Items.Add("B4");
                            cbNormalLine.Items.Add("B9");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PAr":
                            cbNormalLine.Items.Add("B5");
                            cbNormalLine.Items.Add("B10");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;
                    }
                    break;

                case 4:
                    switch (cbNormalFluid.Text)
                    {
                        case "PN2":
                            cbNormalLine.Items.Add("B1");
                            cbNormalLine.Items.Add("B4");
                            cbNormalLine.Items.Add("B7");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PHe":
                            cbNormalLine.Items.Add("B2");
                            cbNormalLine.Items.Add("B5");
                            cbNormalLine.Items.Add("B8");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PAr":
                            cbNormalLine.Items.Add("B3");
                            cbNormalLine.Items.Add("B6");
                            cbNormalLine.Items.Add("B9");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "C4F6":
                            cbNormalLine.Items.Add("T1");
                            cbNormalLine.Items.Add("T3");

                            standardPressure = 10;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "CF4":
                            cbNormalLine.Items.Add("T2");
                            cbNormalLine.Items.Add("T4");

                            standardPressure = 10;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;
                    }
                    break;

                case 5:
                    switch (cbNormalFluid.Text)
                    {
                        case "PN2":
                            cbNormalLine.Items.Add("B1");
                            cbNormalLine.Items.Add("B4");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PHe":
                            cbNormalLine.Items.Add("B2");
                            cbNormalLine.Items.Add("B5");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PAr":
                            cbNormalLine.Items.Add("B3");
                            cbNormalLine.Items.Add("B6");

                            standardPressure = 8;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "C4F6":
                            cbNormalLine.Items.Add("T1");
                            cbNormalLine.Items.Add("T3");

                            standardPressure = 10;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "CF4":
                            cbNormalLine.Items.Add("T2");
                            cbNormalLine.Items.Add("T4");

                            standardPressure = 10;
                            lblNormalStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;
                    }
                    break;

            }
            SystemMessage();

        }

        // 배관 라인
        private void cbNormalLine_SelectedIndexChanged(object sender, EventArgs e)
        {
            SystemMessage();
        }

        // 주입 압력
        private void nudNormalInjectionPressure_ValueChanged(object sender, EventArgs e)
        {
            SystemMessage();
        }

        // 검사 시작
        private void btnNormalStart_Click(object sender, EventArgs e)
        {
            if (cbNormalEquiment.Text == "" || cbNormalFluid.Text == "" || cbNormalLine.Text == "")
            {
                MessageBox.Show("검사 조건을 모두 선택하세요.");
                return;
            }

            if (nudNormalInjectionPressure.Value == 0)
            {
                MessageBox.Show("주입 압력을 입력하세요.");
                return;
            }

            if ((double)nudNormalInjectionPressure.Value > standardPressure + 2)
            {
                MessageBox.Show(
                    $"주입 압력은 기준 압력보다 2kgf/cm²를 초과하여 설정할 수 없습니다.\n" +
                    $"최대 주입 압력: {standardPressure + 2:F1}kgf/cm²");

                return;
            }


            MessageBox.Show("검사를 시작합니다.");
            SetSystemStatus("SYSTEM RUNNING", Color.Orange);
            ResetTestResult();
            lblSystemMessageValue.Text = "검사를 시작합니다.";
            lblSimulationMessage.Text = "시뮬레이션 진행";

            double monitorStandardPressure = standardPressure;
            injectionPressure = (double)nudNormalInjectionPressure.Value;
            double monitorDifference = injectionPressure - monitorStandardPressure;

            currentPressure = 0;
            pbPressureProgress.Value = 0;
            lblCurrentPressureValue.Text = "0.0";
            lblPressureProgressPrecent.Text = "0%";
            lblInspectionStatusValue.Text = "압력 주입 중";

            pnlPipeFlow1.Width = 0;
            pnlPipeFlow2.Height = 0;
            pnlPipeFlow3.Width = 0;
            pnlPipeFlow4.Height = 0;
            pnlPipeFlow5.Width = 0;

            lblMonitorStandardPressureValue.Text = monitorStandardPressure.ToString("F1");
            lblMonitorInjectionPressureValue.Text = injectionPressure.ToString("F1");
            lblMonitorPressureDifferenceValue.Text = monitorDifference.ToString("F1");

            startTime = DateTime.Now;

            timerInjectPressure.Start();
        }

        // 압력 주입 타이머
        private void timerInjectPressure_Tick(object sender, EventArgs e)
        {
            currentPressure += 0.1;

            if (currentPressure >= injectionPressure)
            {
                currentPressure = injectionPressure;
            }

            double pressurePercent = currentPressure / injectionPressure * 100;

            pbPressureProgress.Value = (int)pressurePercent;

            lblPressureProgressPrecent.Text = pressurePercent.ToString("F0") + "%";
            lblCurrentPressureValue.Text = currentPressure.ToString("F1");

            TimeSpan elapsedTime = DateTime.Now - startTime;
            lblElapsedTimeValue.Text = elapsedTime.ToString(@"mm\:ss");


            PipeFlow(pressurePercent);

            if (currentPressure >= injectionPressure)
            {
                timerInjectPressure.Stop();

                if (injectionPressure < standardPressure)
                {
                    lblInspectionStatusValue.Text = "주입 압력 부족";
                    lblSystemMessageValue.Text = "기준 압력보다 낮습니다. 주입 압력을 다시 설정하세요.";
                    SetSystemStatus("SYSTEM ERROR", Color.Red);

                    MessageBox.Show("주입 압력이 기준 압력보다 낮습니다.\n" + "주입 압력을 다시 설정하세요.");
                }
                else
                {
                    lblInspectionStatusValue.Text = "압력 유지중";
                    lblSystemMessageValue.Text = "검사가 진행 중입니다.";
                    pressureTestTime = 0;
                    timerPressureTest.Start();
                }
            }
        }

        // 시뮬레이션 배관 패널 매서드
        private void PipeFlow(double pressurePercent)
        {
            if (pressurePercent <= 20)
            {
                pnlPipeFlow1.Width = (int)(pnlPipeBase1.Width * pressurePercent / 20);
            }
            else
            {
                pnlPipeFlow1.Width = pnlPipeBase1.Width;
            }

            if (pressurePercent > 20 && pressurePercent <= 40)
            {
                pnlPipeFlow2.Height = (int)(pnlPipeBase2.Height * (pressurePercent - 20) / 20);
            }
            else if (pressurePercent > 40)
            {
                pnlPipeFlow2.Height = pnlPipeBase2.Height;
            }

            if (pressurePercent > 40 && pressurePercent <= 60)
            {
                pnlPipeFlow3.Width = (int)(pnlPipeBase3.Width * (pressurePercent - 40) / 20);
            }
            else if (pressurePercent > 60)
            {
                pnlPipeFlow3.Width = pnlPipeBase3.Width;
            }

            if (pressurePercent > 60 && pressurePercent <= 80)
            {
                pnlPipeFlow4.Height = (int)(pnlPipeBase4.Height * (pressurePercent - 60) / 20);
            }
            else if (pressurePercent > 80)
            {
                pnlPipeFlow4.Height = pnlPipeBase4.Height;
            }

            if (pressurePercent > 80 && pressurePercent <= 100)
            {
                pnlPipeFlow5.Width = (int)(pnlPipeBase5.Width * (pressurePercent - 80) / 20);
            }
        }

        // 검사 진행 메서드 랜덤값
        private void CreateInspectionResult()
        {
            int resultChance = random.Next(1, 101);

            if (resultChance <= 80)
            {
                pressureDropRate = random.NextDouble() * 5.0;
            }
            else
            {
                pressureDropRate = 5.1 + random.NextDouble() * 4.9;
            }

            finalPressure =
                injectionPressure - injectionPressure * pressureDropRate / 100;

            currentPressure = finalPressure;

            lblCurrentPressureValue.Text = currentPressure.ToString("F1");

            if (pressureDropRate <= allowedPressureDropRate)
            {
                judgmentResult = "합격";
                SetSystemStatus("SYSTEM COMPLETE", Color.LimeGreen);

                lblInspectionStatusValue.Text = "완료";
                lblSystemMessageValue.Text = "배관 압력 검사가 정상 완료되었습니다.";

                MessageBox.Show("검사 결과: 합격\n" +
                                $"최종 압력: {finalPressure:F1}kgf/cm²\n" +
                                $"압력 저하율: {pressureDropRate:F1}%",
                                "검사 완료");

                TestResult();
            }
            else
            {
                judgmentResult = "불합격";
                SetSystemStatus("SYSTEM COMPLETE", Color.LimeGreen);

                lblInspectionStatusValue.Text = "완료";
                lblSystemMessageValue.Text = "압력 저하율이 허용 범위를 초과했습니다.";

                MessageBox.Show("검사 결과: 불합격\n" +
                                $"최종 압력: {finalPressure:F1}kgf/cm²\n" +
                                $"압력 저하율: {pressureDropRate:F1}%",
                                "검사 완료");

                TestResult();
            }

            lblSimulationMessage.Text = "시뮬레이션 완료";
        }

        // 관리자 검사 진행 메서드
        private void CreateAdminInspectionResult()
        {
            if (rdoPass.Checked)
            {
                pressureDropRate = random.NextDouble() * 5.0;
                judgmentResult = "합격";
            }
            else if (rdoFail.Checked)
            {
                pressureDropRate = 5.1 + random.NextDouble() * 4.9;
                judgmentResult = "불합격";
            }

            finalPressure =
                injectionPressure - injectionPressure * pressureDropRate / 100;

            currentPressure = finalPressure;

            lblCurrentPressureValue.Text = currentPressure.ToString("F1");

            if (judgmentResult == "합격")
            {
                SetSystemStatus("SYSTEM COMPLETE", Color.LimeGreen);

                lblInspectionStatusValue.Text = "완료";
                lblSystemMessageValue.Text = "배관 압력 검사가 정상 완료되었습니다.";

                MessageBox.Show(
                    "검사 결과: 합격\n" +
                    $"최종 압력: {finalPressure:F1}kgf/cm²\n" +
                    $"압력 저하율: {pressureDropRate:F1}%",
                    "검사 완료");
            }
            else
            {
                SetSystemStatus("SYSTEM COMPLETE", Color.LimeGreen);

                lblInspectionStatusValue.Text = "완료";
                lblSystemMessageValue.Text = "압력 저하율이 허용 범위를 초과했습니다.";

                MessageBox.Show(
                    "검사 결과: 불합격\n" +
                    $"최종 압력: {finalPressure:F1}kgf/cm²\n" +
                    $"압력 저하율: {pressureDropRate:F1}%",
                    "검사 완료");
            }

            AdminTestResult();

            lblSimulationMessage.Text = "시뮬레이션 완료";
        }

        // 압력 검사 5초 타이머
        private void timerPressureTest_Tick(object sender, EventArgs e)
        {
            pressureTestTime++;

            TimeSpan elapsedTime = DateTime.Now - startTime;
            lblElapsedTimeValue.Text = elapsedTime.ToString(@"mm\:ss");

            if (pressureTestTime >= 5)
            {
                timerPressureTest.Stop();

                if (accessLevel == "Operator")
                {
                    CreateInspectionResult();
                }
                else if (accessLevel == "Administrator")
                {
                    CreateAdminInspectionResult();
                }
            }
        }

        // 결과 출력 메서드
        private void TestResult()
        {
            lblJudgmentValue.Text = judgmentResult;

            if (judgmentResult == "합격")
            {
                lblJudgmentValue.ForeColor = Color.FromArgb(46, 160, 90);
            }
            else
            {
                lblJudgmentValue.ForeColor = Color.FromArgb(210, 70, 70);
            }

            lblResultStandardPressureValue.Text = standardPressure.ToString("F1");
            lblResultInjectionPressureValue.Text = injectionPressure.ToString("F1");
            lblResultFinalPressureValue.Text = finalPressure.ToString("F1");
            lblResultPressureDropValue.Text = pressureDropRate.ToString("F1") + "%";

            lblResultEquipmentValue.Text = cbNormalEquiment.Text;
            lblResultFluidValue.Text = cbNormalFluid.Text;
            lblResultLineValue.Text = cbNormalLine.Text;
            lblResultDateTimeValue.Text = startTime.ToString("yyyy-MM-dd HH:mm:ss");

            resultform.AddResult(startTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                 cbNormalEquiment.Text,
                                 cbNormalFluid.Text,
                                 cbNormalLine.Text,
                                 injectionPressure.ToString("F1") + " kgf/cm²",
                                 finalPressure.ToString("F1") + " kgf/cm²",
                                 judgmentResult);
        }

        // 관리자 결과 출력 메서드
        private void AdminTestResult()
        {
            lblJudgmentValue.Text = judgmentResult;

            if (judgmentResult == "합격")
            {
                lblJudgmentValue.ForeColor = Color.FromArgb(46, 160, 90);
            }
            else
            {
                lblJudgmentValue.ForeColor = Color.FromArgb(210, 70, 70);
            }

            lblResultStandardPressureValue.Text = standardPressure.ToString("F1");
            lblResultInjectionPressureValue.Text = injectionPressure.ToString("F1");
            lblResultFinalPressureValue.Text = finalPressure.ToString("F1");
            lblResultPressureDropValue.Text = pressureDropRate.ToString("F1") + "%";

            lblResultEquipmentValue.Text = cbAdminEquipment.Text;
            lblResultFluidValue.Text = cbAdminFluid.Text;
            lblResultLineValue.Text = cbAdminLine.Text;
            lblResultDateTimeValue.Text = startTime.ToString("yyyy-MM-dd HH:mm:ss");

            testResultForm.AddResult(
                startTime.ToString("yyyy-MM-dd HH:mm:ss"),
                cbAdminEquipment.Text,
                cbAdminFluid.Text,
                cbAdminLine.Text,
                injectionPressure.ToString("F1") + " kgf/cm²",
                finalPressure.ToString("F1") + " kgf/cm²",
                judgmentResult);
        }

        // 결과 초기화 메서드
        private void ResetTestResult()
        {
            lblJudgmentValue.Text = "대기";
            lblJudgmentValue.ForeColor = Color.FromArgb(23, 105, 170);

            lblResultStandardPressureValue.Text = "-";
            lblResultInjectionPressureValue.Text = "-";
            lblResultFinalPressureValue.Text = "-";
            lblResultPressureDropValue.Text = "-";

            lblResultEquipmentValue.Text = "-";
            lblResultFluidValue.Text = "-";
            lblResultLineValue.Text = "-";
            lblResultDateTimeValue.Text = "-";
        }

        // 노말모드 리셋 메서드
        private void ResetAll()
        {
            // 타이머 정지
            timerInjectPressure.Stop();
            timerPressureTest.Stop();

            // 필드 초기화
            standardPressure = 0;
            currentPressure = 0;
            injectionPressure = 0;

            pressureTestTime = 0;

            judgmentResult = "";
            pressureDropRate = 0;
            finalPressure = 0;

            // 검사 조건 초기화
            cbNormalEquiment.SelectedIndex = -1;

            cbNormalFluid.Items.Clear();
            cbNormalFluid.Text = "";

            cbNormalLine.Items.Clear();
            cbNormalLine.Text = "";

            nudNormalInjectionPressure.Value = 0;
            lblNormalStandardPressureValue.Text = "-";

            // 모니터 초기화
            lblCurrentPressureValue.Text = "0.0";
            lblPressureProgressPrecent.Text = "0%";
            lblElapsedTimeValue.Text = "00:00";
            lblInspectionStatusValue.Text = "대기";

            lblMonitorStandardPressureValue.Text = "-";
            lblMonitorInjectionPressureValue.Text = "-";
            lblMonitorPressureDifferenceValue.Text = "-";

            pbPressureProgress.Value = 0;

            // 배관 진행 초기화
            pnlPipeFlow1.Width = 0;
            pnlPipeFlow2.Height = 0;
            pnlPipeFlow3.Width = 0;
            pnlPipeFlow4.Height = 0;
            pnlPipeFlow5.Width = 0;

            // 결과창 초기화
            ResetTestResult();

            // 시스템 상태 초기화
            SetSystemStatus("SYSTEM READY", Color.DodgerBlue);

            lblSystemMessageValue.Text = "검사 조건을 설정하세요.";
            lblSimulationMessage.Text = "시뮬레이션 대기";
        }

        // 관리자모드 리셋 메서드
        private void AdminResetAll()
        {
            timerInjectPressure.Stop();
            timerPressureTest.Stop();

            standardPressure = 0;
            currentPressure = 0;
            injectionPressure = 0;

            pressureTestTime = 0;

            judgmentResult = "";
            pressureDropRate = 0;
            finalPressure = 0;

            cbAdminEquipment.SelectedIndex = -1;

            cbAdminFluid.Items.Clear();
            cbAdminFluid.Text = "";

            cbAdminLine.Items.Clear();
            cbAdminLine.Text = "";

            nudAdminInjectionPressure.Value = 0;

            lblAdminStandardPressureValue.Text = "-";

            rdoPass.Checked = false;
            rdoFail.Checked = false;

            lblCurrentPressureValue.Text = "0.0";
            lblPressureProgressPrecent.Text = "0%";
            lblElapsedTimeValue.Text = "00:00";
            lblInspectionStatusValue.Text = "대기";

            lblMonitorStandardPressureValue.Text = "-";
            lblMonitorInjectionPressureValue.Text = "-";
            lblMonitorPressureDifferenceValue.Text = "-";

            pbPressureProgress.Value = 0;

            pnlPipeFlow1.Width = 0;
            pnlPipeFlow2.Height = 0;
            pnlPipeFlow3.Width = 0;
            pnlPipeFlow4.Height = 0;
            pnlPipeFlow5.Width = 0;

            ResetTestResult();
            SetSystemStatus("SYSTEM READY", Color.DodgerBlue);

            lblSystemMessageValue.Text = "검사 조건을 설정하세요.";
            lblSimulationMessage.Text = "시뮬레이션 대기";
        }

        // 초기화 버튼
        private void btnNormalReset_Click(object sender, EventArgs e)
        {
            ResetAll();
        }

        // 결과 관리 버튼
        private void btnNormalResult_Click(object sender, EventArgs e)
        {
            resultform.Show();
        }

        // 로그아웃 버튼(관리자도 연결)
        private void btnNormalLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        // 종료 버튼(관리자도 연결)
        private void btnNormalExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //////////// 관리자 모드
        // 장비번호
        private void cbAdminEquipment_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbAdminFluid.Items.Clear();
            cbAdminLine.Items.Clear();
            cbAdminFluid.Text = "";
            cbAdminLine.Text = "";
            lblAdminStandardPressureValue.Text = "-";
            standardPressure = 0;

            switch (cbAdminEquipment.SelectedIndex)
            {
                case 0:
                case 1:
                case 2:
                    cbAdminFluid.Items.Add("CDA");
                    cbAdminFluid.Items.Add("PN2");
                    cbAdminFluid.Items.Add("PAr");
                    cbAdminFluid.Items.Add("SiH4");
                    cbAdminFluid.Items.Add("NH3");
                    break;

                case 3:
                    cbAdminFluid.Items.Add("GN2");
                    cbAdminFluid.Items.Add("CDA");
                    cbAdminFluid.Items.Add("PN2");
                    cbAdminFluid.Items.Add("PO2");
                    cbAdminFluid.Items.Add("PAr");
                    break;

                case 4:
                case 5:
                    cbAdminFluid.Items.Add("PN2");
                    cbAdminFluid.Items.Add("PHe");
                    cbAdminFluid.Items.Add("PAr");
                    cbAdminFluid.Items.Add("C4F6");
                    cbAdminFluid.Items.Add("CF4");
                    break;
            }

            AdminSystemMessage();
        }

        // 유체 선택
        private void cbAdminFluid_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbAdminLine.Items.Clear();
            cbAdminLine.Text = "";
            lblAdminStandardPressureValue.Text = "-";
            standardPressure = 0;

            switch (cbAdminEquipment.SelectedIndex)
            {
                case 0:
                    switch (cbAdminFluid.Text)
                    {
                        case "CDA":
                            cbAdminLine.Items.Add("B1");
                            cbAdminLine.Items.Add("B4");
                            cbAdminLine.Items.Add("B7");

                            standardPressure = 6;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PN2":
                            cbAdminLine.Items.Add("B2");
                            cbAdminLine.Items.Add("B5");
                            cbAdminLine.Items.Add("B8");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PAr":
                            cbAdminLine.Items.Add("B3");
                            cbAdminLine.Items.Add("B6");
                            cbAdminLine.Items.Add("B9");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "SiH4":
                            cbAdminLine.Items.Add("T1");
                            cbAdminLine.Items.Add("T3");

                            standardPressure = 10;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "NH3":
                            cbAdminLine.Items.Add("T2");
                            cbAdminLine.Items.Add("T4");

                            standardPressure = 10;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;
                    }
                    break;

                case 1:
                    switch (cbAdminFluid.Text)
                    {
                        case "CDA":
                            cbAdminLine.Items.Add("B1");
                            cbAdminLine.Items.Add("B4");

                            standardPressure = 6;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PN2":
                            cbAdminLine.Items.Add("B2");
                            cbAdminLine.Items.Add("B5");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PAr":
                            cbAdminLine.Items.Add("B3");
                            cbAdminLine.Items.Add("B6");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "SiH4":
                            cbAdminLine.Items.Add("T1");
                            cbAdminLine.Items.Add("T3");

                            standardPressure = 10;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "NH3":
                            cbAdminLine.Items.Add("T2");
                            cbAdminLine.Items.Add("T4");

                            standardPressure = 10;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;
                    }
                    break;

                case 2:
                    switch (cbAdminFluid.Text)
                    {
                        case "CDA":
                            cbAdminLine.Items.Add("B1");
                            cbAdminLine.Items.Add("B4");
                            cbAdminLine.Items.Add("B7");

                            standardPressure = 6;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PN2":
                            cbAdminLine.Items.Add("B2");
                            cbAdminLine.Items.Add("B5");
                            cbAdminLine.Items.Add("B8");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PAr":
                            cbAdminLine.Items.Add("B3");
                            cbAdminLine.Items.Add("B6");
                            cbAdminLine.Items.Add("B9");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "SiH4":
                            cbAdminLine.Items.Add("T1");
                            cbAdminLine.Items.Add("T3");

                            standardPressure = 10;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "NH3":
                            cbAdminLine.Items.Add("T2");
                            cbAdminLine.Items.Add("T4");

                            standardPressure = 10;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;
                    }
                    break;

                case 3:
                    switch (cbAdminFluid.Text)
                    {
                        case "GN2":
                            cbAdminLine.Items.Add("B1");
                            cbAdminLine.Items.Add("B6");

                            standardPressure = 6;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "CDA":
                            cbAdminLine.Items.Add("B2");
                            cbAdminLine.Items.Add("B7");

                            standardPressure = 6;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PN2":
                            cbAdminLine.Items.Add("B3");
                            cbAdminLine.Items.Add("B8");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PO2":
                            cbAdminLine.Items.Add("B4");
                            cbAdminLine.Items.Add("B9");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PAr":
                            cbAdminLine.Items.Add("B5");
                            cbAdminLine.Items.Add("B10");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;
                    }
                    break;

                case 4:
                    switch (cbAdminFluid.Text)
                    {
                        case "PN2":
                            cbAdminLine.Items.Add("B1");
                            cbAdminLine.Items.Add("B4");
                            cbAdminLine.Items.Add("B7");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PHe":
                            cbAdminLine.Items.Add("B2");
                            cbAdminLine.Items.Add("B5");
                            cbAdminLine.Items.Add("B8");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PAr":
                            cbAdminLine.Items.Add("B3");
                            cbAdminLine.Items.Add("B6");
                            cbAdminLine.Items.Add("B9");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "C4F6":
                            cbAdminLine.Items.Add("T1");
                            cbAdminLine.Items.Add("T3");

                            standardPressure = 10;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "CF4":
                            cbAdminLine.Items.Add("T2");
                            cbAdminLine.Items.Add("T4");

                            standardPressure = 10;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;
                    }
                    break;

                case 5:
                    switch (cbAdminFluid.Text)
                    {
                        case "PN2":
                            cbAdminLine.Items.Add("B1");
                            cbAdminLine.Items.Add("B4");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PHe":
                            cbAdminLine.Items.Add("B2");
                            cbAdminLine.Items.Add("B5");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "PAr":
                            cbAdminLine.Items.Add("B3");
                            cbAdminLine.Items.Add("B6");

                            standardPressure = 8;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "C4F6":
                            cbAdminLine.Items.Add("T1");
                            cbAdminLine.Items.Add("T3");

                            standardPressure = 10;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;

                        case "CF4":
                            cbAdminLine.Items.Add("T2");
                            cbAdminLine.Items.Add("T4");

                            standardPressure = 10;
                            lblAdminStandardPressureValue.Text =
                                standardPressure.ToString();
                            break;
                    }
                    break;
            }

            AdminSystemMessage();
        }

        // 라인 선택
        private void cbAdminLine_SelectedIndexChanged(object sender, EventArgs e)
        {
            AdminSystemMessage();
        }

        // 주입 압력
        private void nudAdminInjectionPressure_ValueChanged(object sender, EventArgs e)
        {
            AdminSystemMessage();
        }

        // 검사 시작
        private void btnAdminStart_Click(object sender, EventArgs e)
        {
            if (cbAdminEquipment.Text == "" ||
                cbAdminFluid.Text == "" ||
                cbAdminLine.Text == "")
            {
                MessageBox.Show("검사 조건을 모두 선택하세요.");
                return;
            }

            if (nudAdminInjectionPressure.Value == 0)
            {
                MessageBox.Show("주입 압력을 입력하세요.");
                return;
            }

            if (!rdoPass.Checked && !rdoFail.Checked)
            {
                MessageBox.Show("테스트 모드를 선택하세요.");
                return;
            }

            if ((double)nudAdminInjectionPressure.Value > standardPressure + 2)
            {
                MessageBox.Show(
                    $"주입 압력은 기준 압력보다 2kgf/cm²를 초과하여 설정할 수 없습니다.\n" +
                    $"최대 주입 압력: {standardPressure + 2:F1}kgf/cm²");

                return;
            }

            MessageBox.Show("검사를 시작합니다.");

            SetSystemStatus("SYSTEM RUNNING", Color.Orange);

            ResetTestResult();

            lblSystemMessageValue.Text = "검사를 시작합니다.";
            lblSimulationMessage.Text = "시뮬레이션 진행";

            double monitorStandardPressure = standardPressure;
            injectionPressure = (double)nudAdminInjectionPressure.Value;
            double monitorDifference = injectionPressure - monitorStandardPressure;

            currentPressure = 0;

            pbPressureProgress.Value = 0;
            lblCurrentPressureValue.Text = "0.0";
            lblPressureProgressPrecent.Text = "0%";
            lblInspectionStatusValue.Text = "압력 주입 중";

            pnlPipeFlow1.Width = 0;
            pnlPipeFlow2.Height = 0;
            pnlPipeFlow3.Width = 0;
            pnlPipeFlow4.Height = 0;
            pnlPipeFlow5.Width = 0;

            lblMonitorStandardPressureValue.Text =
                monitorStandardPressure.ToString("F1");

            lblMonitorInjectionPressureValue.Text =
                injectionPressure.ToString("F1");

            lblMonitorPressureDifferenceValue.Text =
                monitorDifference.ToString("F1");

            startTime = DateTime.Now;

            timerInjectPressure.Start();
        }

        // 초기화 버튼
        private void btnAdminReset_Click(object sender, EventArgs e)
        {
            AdminResetAll();
        }

        // 테스트 결과 관리 버튼
        private void btnAdminResult_Click(object sender, EventArgs e)
        {
            testResultForm.Show();
        }
    }
}
