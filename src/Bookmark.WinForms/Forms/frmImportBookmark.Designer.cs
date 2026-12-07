namespace Bookmark.WinForms.Forms
{
    partial class frmImportBookmark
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
            btnCancel = new Button();
            label1 = new Label();
            cmbBrowser = new ComboBox();
            btnImport = new Button();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(438, 99);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancelar";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 20);
            label1.Name = "label1";
            label1.Size = new Size(79, 25);
            label1.TabIndex = 3;
            label1.Text = "Browser:";
            // 
            // cmbBrowser
            // 
            cmbBrowser.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBrowser.FormattingEnabled = true;
            cmbBrowser.Items.AddRange(new object[] { "Opera GX", "Chrome", "Edge" });
            cmbBrowser.Location = new Point(33, 46);
            cmbBrowser.Name = "cmbBrowser";
            cmbBrowser.Size = new Size(517, 33);
            cmbBrowser.TabIndex = 4;
            // 
            // btnImport
            // 
            btnImport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnImport.Location = new Point(320, 99);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(112, 34);
            btnImport.TabIndex = 5;
            btnImport.Text = "Import";
            btnImport.UseVisualStyleBackColor = true;
            btnImport.Click += btnImport_Click;
            // 
            // frmImportBookmark
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(561, 157);
            Controls.Add(btnImport);
            Controls.Add(cmbBrowser);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmImportBookmark";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Import Bookmark";
            Load += frmImportBookmark_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Label label1;
        private ComboBox cmbBrowser;
        private Button btnImport;
    }
}