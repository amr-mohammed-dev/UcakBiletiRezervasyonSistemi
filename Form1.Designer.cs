namespace WinFormsApp1
{
    partial class Form1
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
            gridUcuslar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridUcuslar).BeginInit();
            SuspendLayout();
            // 
            // gridUcuslar
            // 
            gridUcuslar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridUcuslar.Location = new Point(132, 56);
            gridUcuslar.Name = "gridUcuslar";
            gridUcuslar.RowHeadersWidth = 51;
            gridUcuslar.Size = new Size(300, 188);
            gridUcuslar.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(gridUcuslar);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)gridUcuslar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView gridUcuslar;
    }
}
