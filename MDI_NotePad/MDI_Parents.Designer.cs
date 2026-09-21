namespace MDI_NotePad
{
    partial class MDI_Parents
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MDI_Parents));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.New_File_Tool = new System.Windows.Forms.ToolStripButton();
            this.Open_File_Tool = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.Save_File_Tool = new System.Windows.Forms.ToolStripButton();
            this.Save_As_File_Tool = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.Print_Tool = new System.Windows.Forms.ToolStripButton();
            this.Preview_Tool = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.Copy_Tool = new System.Windows.Forms.ToolStripButton();
            this.Cut_Tool = new System.Windows.Forms.ToolStripButton();
            this.Paste_Tool = new System.Windows.Forms.ToolStripButton();
            this.Undo_Tool = new System.Windows.Forms.ToolStripButton();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.파일FToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.New_File = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.Open_File = new System.Windows.Forms.ToolStripMenuItem();
            this.Close_File = new System.Windows.Forms.ToolStripMenuItem();
            this.Close_All_File = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.Save_File = new System.Windows.Forms.ToolStripMenuItem();
            this.Save_As_File = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.Page_Setting = new System.Windows.Forms.ToolStripMenuItem();
            this.Print = new System.Windows.Forms.ToolStripMenuItem();
            this.Preview = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
            this.Exit = new System.Windows.Forms.ToolStripMenuItem();
            this.편집EToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Undo = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripSeparator();
            this.Cut = new System.Windows.Forms.ToolStripMenuItem();
            this.Copy = new System.Windows.Forms.ToolStripMenuItem();
            this.Paste = new System.Windows.Forms.ToolStripMenuItem();
            this.서식SToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Font = new System.Windows.Forms.ToolStripMenuItem();
            this.Background_Color = new System.Windows.Forms.ToolStripMenuItem();
            this.창WToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Stair_Array = new System.Windows.Forms.ToolStripMenuItem();
            this.Tile_Array = new System.Windows.Forms.ToolStripMenuItem();
            this.Icon_Array = new System.Windows.Forms.ToolStripMenuItem();
            this.Help = new System.Windows.Forms.ToolStripMenuItem();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.saveFileDialog2 = new System.Windows.Forms.SaveFileDialog();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.Date_Status = new System.Windows.Forms.ToolStripStatusLabel();
            this.Time_Status = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Interaction_Status = new System.Windows.Forms.ToolStripStatusLabel();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.toolStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.New_File_Tool,
            this.Open_File_Tool,
            this.toolStripSeparator1,
            this.Save_File_Tool,
            this.Save_As_File_Tool,
            this.toolStripSeparator2,
            this.Print_Tool,
            this.Preview_Tool,
            this.toolStripSeparator3,
            this.Copy_Tool,
            this.Cut_Tool,
            this.Paste_Tool,
            this.Undo_Tool});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(932, 25);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // New_File_Tool
            // 
            this.New_File_Tool.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.New_File_Tool.Image = ((System.Drawing.Image)(resources.GetObject("New_File_Tool.Image")));
            this.New_File_Tool.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.New_File_Tool.Name = "New_File_Tool";
            this.New_File_Tool.Size = new System.Drawing.Size(23, 22);
            this.New_File_Tool.Text = "toolStripButton1";
            this.New_File_Tool.Click += new System.EventHandler(this.New_File_Tool_Click);
            // 
            // Open_File_Tool
            // 
            this.Open_File_Tool.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Open_File_Tool.Image = ((System.Drawing.Image)(resources.GetObject("Open_File_Tool.Image")));
            this.Open_File_Tool.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Open_File_Tool.Name = "Open_File_Tool";
            this.Open_File_Tool.Size = new System.Drawing.Size(23, 22);
            this.Open_File_Tool.Text = "toolStripButton2";
            this.Open_File_Tool.Click += new System.EventHandler(this.Open_File_Tool_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // Save_File_Tool
            // 
            this.Save_File_Tool.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Save_File_Tool.Image = ((System.Drawing.Image)(resources.GetObject("Save_File_Tool.Image")));
            this.Save_File_Tool.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Save_File_Tool.Name = "Save_File_Tool";
            this.Save_File_Tool.Size = new System.Drawing.Size(23, 22);
            this.Save_File_Tool.Text = "toolStripButton3";
            this.Save_File_Tool.Click += new System.EventHandler(this.Save_File_Tool_Click);
            // 
            // Save_As_File_Tool
            // 
            this.Save_As_File_Tool.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Save_As_File_Tool.Image = ((System.Drawing.Image)(resources.GetObject("Save_As_File_Tool.Image")));
            this.Save_As_File_Tool.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Save_As_File_Tool.Name = "Save_As_File_Tool";
            this.Save_As_File_Tool.Size = new System.Drawing.Size(23, 22);
            this.Save_As_File_Tool.Text = "toolStripButton4";
            this.Save_As_File_Tool.Click += new System.EventHandler(this.Save_As_File_Tool_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // Print_Tool
            // 
            this.Print_Tool.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Print_Tool.Image = ((System.Drawing.Image)(resources.GetObject("Print_Tool.Image")));
            this.Print_Tool.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Print_Tool.Name = "Print_Tool";
            this.Print_Tool.Size = new System.Drawing.Size(23, 22);
            this.Print_Tool.Text = "toolStripButton5";
            this.Print_Tool.Click += new System.EventHandler(this.Print_Tool_Click);
            // 
            // Preview_Tool
            // 
            this.Preview_Tool.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Preview_Tool.Image = ((System.Drawing.Image)(resources.GetObject("Preview_Tool.Image")));
            this.Preview_Tool.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Preview_Tool.Name = "Preview_Tool";
            this.Preview_Tool.Size = new System.Drawing.Size(23, 22);
            this.Preview_Tool.Text = "toolStripButton6";
            this.Preview_Tool.Click += new System.EventHandler(this.Preview_Tool_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // Copy_Tool
            // 
            this.Copy_Tool.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Copy_Tool.Image = ((System.Drawing.Image)(resources.GetObject("Copy_Tool.Image")));
            this.Copy_Tool.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Copy_Tool.Name = "Copy_Tool";
            this.Copy_Tool.Size = new System.Drawing.Size(23, 22);
            this.Copy_Tool.Text = "toolStripButton7";
            this.Copy_Tool.Click += new System.EventHandler(this.Copy_Tool_Click);
            // 
            // Cut_Tool
            // 
            this.Cut_Tool.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Cut_Tool.Image = ((System.Drawing.Image)(resources.GetObject("Cut_Tool.Image")));
            this.Cut_Tool.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Cut_Tool.Name = "Cut_Tool";
            this.Cut_Tool.Size = new System.Drawing.Size(23, 22);
            this.Cut_Tool.Text = "toolStripButton8";
            this.Cut_Tool.Click += new System.EventHandler(this.Cut_Tool_Click);
            // 
            // Paste_Tool
            // 
            this.Paste_Tool.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Paste_Tool.Image = ((System.Drawing.Image)(resources.GetObject("Paste_Tool.Image")));
            this.Paste_Tool.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Paste_Tool.Name = "Paste_Tool";
            this.Paste_Tool.Size = new System.Drawing.Size(23, 22);
            this.Paste_Tool.Text = "toolStripButton9";
            this.Paste_Tool.Click += new System.EventHandler(this.Paste_Tool_Click);
            // 
            // Undo_Tool
            // 
            this.Undo_Tool.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Undo_Tool.Image = ((System.Drawing.Image)(resources.GetObject("Undo_Tool.Image")));
            this.Undo_Tool.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Undo_Tool.Name = "Undo_Tool";
            this.Undo_Tool.Size = new System.Drawing.Size(23, 22);
            this.Undo_Tool.Text = "toolStripButton10";
            this.Undo_Tool.Click += new System.EventHandler(this.Undo_Tool_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.파일FToolStripMenuItem,
            this.편집EToolStripMenuItem,
            this.서식SToolStripMenuItem,
            this.창WToolStripMenuItem,
            this.Help});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(932, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 파일FToolStripMenuItem
            // 
            this.파일FToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.New_File,
            this.toolStripMenuItem1,
            this.Open_File,
            this.Close_File,
            this.Close_All_File,
            this.toolStripMenuItem2,
            this.Save_File,
            this.Save_As_File,
            this.toolStripMenuItem3,
            this.Page_Setting,
            this.Print,
            this.Preview,
            this.toolStripMenuItem4,
            this.Exit});
            this.파일FToolStripMenuItem.Name = "파일FToolStripMenuItem";
            this.파일FToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.파일FToolStripMenuItem.Text = "파일(&F)";
            // 
            // New_File
            // 
            this.New_File.Name = "New_File";
            this.New_File.Size = new System.Drawing.Size(194, 22);
            this.New_File.Text = "새로 만들기(&N)";
            this.New_File.Click += new System.EventHandler(this.New_File_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(191, 6);
            // 
            // Open_File
            // 
            this.Open_File.Name = "Open_File";
            this.Open_File.Size = new System.Drawing.Size(194, 22);
            this.Open_File.Text = "열기(&O)";
            this.Open_File.Click += new System.EventHandler(this.Open_File_Click);
            // 
            // Close_File
            // 
            this.Close_File.Name = "Close_File";
            this.Close_File.Size = new System.Drawing.Size(194, 22);
            this.Close_File.Text = "닫기(&C)";
            this.Close_File.Click += new System.EventHandler(this.Close_File_Click);
            // 
            // Close_All_File
            // 
            this.Close_All_File.Name = "Close_All_File";
            this.Close_All_File.Size = new System.Drawing.Size(194, 22);
            this.Close_All_File.Text = "모두 닫기";
            this.Close_All_File.Click += new System.EventHandler(this.Close_All_File_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(191, 6);
            // 
            // Save_File
            // 
            this.Save_File.Name = "Save_File";
            this.Save_File.Size = new System.Drawing.Size(194, 22);
            this.Save_File.Text = "저장(&S)";
            this.Save_File.Click += new System.EventHandler(this.Save_File_Click);
            // 
            // Save_As_File
            // 
            this.Save_As_File.Name = "Save_As_File";
            this.Save_As_File.Size = new System.Drawing.Size(194, 22);
            this.Save_As_File.Text = "다른 이름으로 저장(&A)";
            this.Save_As_File.Click += new System.EventHandler(this.Save_As_File_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(191, 6);
            // 
            // Page_Setting
            // 
            this.Page_Setting.Name = "Page_Setting";
            this.Page_Setting.Size = new System.Drawing.Size(194, 22);
            this.Page_Setting.Text = "페이지 설정(&U)";
            this.Page_Setting.Click += new System.EventHandler(this.Page_Setting_Click);
            // 
            // Print
            // 
            this.Print.Name = "Print";
            this.Print.Size = new System.Drawing.Size(194, 22);
            this.Print.Text = "출력(&P)";
            this.Print.Click += new System.EventHandler(this.Print_Click);
            // 
            // Preview
            // 
            this.Preview.Name = "Preview";
            this.Preview.Size = new System.Drawing.Size(194, 22);
            this.Preview.Text = "미리보기(&R)";
            this.Preview.Click += new System.EventHandler(this.Preview_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(191, 6);
            // 
            // Exit
            // 
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(194, 22);
            this.Exit.Text = "끝내기(&X)";
            this.Exit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // 편집EToolStripMenuItem
            // 
            this.편집EToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Undo,
            this.toolStripMenuItem5,
            this.Cut,
            this.Copy,
            this.Paste});
            this.편집EToolStripMenuItem.Name = "편집EToolStripMenuItem";
            this.편집EToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.편집EToolStripMenuItem.Text = "편집(&E)";
            // 
            // Undo
            // 
            this.Undo.Name = "Undo";
            this.Undo.Size = new System.Drawing.Size(153, 22);
            this.Undo.Text = "지우기 취소(&Z)";
            this.Undo.Click += new System.EventHandler(this.Undo_Click);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(150, 6);
            // 
            // Cut
            // 
            this.Cut.Name = "Cut";
            this.Cut.Size = new System.Drawing.Size(153, 22);
            this.Cut.Text = "잘라내기(&X)";
            this.Cut.Click += new System.EventHandler(this.Cut_Click);
            // 
            // Copy
            // 
            this.Copy.Name = "Copy";
            this.Copy.Size = new System.Drawing.Size(153, 22);
            this.Copy.Text = "복사(&C)";
            this.Copy.Click += new System.EventHandler(this.Copy_Click);
            // 
            // Paste
            // 
            this.Paste.Name = "Paste";
            this.Paste.Size = new System.Drawing.Size(153, 22);
            this.Paste.Text = "붙여넣기(&V)";
            this.Paste.Click += new System.EventHandler(this.Paste_Click);
            // 
            // 서식SToolStripMenuItem
            // 
            this.서식SToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Font,
            this.Background_Color});
            this.서식SToolStripMenuItem.Name = "서식SToolStripMenuItem";
            this.서식SToolStripMenuItem.Size = new System.Drawing.Size(58, 20);
            this.서식SToolStripMenuItem.Text = "서식(&S)";
            // 
            // Font
            // 
            this.Font.Name = "Font";
            this.Font.Size = new System.Drawing.Size(125, 22);
            this.Font.Text = "글꼴";
            this.Font.Click += new System.EventHandler(this.Font_Click);
            // 
            // Background_Color
            // 
            this.Background_Color.Name = "Background_Color";
            this.Background_Color.Size = new System.Drawing.Size(125, 22);
            this.Background_Color.Text = "배경색(&B)";
            this.Background_Color.Click += new System.EventHandler(this.Background_Color_Click);
            // 
            // 창WToolStripMenuItem
            // 
            this.창WToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Stair_Array,
            this.Tile_Array,
            this.Icon_Array});
            this.창WToolStripMenuItem.Name = "창WToolStripMenuItem";
            this.창WToolStripMenuItem.Size = new System.Drawing.Size(50, 20);
            this.창WToolStripMenuItem.Text = "창(&W)";
            // 
            // Stair_Array
            // 
            this.Stair_Array.Name = "Stair_Array";
            this.Stair_Array.Size = new System.Drawing.Size(150, 22);
            this.Stair_Array.Text = "계단식 정렬";
            this.Stair_Array.Click += new System.EventHandler(this.Stair_Array_Click);
            // 
            // Tile_Array
            // 
            this.Tile_Array.Name = "Tile_Array";
            this.Tile_Array.Size = new System.Drawing.Size(150, 22);
            this.Tile_Array.Text = "바둑판식 정렬";
            this.Tile_Array.Click += new System.EventHandler(this.Tile_Array_Click);
            // 
            // Icon_Array
            // 
            this.Icon_Array.Name = "Icon_Array";
            this.Icon_Array.Size = new System.Drawing.Size(150, 22);
            this.Icon_Array.Text = "아이콘식 정렬";
            this.Icon_Array.Click += new System.EventHandler(this.Icon_Array_Click);
            // 
            // Help
            // 
            this.Help.Name = "Help";
            this.Help.Size = new System.Drawing.Size(55, 20);
            this.Help.Text = "도움말";
            this.Help.Click += new System.EventHandler(this.Help_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Date_Status,
            this.Time_Status,
            this.toolStripStatusLabel3,
            this.Interaction_Status});
            this.statusStrip1.Location = new System.Drawing.Point(0, 487);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(932, 22);
            this.statusStrip1.TabIndex = 4;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // Date_Status
            // 
            this.Date_Status.Name = "Date_Status";
            this.Date_Status.Size = new System.Drawing.Size(121, 17);
            this.Date_Status.Text = "toolStripStatusLabel1";
            // 
            // Time_Status
            // 
            this.Time_Status.Name = "Time_Status";
            this.Time_Status.Size = new System.Drawing.Size(121, 17);
            this.Time_Status.Text = "toolStripStatusLabel2";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(554, 17);
            this.toolStripStatusLabel3.Spring = true;
            // 
            // Interaction_Status
            // 
            this.Interaction_Status.Name = "Interaction_Status";
            this.Interaction_Status.Size = new System.Drawing.Size(121, 17);
            this.Interaction_Status.Text = "toolStripStatusLabel4";
            // 
            // MDI_Parents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 509);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MDI_Parents";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MDI_Parents_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 파일FToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem New_File;
        private System.Windows.Forms.ToolStripMenuItem Open_File;
        private System.Windows.Forms.ToolStripMenuItem Close_File;
        private System.Windows.Forms.ToolStripMenuItem Close_All_File;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.PrintDialog printDialog1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog2;
        private System.Windows.Forms.ToolStripButton New_File_Tool;
        private System.Windows.Forms.ToolStripButton Open_File_Tool;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton Save_File_Tool;
        private System.Windows.Forms.ToolStripButton Save_As_File_Tool;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton Print_Tool;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem Save_File;
        private System.Windows.Forms.ToolStripMenuItem Save_As_File;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem Page_Setting;
        private System.Windows.Forms.ToolStripMenuItem Print;
        private System.Windows.Forms.ToolStripMenuItem Preview;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem Exit;
        private System.Windows.Forms.ToolStripMenuItem 편집EToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem Undo;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem Cut;
        private System.Windows.Forms.ToolStripMenuItem Copy;
        private System.Windows.Forms.ToolStripMenuItem Paste;
        private System.Windows.Forms.ToolStripMenuItem 서식SToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem Font;
        private System.Windows.Forms.ToolStripMenuItem Background_Color;
        private System.Windows.Forms.ToolStripMenuItem 창WToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem Stair_Array;
        private System.Windows.Forms.ToolStripMenuItem Tile_Array;
        private System.Windows.Forms.ToolStripMenuItem Icon_Array;
        private System.Windows.Forms.ToolStripMenuItem Help;
        private System.Windows.Forms.ToolStripButton Preview_Tool;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton Copy_Tool;
        private System.Windows.Forms.ToolStripButton Cut_Tool;
        private System.Windows.Forms.ToolStripButton Paste_Tool;
        private System.Windows.Forms.ToolStripButton Undo_Tool;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel Date_Status;
        private System.Windows.Forms.ToolStripStatusLabel Time_Status;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel Interaction_Status;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}

