using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using System.Threading;
using System.Threading.Tasks;

namespace MDI_NotePad
{
    public partial class MDI_Parents : Form
    {
        private MDI_Child child => this.ActiveMdiChild as MDI_Child; //현재 활성화된 자식폼을 MDI_child형태로 변환
        public MDI_Child childform() // 자주 쓰는 코드이므로 함수로 뺌
        {
            MDI_Child Child = new MDI_Child(); //자식폼의 객체 생성
            Child.MdiParent = this;
            Child.Show();
            Interaction_Status.Text = "새 파일";

            return Child;                                            
        }

        bool Run_Time = false;
        public async Task DateAsync()
        {
            while (!Run_Time)
            {
                Date_Status.Text = DateTime.Now.ToString("yyyy-MM-dd");
                await Task.Delay(1000);
            }
        }
        public async Task TimeAsync()
        {
            while (!Run_Time)
            {
                Time_Status.Text = DateTime.Now.ToString("HH:mm:ss");
                await Task.Delay(1000);
            }
        }

        public MDI_Parents()
        {
            InitializeComponent();

        }
        private async void MDI_Parents_Load(object sender, EventArgs e)
        {
            Task task = DateAsync();
            Task task2 = TimeAsync();

            await Task.WhenAll(task, task2);
        }

        private void New_File_Click(object sender, EventArgs e)
        {
            childform();
        }

        private void Open_File_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfile = new OpenFileDialog(); //다이어로그 객체 생성

            openfile.Title = "파일 열기"; // 다이어로그 타이틀 설정
            openfile.Filter = "텍스트 파일 (*.txt)|*.txt|모든 파일 (*.*)|*.*"; //파일 기본 확장자 설정

            if(openfile.ShowDialog() == DialogResult.OK)
            {
                MDI_Child child = childform();
                child.FilePath = openfile.FileName;
                child.MDI_Child_Text_Box.Text = File.ReadAllText(openfile.FileName);
                child.Text = Path.GetFileName(openfile.FileName);
                Interaction_Status.Text = "파일 열기";
            }
        }

        private void Close_File_Click(object sender, EventArgs e)
        {
            if(this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Close();
                Interaction_Status.Text = "닫기";
            }
        }

        private void Close_All_File_Click(object sender, EventArgs e)
        {
            foreach(Form child in this.MdiChildren)
            {
                child.Close();
                Interaction_Status.Text = "모두 닫기";
            }
        }

        private void Save_File_Click(object sender, EventArgs e)
        {
            SaveFileDialog savefile = new SaveFileDialog();

            savefile.Title = "파일저장";
            savefile.Filter = "텍스트 파일 (*.txt)|*.txt|모든 파일 (*.*)|*.*";
            if (child == null)
            {
                if (child.FilePath == "")
                {
                    Save_As_File_Click(sender, e);
                }
                else
                {
                    File.WriteAllText(child.FilePath, child.MDI_Child_Text_Box.Text);
                    MessageBox.Show("저장되었습니다.", "알림");
                    Interaction_Status.Text = "저장";
                }
            }
            else
            {
                MessageBox.Show("열려있는 파일이 없습니다.", "알림");
            }
        }

        private void Save_As_File_Click(object sender, EventArgs e)
        {
            SaveFileDialog savefile = new SaveFileDialog();

            savefile.Title = "다른이름으로 저장";
            savefile.Filter = "텍스트 파일 (*.txt)|*.txt|모든 파일 (*.*)|*.*";

            if (child != null)
            {
                if (savefile.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(savefile.FileName,child.MDI_Child_Text_Box.Text);
                    // 새 경로 기억
                    child.FilePath = savefile.FileName;
                    // 창 제목 변경
                    child.Text = Path.GetFileName(savefile.FileName);
                    Interaction_Status.Text = "다른이름으로 저장";
                }
            }
            else
            {
                MessageBox.Show("열려있는 파일이 없습니다.", "알림");
            }
        }

        private void Page_Setting_Click(object sender, EventArgs e)
        {
            PageSetupDialog pageSetup = new PageSetupDialog();

            pageSetup.Document = printDocument1;
            pageSetup.ShowDialog();
            Interaction_Status.Text = "페이지 설정";
        }

