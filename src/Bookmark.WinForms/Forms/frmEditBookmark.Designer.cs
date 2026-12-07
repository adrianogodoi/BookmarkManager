namespace Bookmark.WinForms.Forms
{
    partial class frmEditBookmark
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
            btnUpdateBookmark = new Button();
            btnCancel = new Button();
            label1 = new Label();
            txtTitile = new TextBox();
            SuspendLayout();
            // 
            // btnUpdateBookmark
            // 
            btnUpdateBookmark.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUpdateBookmark.Location = new Point(370, 292);
            btnUpdateBookmark.Name = "btnUpdateBookmark";
            btnUpdateBookmark.Size = new Size(112, 34);
            btnUpdateBookmark.TabIndex = 0;
            btnUpdateBookmark.Text = "Salvar";
            btnUpdateBookmark.UseVisualStyleBackColor = true;
            btnUpdateBookmark.Click += btnUpdateBookmark_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(494, 292);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancelar";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 26);
            label1.Name = "label1";
            label1.Size = new Size(48, 25);
            label1.TabIndex = 2;
            label1.Text = "Title:";
            // 
            // txtTitile
            // 
            txtTitile.Location = new Point(28, 57);
            txtTitile.Name = "txtTitile";
            txtTitile.Size = new Size(563, 31);
            txtTitile.TabIndex = 3;
            // 
            // frmEditBookmark
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(618, 352);
            Controls.Add(txtTitile);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnUpdateBookmark);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmEditBookmark";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Bookmark";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnUpdateBookmark;
        private Button btnCancel;
        private Label label1;
        private TextBox txtTitile;
    }
}