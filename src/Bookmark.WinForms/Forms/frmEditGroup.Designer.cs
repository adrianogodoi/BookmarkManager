namespace Bookmark.WinForms.Forms
{
    partial class frmEditGroup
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
            btnUpdateGroup = new Button();
            btnCancel = new Button();
            label1 = new Label();
            txtGroupName = new TextBox();
            SuspendLayout();
            // 
            // btnUpdateGroup
            // 
            btnUpdateGroup.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUpdateGroup.Location = new Point(370, 292);
            btnUpdateGroup.Name = "btnUpdateGroup";
            btnUpdateGroup.Size = new Size(112, 34);
            btnUpdateGroup.TabIndex = 0;
            btnUpdateGroup.Text = "Salvar";
            btnUpdateGroup.UseVisualStyleBackColor = true;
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
            label1.Size = new Size(118, 25);
            label1.TabIndex = 2;
            label1.Text = "Group Name:";
            // 
            // txtGroupName
            // 
            txtGroupName.Location = new Point(28, 57);
            txtGroupName.Name = "txtGroupName";
            txtGroupName.Size = new Size(563, 31);
            txtGroupName.TabIndex = 3;
            // 
            // frmEditGroup
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(618, 352);
            Controls.Add(txtGroupName);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnUpdateGroup);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmEditGroup";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Group";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnUpdateGroup;
        private Button btnCancel;
        private Label label1;
        private TextBox txtGroupName;
    }
}