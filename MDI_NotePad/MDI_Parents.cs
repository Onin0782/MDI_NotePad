using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using System.Threading;

namespace MDI_NotePad
{
    public partial class MDI_Parents : Form
    {
        private PrintDocument printDocument = new PrintDocument();
        Thread th = null;
        bool th_go = false;

        public MDI_Parents()
        {
            InitializeComponent();
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        private void MDI_Parents_Load(object sender, EventArgs e)
        {
            th = new Thread(new ThreadStart(Th_Work));
            th.IsBackground = true;
            th.Start();
        }

        private void Th_Work()
        {
            while (!th_go)
            {
                this.BeginInvoke(new Action(() =>
                {
                    Date_Status.Text = DateTime.Now.ToShortDateString();
                    Time_Status.Text = DateTime.Now.ToLongTimeString();
                }));

                Thread.Sleep(1000);
            }
        }

        private void New_File_Click(object sender, EventArgs e)
        {
            MDI_Child child = new MDI_Child();
            child.MdiParent = this;
            child.Show();

            Interaction_Status.Text = "새 파일";
        }

        private void Open_File_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();

            openFile.Filter = "텍스트 파일 (*.txt)|*.txt|모든 파일 (*.*)|*.*";
            openFile.Title = "파일 열기";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                MDI_Child child = new MDI_Child();

                child.MdiParent = this;

                child.FilePath = openFile.FileName;

                child.MDI_Child_Text_Box.Text =
                    File.ReadAllText(openFile.FileName);

                child.Text =
                    Path.GetFileName(openFile.FileName);

                child.Show();

                Interaction_Status.Text = "파일 열기";
            }
        }

        private void Close_File_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Close();
            }

            Interaction_Status.Text = "파일 닫기";
        }

        private void Close_All_File_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }

            Interaction_Status.Text = "모두 닫기";
        }

        private void Save_File_Click(object sender, EventArgs e)
        {
            MDI_Child child = this.ActiveMdiChild as MDI_Child;

            if (child == null)
                return;

            if (child.FilePath == "")
            {
                SaveFileDialog saveFile = new SaveFileDialog();

                saveFile.Filter =
                    "텍스트 파일 (*.txt)|*.txt|모든 파일 (*.*)|*.*";

                saveFile.Title = "파일 저장";
                saveFile.DefaultExt = "txt";

                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    child.FilePath = saveFile.FileName;

                    File.WriteAllText(
                        child.FilePath,
                        child.MDI_Child_Text_Box.Text
                    );

                    child.Text =
                        Path.GetFileName(child.FilePath);

                    Interaction_Status.Text = "파일 저장";
                }
            }
            else
            {
                File.WriteAllText(
                    child.FilePath,
                    child.MDI_Child_Text_Box.Text
                );

                Interaction_Status.Text = "파일 저장";
            }
        }

        private void Save_As_File_Click(object sender, EventArgs e)
        {
            MDI_Child child = this.ActiveMdiChild as MDI_Child;

            if (child == null)
                return;

            SaveFileDialog saveFile = new SaveFileDialog();

            saveFile.Filter = "텍스트 파일 (*.txt)|*.txt|모든 파일 (*.*)|*.*";
            saveFile.Title = "다른 이름으로 저장";
            saveFile.DefaultExt = "txt";

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(
                    saveFile.FileName,
                    child.MDI_Child_Text_Box.Text
                );

                child.FilePath = saveFile.FileName;

                child.Text = Path.GetFileName(saveFile.FileName);
            }

            Interaction_Status.Text = "다른 이름으로 저장";
        }

        private void Page_Setting_Click(object sender, EventArgs e)
        {
            PageSetupDialog pageSetup = new PageSetupDialog();

            pageSetup.Document = printDocument;

            pageSetup.ShowDialog();

            Interaction_Status.Text = "페이지 설정";
        }

        private void Print_Click(object sender, EventArgs e)
        {
            MDI_Child child = this.ActiveMdiChild as MDI_Child;

            if (child == null)
                return;

            PrintDialog printDialog = new PrintDialog();

            printDialog.Document = printDocument;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument.Print();
            }

            Interaction_Status.Text = "인쇄";
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            MDI_Child child = this.ActiveMdiChild as MDI_Child;

            if (child == null)
                return;

            e.Graphics.DrawString(
                child.MDI_Child_Text_Box.Text,
                child.MDI_Child_Text_Box.Font,
                Brushes.Black,
                e.MarginBounds
            );
        }

        private void Preview_Click(object sender, EventArgs e)
        {
            MDI_Child child = this.ActiveMdiChild as MDI_Child;

            if (child == null)
                return;

            PrintPreviewDialog previewDialog = new PrintPreviewDialog();

            previewDialog.Document = printDocument;
            previewDialog.Width = 1000;
            previewDialog.Height = 700;

            previewDialog.ShowDialog();

            Interaction_Status.Text = "인쇄 미리보기";
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            th_go = true;
            this.Close();
        }

        private void Undo_Click(object sender, EventArgs e)
        {
            MDI_Child child = this.ActiveMdiChild as MDI_Child;

            if (child != null)
                child.MDI_Child_Text_Box.Undo();

            Interaction_Status.Text = "실행 취소";
        }

        private void Cut_Click(object sender, EventArgs e)
        {
            MDI_Child child = this.ActiveMdiChild as MDI_Child;

            if (child != null)
                child.MDI_Child_Text_Box.Cut();

            Interaction_Status.Text = "잘라내기";
        }

        private void Copy_Click(object sender, EventArgs e)
        {
            MDI_Child child = this.ActiveMdiChild as MDI_Child;

            if (child != null)
                child.MDI_Child_Text_Box.Copy();

            Interaction_Status.Text = "복사";
        }

        private void Paste_Click(object sender, EventArgs e)
        {
            MDI_Child child = this.ActiveMdiChild as MDI_Child;

            if (child != null)
                child.MDI_Child_Text_Box.Paste();

            Interaction_Status.Text = "붙여넣기";
        }

        private void Font_Click(object sender, EventArgs e)
        {
            MDI_Child child = this.ActiveMdiChild as MDI_Child;

            if (child == null)
                return;

            FontDialog fontDialog = new FontDialog();

            fontDialog.Font = child.MDI_Child_Text_Box.Font;

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                child.MDI_Child_Text_Box.Font = fontDialog.Font;
            }

            Interaction_Status.Text = "글꼴 변경";
        }

        private void Background_Color_Click(object sender, EventArgs e)
        {
            MDI_Child child = this.ActiveMdiChild as MDI_Child;

            if (child == null)
                return;

            ColorDialog colorDialog = new ColorDialog();

            colorDialog.Color = child.MDI_Child_Text_Box.BackColor;

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                child.MDI_Child_Text_Box.BackColor = colorDialog.Color;
            }

            Interaction_Status.Text = "배경색 변경";
        }

        private void Stair_Array_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);

            Interaction_Status.Text = "계단식 배열";
        }

        private void Tile_Array_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);

            Interaction_Status.Text = "바둑판식 배열";
        }

        private void Icon_Array_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.ArrangeIcons);

            Interaction_Status.Text = "아이콘 배열";
        }

        private void Help_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "MDI 메모장\n\n" +
                "간단한 텍스트 파일을 작성하고 편집할 수 있는 프로그램입니다.",
                "도움말",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            Interaction_Status.Text = "도움말";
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