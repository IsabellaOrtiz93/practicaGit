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
            label1 = new Label();
            txtTelegrama = new TextBox();
            label2 = new Label();
            txtPrecio = new TextBox();
            button1 = new Button();
            rUrgente = new RadioButton();
            rOrdinario = new RadioButton();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 48);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "Texto:";
            // 
            // txtTelegrama
            // 
            txtTelegrama.Location = new Point(70, 81);
            txtTelegrama.Multiline = true;
            txtTelegrama.Name = "txtTelegrama";
            txtTelegrama.Size = new Size(395, 69);
            txtTelegrama.TabIndex = 1;
            txtTelegrama.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 218);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 2;
            label2.Text = "Coste:";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(142, 215);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(100, 23);
            txtPrecio.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(410, 210);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 5;
            button1.Text = "Calcular";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // rUrgente
            // 
            rUrgente.AutoSize = true;
            rUrgente.Location = new Point(70, 175);
            rUrgente.Name = "rUrgente";
            rUrgente.Size = new Size(72, 19);
            rUrgente.TabIndex = 6;
            rUrgente.TabStop = true;
            rUrgente.Text = "Urgente?";
            rUrgente.UseVisualStyleBackColor = true;
            // 
            // rOrdinario
            // 
            rOrdinario.AutoSize = true;
            rOrdinario.Location = new Point(162, 175);
            rOrdinario.Name = "rOrdinario";
            rOrdinario.Size = new Size(80, 19);
            rOrdinario.TabIndex = 7;
            rOrdinario.TabStop = true;
            rOrdinario.Text = "Ordinario?";
            rOrdinario.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(588, 320);
            Controls.Add(rOrdinario);
            Controls.Add(rUrgente);
            Controls.Add(button1);
            Controls.Add(txtPrecio);
            Controls.Add(label2);
            Controls.Add(txtTelegrama);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Ejercicio Telegrama";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTelegrama;
        private Label label2;
        private TextBox txtPrecio;
        private Button button1;
        private RadioButton rUrgente;
        private RadioButton rOrdinario;
    }
}
