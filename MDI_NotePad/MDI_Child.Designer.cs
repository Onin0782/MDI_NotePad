namespace MDI_NotePad
{
    partial class MDI_Child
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
            this.MDI_Child_Text_Box = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // MDI_Child_Text_Box
            // 
            this.MDI_Child_Text_Box.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MDI_Child_Text_Box.Location = new System.Drawing.Point(0, 0);
            this.MDI_Child_Text_Box.Multiline = true;
            this.MDI_Child_Text_Box.Name = "MDI_Child_Text_Box";
            this.MDI_Child_Text_Box.Size = new System.Drawing.Size(432, 269);
            this.MDI_Child_Text_Box.TabIndex = 0;
            // 
            // MDI_Child
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(432, 269);
            this.Controls.Add(this.MDI_Child_Text_Box);
            this.Name = "MDI_Child";
            this.Text = "MDI_Child";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox MDI_Child_Text_Box;
    }
}