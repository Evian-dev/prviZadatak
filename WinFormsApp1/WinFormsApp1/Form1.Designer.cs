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
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBoxIme = new TextBox();
            textBoxGodina = new TextBox();
            textBoxPrezime = new TextBox();
            textBoxEmail = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(331, 349);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "Izvezi u csv";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(184, 109);
            label1.Name = "label1";
            label1.Size = new Size(30, 15);
            label1.TabIndex = 1;
            label1.Text = "Ime:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(184, 151);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 2;
            label2.Text = "Prezime:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(184, 194);
            label3.Name = "label3";
            label3.Size = new Size(91, 15);
            label3.TabIndex = 3;
            label3.Text = "Godina rođenja:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(184, 240);
            label4.Name = "label4";
            label4.Size = new Size(44, 15);
            label4.TabIndex = 4;
            label4.Text = "E-mail:";
            label4.Click += label4_Click;
            // 
            // textBoxIme
            // 
            textBoxIme.Location = new Point(415, 109);
            textBoxIme.Name = "textBoxIme";
            textBoxIme.Size = new Size(100, 23);
            textBoxIme.TabIndex = 5;
            // 
            // textBoxGodina
            // 
            textBoxGodina.Location = new Point(415, 199);
            textBoxGodina.Name = "textBoxGodina";
            textBoxGodina.Size = new Size(100, 23);
            textBoxGodina.TabIndex = 6;
            // 
            // textBoxPrezime
            // 
            textBoxPrezime.Location = new Point(415, 156);
            textBoxPrezime.Name = "textBoxPrezime";
            textBoxPrezime.Size = new Size(100, 23);
            textBoxPrezime.TabIndex = 7;
            textBoxPrezime.TextChanged += textBox3_TextChanged;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(415, 240);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(100, 23);
            textBoxEmail.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxEmail);
            Controls.Add(textBoxPrezime);
            Controls.Add(textBoxGodina);
            Controls.Add(textBoxIme);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBoxIme;
        private TextBox textBoxGodina;
        private TextBox textBoxPrezime;
        private TextBox textBoxEmail;
    }
}
