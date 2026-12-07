namespace Bookmark.WinForms.Forms
{
    partial class frmAddBookmark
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
            btnAddBookmark = new Button();
            btnCancel = new Button();
            label1 = new Label();
            txtTitile = new TextBox();
            txtUrl = new TextBox();
            label2 = new Label();
            txtDescription = new TextBox();
            label3 = new Label();
            label4 = new Label();
            txtGroupName = new TextBox();
            SuspendLayout();
            // 
            // btnAddBookmark
            // 
            btnAddBookmark.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAddBookmark.Location = new Point(367, 419);
            btnAddBookmark.Name = "btnAddBookmark";
            btnAddBookmark.Size = new Size(112, 34);
            btnAddBookmark.TabIndex = 0;
            btnAddBookmark.Text = "Adicionar";
            btnAddBookmark.UseVisualStyleBackColor = true;
            btnAddBookmark.Click += btnAddBookmark_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(491, 419);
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
            // txtUrl
            // 
            txtUrl.Location = new Point(26, 300);
            txtUrl.Multiline = true;
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(565, 102);
            txtUrl.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 269);
            label2.Name = "label2";
            label2.Size = new Size(38, 25);
            label2.TabIndex = 4;
            label2.Text = "Url:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(26, 186);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(563, 80);
            txtDescription.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 155);
            label3.Name = "label3";
            label3.Size = new Size(106, 25);
            label3.TabIndex = 6;
            label3.Text = "Description:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 93);
            label4.Name = "label4";
            label4.Size = new Size(66, 25);
            label4.TabIndex = 8;
            label4.Text = "Group:";
            // 
            // txtGroupName
            // 
            txtGroupName.Location = new Point(28, 118);
            txtGroupName.Name = "txtGroupName";
            txtGroupName.ReadOnly = true;
            txtGroupName.Size = new Size(563, 31);
            txtGroupName.TabIndex = 9;
            // 
            // frmAddBookmark
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(622, 465);
            Controls.Add(txtGroupName);
            Controls.Add(label4);
            Controls.Add(txtDescription);
            Controls.Add(label3);
            Controls.Add(txtUrl);
            Controls.Add(label2);
            Controls.Add(txtTitile);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnAddBookmark);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAddBookmark";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Bookmark";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAddBookmark;
        private Button btnCancel;
        private Label label1;
        private TextBox txtTitile;
        private TextBox txtUrl;
        private Label label2;
        private TextBox txtDescription;
        private Label label3;
        private Label label4;
        private TextBox txtGroupName;
    }
}