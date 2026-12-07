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
            txtDescription = new TextBox();
            label3 = new Label();
            txtUrl = new TextBox();
            label2 = new Label();
            label4 = new Label();
            cboGroup = new ComboBox();
            SuspendLayout();
            // 
            // btnUpdateBookmark
            // 
            btnUpdateBookmark.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUpdateBookmark.Location = new Point(364, 425);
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
            btnCancel.Location = new Point(488, 425);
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
            txtTitile.MaxLength = 200;
            txtTitile.Name = "txtTitile";
            txtTitile.Size = new Size(563, 31);
            txtTitile.TabIndex = 1;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(28, 192);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(563, 80);
            txtDescription.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 161);
            label3.Name = "label3";
            label3.Size = new Size(106, 25);
            label3.TabIndex = 10;
            label3.Text = "Description:";
            // 
            // txtUrl
            // 
            txtUrl.Location = new Point(28, 306);
            txtUrl.Multiline = true;
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(565, 102);
            txtUrl.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 275);
            label2.Name = "label2";
            label2.Size = new Size(38, 25);
            label2.TabIndex = 8;
            label2.Text = "Url:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 91);
            label4.Name = "label4";
            label4.Size = new Size(66, 25);
            label4.TabIndex = 11;
            label4.Text = "Group:";
            // 
            // cboGroup
            // 
            cboGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGroup.FormattingEnabled = true;
            cboGroup.Location = new Point(28, 124);
            cboGroup.Name = "cboGroup";
            cboGroup.Size = new Size(561, 33);
            cboGroup.TabIndex = 12;
            // 
            // frmEditBookmark
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(616, 471);
            Controls.Add(cboGroup);
            Controls.Add(label4);
            Controls.Add(txtDescription);
            Controls.Add(label3);
            Controls.Add(txtUrl);
            Controls.Add(label2);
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
        private TextBox txtDescription;
        private Label label3;
        private TextBox txtUrl;
        private Label label2;
        private Label label4;
        private ComboBox cboGroup;
    }
}