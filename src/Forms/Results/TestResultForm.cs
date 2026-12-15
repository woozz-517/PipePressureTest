using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO;

namespace PipePressureTest
{
    public partial class TestResultForm : Form
    {
        public TestResultForm()
        {
            InitializeComponent();
            LoadResult();
        }

        // 메인폼에서 결과 받기 및 저장, 추가 메서드
        public void AddResult(
            string dateTime,
            string equipment,
            string fluid,
            string line,
            string injectionPressure,
            string finalPressure,
            string judgment)
        {
            lvHistory.Items.Add(
                new ListViewItem(new string[]
                {
                    dateTime,
                    equipment,
                    fluid,
                    line,
                    injectionPressure,
                    finalPressure,
                    judgment
                }));

            string saveData =
                   dateTime + "|" +
                   equipment + "|" +
                   fluid + "|" +
                   line + "|" +
                   injectionPressure + "|" +
                   finalPressure + "|" +
                   judgment;

            File.AppendAllText("TestResult.txt", saveData + Environment.NewLine);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Hide();
        }

        // 테스트 결과 불러오는 메서드
        private void LoadResult()
        {
            if (!File.Exists("TestResult.txt"))
                return;

            string[] lines = File.ReadAllLines("TestResult.txt");

            foreach (string line in lines)
            {
                string[] data = line.Split('|');

                lvHistory.Items.Add(
                    new ListViewItem(new string[]
                    {data[0],
                     data[1],
                     data[2],
                     data[3],
                     data[4],
                     data[5],
                     data[6]}));
            }
        }
    }
}
