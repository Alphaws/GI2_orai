namespace GI2_orai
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
            txtNev = new TextBox();
            btnNevBeirasa = new Button();
            btnEllenoriz = new Button();
            checkBox1 = new CheckBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtNev
            // 
            txtNev.Location = new Point(118, 58);
            txtNev.Name = "txtNev";
            txtNev.Size = new Size(298, 23);
            txtNev.TabIndex = 0;
            // 
            // btnNevBeirasa
            // 
            btnNevBeirasa.Location = new Point(122, 146);
            btnNevBeirasa.Name = "btnNevBeirasa";
            btnNevBeirasa.Size = new Size(113, 23);
            btnNevBeirasa.TabIndex = 1;
            btnNevBeirasa.Text = "Név beírása";
            btnNevBeirasa.UseVisualStyleBackColor = true;
            btnNevBeirasa.Click += button1_Click;
            // 
            // btnEllenoriz
            // 
            btnEllenoriz.Location = new Point(303, 146);
            btnEllenoriz.Name = "btnEllenoriz";
            btnEllenoriz.Size = new Size(113, 23);
            btnEllenoriz.TabIndex = 2;
            btnEllenoriz.Text = "Ellenőrzés";
            btnEllenoriz.UseVisualStyleBackColor = true;
            btnEllenoriz.Click += btnEllenoriz_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(123, 105);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(160, 19);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "Elfogadom a szabályzatot";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(117, 32);
            label1.Name = "label1";
            label1.Size = new Size(28, 15);
            label1.TabIndex = 4;
            label1.Text = "Név";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(checkBox1);
            Controls.Add(btnEllenoriz);
            Controls.Add(btnNevBeirasa);
            Controls.Add(txtNev);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNev;
        private Button btnNevBeirasa;
        private Button btnEllenoriz;
        private CheckBox checkBox1;
        private Label label1;
    }
}
