namespace Equacaosegundograubhaskara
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            txtA = new TextBox();
            txtB = new TextBox();
            txtC = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            xis = new Button();
            button0 = new Button();
            menos = new Button();
            textBox4 = new TextBox();
            pictureBox2 = new PictureBox();
            label3 = new Label();
            DeltaValor = new TextBox();
            label4 = new Label();
            label5 = new Label();
            txtValor2 = new TextBox();
            txtValor1 = new TextBox();
            Calc = new Button();
            historico = new Button();
            Limpar = new Button();
            listBox1 = new ListBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(422, 81);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F);
            label1.Location = new Point(89, 81);
            label1.Name = "label1";
            label1.Size = new Size(153, 20);
            label1.TabIndex = 1;
            label1.Text = "Equação do 2° Grau";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(0, 133);
            label2.Name = "label2";
            label2.Size = new Size(422, 33);
            label2.TabIndex = 2;
            label2.Text = "(         ) x²+ (        )x+ (         ) =0";
            // 
            // txtA
            // 
            txtA.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtA.Location = new Point(21, 137);
            txtA.Multiline = true;
            txtA.Name = "txtA";
            txtA.Size = new Size(65, 34);
            txtA.TabIndex = 3;
            txtA.Text = "A";
            txtA.Click += clictxtA;
            // 
            // txtB
            // 
            txtB.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtB.Location = new Point(165, 137);
            txtB.Multiline = true;
            txtB.Name = "txtB";
            txtB.Size = new Size(65, 33);
            txtB.TabIndex = 4;
            txtB.Text = "B";
            txtB.Click += clictxtB;
            // 
            // txtC
            // 
            txtC.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtC.Location = new Point(290, 137);
            txtC.Multiline = true;
            txtC.Name = "txtC";
            txtC.Size = new Size(73, 29);
            txtC.TabIndex = 5;
            txtC.Text = "C";
            txtC.Click += txtclicC;
            // 
            // button1
            // 
            button1.BackColor = Color.Bisque;
            button1.Font = new Font("Microsoft Sans Serif", 12F);
            button1.Location = new Point(70, 183);
            button1.Name = "button1";
            button1.Size = new Size(89, 48);
            button1.TabIndex = 6;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Bisque;
            button2.Font = new Font("Microsoft Sans Serif", 12F);
            button2.Location = new Point(165, 183);
            button2.Name = "button2";
            button2.Size = new Size(89, 48);
            button2.TabIndex = 7;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Bisque;
            button3.Font = new Font("Microsoft Sans Serif", 12F);
            button3.Location = new Point(260, 183);
            button3.Name = "button3";
            button3.Size = new Size(91, 48);
            button3.TabIndex = 8;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Bisque;
            button4.Font = new Font("Microsoft Sans Serif", 12F);
            button4.Location = new Point(70, 237);
            button4.Name = "button4";
            button4.Size = new Size(89, 48);
            button4.TabIndex = 9;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Bisque;
            button5.Font = new Font("Microsoft Sans Serif", 12F);
            button5.Location = new Point(165, 237);
            button5.Name = "button5";
            button5.Size = new Size(89, 48);
            button5.TabIndex = 10;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.Bisque;
            button6.Font = new Font("Microsoft Sans Serif", 12F);
            button6.Location = new Point(260, 237);
            button6.Name = "button6";
            button6.Size = new Size(91, 48);
            button6.TabIndex = 11;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.Bisque;
            button7.Font = new Font("Microsoft Sans Serif", 12F);
            button7.Location = new Point(70, 291);
            button7.Name = "button7";
            button7.Size = new Size(89, 48);
            button7.TabIndex = 12;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.Bisque;
            button8.Font = new Font("Microsoft Sans Serif", 12F);
            button8.Location = new Point(165, 291);
            button8.Name = "button8";
            button8.Size = new Size(89, 48);
            button8.TabIndex = 13;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.Bisque;
            button9.Font = new Font("Microsoft Sans Serif", 12F);
            button9.Location = new Point(260, 291);
            button9.Name = "button9";
            button9.Size = new Size(91, 48);
            button9.TabIndex = 14;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button_Click;
            // 
            // xis
            // 
            xis.BackColor = Color.Bisque;
            xis.Font = new Font("Microsoft Sans Serif", 12F);
            xis.Location = new Point(70, 345);
            xis.Name = "xis";
            xis.Size = new Size(89, 48);
            xis.TabIndex = 15;
            xis.Text = "x";
            xis.UseVisualStyleBackColor = false;
            xis.Click += ClickX;
            // 
            // button0
            // 
            button0.BackColor = Color.Bisque;
            button0.Font = new Font("Microsoft Sans Serif", 12F);
            button0.Location = new Point(165, 345);
            button0.Name = "button0";
            button0.Size = new Size(89, 48);
            button0.TabIndex = 16;
            button0.Text = "0";
            button0.UseVisualStyleBackColor = false;
            button0.Click += button_Click;
            // 
            // menos
            // 
            menos.BackColor = Color.Bisque;
            menos.Font = new Font("Microsoft Sans Serif", 12F);
            menos.Location = new Point(260, 345);
            menos.Name = "menos";
            menos.Size = new Size(91, 48);
            menos.TabIndex = 17;
            menos.Text = "-";
            menos.UseVisualStyleBackColor = false;
            menos.Click += ClickTraco;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(73, 417);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(279, 232);
            textBox4.TabIndex = 18;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = SystemColors.ControlLightLight;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(165, 417);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(53, 41);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 19;
            pictureBox2.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ControlLightLight;
            label3.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(224, 426);
            label3.Name = "label3";
            label3.Size = new Size(21, 24);
            label3.TabIndex = 20;
            label3.Text = "=";
            // 
            // DeltaValor
            // 
            DeltaValor.BackColor = Color.DarkOrange;
            DeltaValor.Font = new Font("Microsoft Sans Serif", 12F);
            DeltaValor.Location = new Point(242, 418);
            DeltaValor.Multiline = true;
            DeltaValor.Name = "DeltaValor";
            DeltaValor.Size = new Size(92, 32);
            DeltaValor.TabIndex = 21;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ControlLightLight;
            label4.Font = new Font("Microsoft Sans Serif", 12F);
            label4.Location = new Point(224, 473);
            label4.Name = "label4";
            label4.Size = new Size(22, 20);
            label4.TabIndex = 22;
            label4.Text = "x\"";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ControlLightLight;
            label5.Font = new Font("Microsoft Sans Serif", 12F);
            label5.Location = new Point(89, 473);
            label5.Name = "label5";
            label5.Size = new Size(19, 20);
            label5.TabIndex = 23;
            label5.Text = "x'";
            // 
            // txtValor2
            // 
            txtValor2.BackColor = Color.DarkOrange;
            txtValor2.Font = new Font("Microsoft Sans Serif", 12F);
            txtValor2.Location = new Point(259, 473);
            txtValor2.Multiline = true;
            txtValor2.Name = "txtValor2";
            txtValor2.Size = new Size(92, 32);
            txtValor2.TabIndex = 24;
            // 
            // txtValor1
            // 
            txtValor1.BackColor = Color.DarkOrange;
            txtValor1.Font = new Font("Microsoft Sans Serif", 12F);
            txtValor1.Location = new Point(116, 473);
            txtValor1.Multiline = true;
            txtValor1.Name = "txtValor1";
            txtValor1.Size = new Size(92, 32);
            txtValor1.TabIndex = 27;
            // 
            // Calc
            // 
            Calc.BackColor = Color.Bisque;
            Calc.Font = new Font("Microsoft Sans Serif", 12F);
            Calc.Location = new Point(76, 511);
            Calc.Name = "Calc";
            Calc.Size = new Size(279, 44);
            Calc.TabIndex = 28;
            Calc.Text = "Calcular";
            Calc.UseVisualStyleBackColor = false;
            Calc.Click += Calc_Click;
            // 
            // historico
            // 
            historico.BackColor = Color.Bisque;
            historico.Font = new Font("Microsoft Sans Serif", 12F);
            historico.Location = new Point(75, 601);
            historico.Name = "historico";
            historico.Size = new Size(276, 48);
            historico.TabIndex = 29;
            historico.Text = "Ver Historico";
            historico.UseVisualStyleBackColor = false;
            historico.Click += historico_Click;
            // 
            // Limpar
            // 
            Limpar.BackColor = Color.Bisque;
            Limpar.Font = new Font("Microsoft Sans Serif", 12F);
            Limpar.Location = new Point(75, 557);
            Limpar.Name = "Limpar";
            Limpar.Size = new Size(276, 38);
            Limpar.TabIndex = 30;
            Limpar.Text = "Limpar";
            Limpar.UseVisualStyleBackColor = false;
            Limpar.Click += Limpar_Click;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Microsoft Sans Serif", 12F);
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(73, 648);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(279, 124);
            listBox1.TabIndex = 31;
            listBox1.Click += ListClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrange;
            ClientSize = new Size(420, 784);
            Controls.Add(listBox1);
            Controls.Add(Limpar);
            Controls.Add(historico);
            Controls.Add(Calc);
            Controls.Add(txtValor1);
            Controls.Add(txtValor2);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(DeltaValor);
            Controls.Add(label3);
            Controls.Add(pictureBox2);
            Controls.Add(textBox4);
            Controls.Add(menos);
            Controls.Add(button0);
            Controls.Add(xis);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtC);
            Controls.Add(txtB);
            Controls.Add(txtA);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Calculadora de Bhaskara";
            Click += button_Click;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private TextBox txtA;
        private TextBox txtB;
        private TextBox txtC;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button xis;
        private Button button0;
        private Button menos;
        private TextBox textBox4;
        private PictureBox pictureBox2;
        private Label label3;
        private TextBox DeltaValor;
        private Label label4;
        private Label label5;
        private TextBox txtValor2;
        private TextBox txtValor1;
        private Button Calc;
        private Button historico;
        private Button Limpar;
        private ListBox listBox1;
    }
}
