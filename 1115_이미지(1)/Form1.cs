using _1115_이미지_1_.ServiceReference2;
using System;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.Windows.Forms;

namespace _1115_이미지_1_
{
    public partial class Form1 : Form ,IAzureCallback
    {
        private AzureClient fileclient = null;


        public Form1()
        {
            InitializeComponent();
            InstanceContext site = new InstanceContext(this);
            fileclient = new AzureClient(site);
        }

        #region 서비스 연결 & 종료

        private void Form1_Load(object sender, EventArgs e)
        {
            fileclient.AzureServiceLoad();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            fileclient.AzureServiceClose();
        }
        #endregion


        #region 콜백 메서드 


        public void AzureServiceLoadACK(bool reusult)
        {
            if (reusult == true)
            {
                this.Text = "이미지 분석 프로그램 연결성공";
                fileclient.GetListSql();
            }
            else
                this.Text = "이미지 분석 프로그램 연결 실패";
        }

        public void AzureServiceCloseACK(bool reuslt)
        {
        }
        
        public void AnalyzeACK(string analystrig)
        {
            string str = string.Format(analystrig);
            textBox2.Text = str;

            string imageFilePath = pictureBox1.ImageLocation;
            fileclient.GetListSql();
        }

        public void ExtractTextACK(string analystrig)
        {
            string str = string.Format(analystrig);
            textBox2.Text = str;

            string imageFilePath = pictureBox1.ImageLocation;
            fileclient.GetListSql();
        }

        public void GetListSqlACK(string packet)
        {
            listBox1.Items.Clear();

            string[] sp = packet.Split('@');

            for (int i = 0; i < sp.Count() - 1; i++)
            {
                string[] sp3 = sp[i].Split('#');

                if (sp3.Length >= 3)
                {
                    string image = sp3[0];

                    listBox1.Items.Add(Path.GetFileName(image));
                }
            }
        }

        public void GetSelectItemACK(string packet)
        {
            textBox3.Text = null;

            string[] sp = packet.Split('#');

            if (sp.Length >= 3)
            {
                string image = sp[1] + "\n\n" + sp[2];

                textBox3.Text = image;
            }
        }
        #endregion

        #region 버튼 핸들러
        //이미지 불러오기
        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;

            string image_file = string.Empty;
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.InitialDirectory = @"C:\";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                image_file = dialog.FileName;
            }
            else if(dialog.ShowDialog() == DialogResult.Cancel)
            {
                return;
            }

            pictureBox1.ImageLocation = image_file;

            textBox1.Text = image_file;
        }

        //이미지 분석(업로드)
        private void button2_Click(object sender, EventArgs e)
        {
            string imageFilePath = pictureBox1.ImageLocation;

            if (!string.IsNullOrEmpty(imageFilePath))
            {
                using (FileStream fileStream = new FileStream(imageFilePath, FileMode.Open, FileAccess.Read))
                {
                    byte[] bytePic = new byte[fileStream.Length];
                    fileStream.Read(bytePic, 0, bytePic.Length);
                    fileclient.Analyze(Path.GetFileName(imageFilePath), bytePic);
                }
            }
        }

        //텍스트 추출
        private void button3_Click(object sender, EventArgs e)
        {
            string imageFilePath = pictureBox1.ImageLocation;

            if (!string.IsNullOrEmpty(imageFilePath))
            {
                using (FileStream fileStream = new FileStream(imageFilePath, FileMode.Open, FileAccess.Read))
                {
                    byte[] bytePic = new byte[fileStream.Length];
                    fileStream.Read(bytePic, 0, bytePic.Length);
                    fileclient.ExtractText(Path.GetFileName(imageFilePath), bytePic);
                }
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItems.Count > 0)
            {
                int selectedIndex = listBox1.SelectedIndices[0]; // 선택한 항목의 인덱스
                if (selectedIndex != -1)
                {
                    //string selectedString = listBox1.Items[selectedIndex].ToString();
                    string filename = listBox1.SelectedItem.ToString();
                    fileclient.GetSelectItem(filename);
                }
                else
                    MessageBox.Show("선택실패");
            }
        }

        #endregion
    }
}
