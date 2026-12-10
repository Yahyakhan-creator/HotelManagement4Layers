namespace formssss
{
    partial class adminlogin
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
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            Error = new Label();
            butoonn = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.Location = new Point(245, 76);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 27);
            textBox2.TabIndex = 0;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(245, 127);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(150, 27);
            textBox3.TabIndex = 1;
            // 
            // Error
            // 
            Error.Location = new Point(40, 220);
            Error.Name = "Error";
            Error.Size = new Size(260, 40);
            Error.TabIndex = 2;
            // 
            // butoonn
            // 
            butoonn.Location = new Point(171, 182);
            butoonn.Name = "butoonn";
            butoonn.Size = new Size(100, 35);
            butoonn.TabIndex = 3;
            butoonn.Text = "Login";
            butoonn.UseVisualStyleBackColor = true;
            butoonn.Click += butoonn_Click;
            // 
            // label1
            // 
            label1.Location = new Point(103, 79);
            label1.Name = "label1";
            label1.Size = new Size(80, 27);
            label1.TabIndex = 4;
            label1.Text = "Username:";
            // 
            // label2
            // 
            label2.Location = new Point(103, 130);
            label2.Name = "label2";
            label2.Size = new Size(80, 27);
            label2.TabIndex = 5;
            label2.Text = "Password:";
            // 
            // adminlogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(584, 280);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(butoonn);
            Controls.Add(Error);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Name = "adminlogin";
            Text = "Admin Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label Error;
        private System.Windows.Forms.Button butoonn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}