        private void Print_Click(object sender, EventArgs e)
        {
            PrintDialog print = new PrintDialog();
            print.Document = printDocument1;

            if (child != null)
            {
                if (print.ShowDialog() == DialogResult.OK)
                {
                    printDocument1.Print();
                    Interaction_Status.Text = "출력";
                }
            }
            else
            {
                MessageBox.Show("열려있는 파일이 없습니다.", "알림");
            }

        }

        private void Preview_Click(object sender, EventArgs e)
        {
            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDocument1;

            if (child != null)
            {
                if (preview.ShowDialog() == DialogResult.OK)
                {
                    preview.ShowDialog();
                    Interaction_Status.Text = "미리보기";
                }
            }
            else
            {
                MessageBox.Show("열려있는 파일이 없습니다.", "알림");
            }
        }

        //페이지의 디자인적 구성 요소 설정
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (child != null)
            {
                e.Graphics.DrawString(
                    child.MDI_Child_Text_Box.Text,
                    child.MDI_Child_Text_Box.Font,
                    Brushes.Black,
                    e.MarginBounds
                );
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Undo_Click(object sender, EventArgs e)
        {
            if (child != null)
            {
                child.MDI_Child_Text_Box.Undo();
                Interaction_Status.Text = "뒤로가기";
            }
        }

        private void Cut_Click(object sender, EventArgs e)
        {
            if (child != null)
            {
                child.MDI_Child_Text_Box.Cut();
                Interaction_Status.Text = "잘라내기";
            }
        }

        private void Copy_Click(object sender, EventArgs e)
        {
            if (child != null)
            {
                child.MDI_Child_Text_Box.Copy();
                Interaction_Status.Text = "복사";
            }
        }

        private void Paste_Click(object sender, EventArgs e)
        {
            if (child != null)
            {
                child.MDI_Child_Text_Box.Paste();
                Interaction_Status.Text = "붙여넣기";
            }
        }

        private void Font_Click(object sender, EventArgs e)
        {
            FontDialog font = new FontDialog();
            font.Font = child.MDI_Child_Text_Box.Font;

            if (child != null)
            {
                if (font.ShowDialog() == DialogResult.OK)
                {
                    child.MDI_Child_Text_Box.Font = font.Font;
                    Interaction_Status.Text = "폰트";
                }
            }
        }

        private void Background_Color_Click(object sender, EventArgs e)
        {
            ColorDialog color = new ColorDialog();
            color.Color = child.MDI_Child_Text_Box.BackColor;

            if(child != null)
            {
                if(color.ShowDialog() == DialogResult.OK)
                {
                    child.MDI_Child_Text_Box.BackColor = color.Color;
                    Interaction_Status.Text = "배경색";
                }
            }
        }

        private void Stair_Array_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
            Interaction_Status.Text = "계단식 정렬";
        }

        private void Tile_Array_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
            Interaction_Status.Text = "바둑판식 정렬";
        }

        private void Icon_Array_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.ArrangeIcons);
            Interaction_Status.Text = "아이콘식 정렬";
        }

        private void Help_Click(object sender, EventArgs e)
        {
            MessageBox.Show("2516110148 송민창", "알림");
            Interaction_Status.Text = "정보";
        }

        // 툴스트립 부분
        private void New_File_Tool_Click(object sender, EventArgs e)
        {
            New_File_Click(sender, e);
        }

        private void Open_File_Tool_Click(object sender, EventArgs e)
        {
            Open_File_Click(sender, e);
        }

        private void Save_File_Tool_Click(object sender, EventArgs e)
        {
            Save_File_Click(sender, e);
        }

        private void Save_As_File_Tool_Click(object sender, EventArgs e)
        {
            Save_As_File_Click(sender, e);
        }

        private void Print_Tool_Click(object sender, EventArgs e)
        {
            Print_Click(sender, e);
        }

        private void Preview_Tool_Click(object sender, EventArgs e)
        {
            Preview_Click(sender, e);
        }

        private void Copy_Tool_Click(object sender, EventArgs e)
        {
            Copy_Click(sender, e);
        }

        private void Cut_Tool_Click(object sender, EventArgs e)
        {
            Cut_Click(sender, e);
        }

        private void Paste_Tool_Click(object sender, EventArgs e)
        {
            Paste_Click(sender, e);
        }

        private void Undo_Tool_Click(object sender, EventArgs e)
        {
            Undo_Click(sender, e);
        }
    }
}