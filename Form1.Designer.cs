namespace Calculo_logaritmo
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
            btnCalcular = new Button();
            txtA = new TextBox();
            txtB = new TextBox();
            label1 = new Label();
            rtbPassos = new RichTextBox();
            SuspendLayout();
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(148, 92);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(150, 46);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // txtA
            // 
            txtA.Location = new Point(56, 160);
            txtA.Name = "txtA";
            txtA.Size = new Size(200, 39);
            txtA.TabIndex = 1;
            // 
            // txtB
            // 
            txtB.Location = new Point(371, 160);
            txtB.Name = "txtB";
            txtB.Size = new Size(200, 39);
            txtB.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(262, 160);
            label1.Name = "label1";
            label1.Size = new Size(96, 32);
            label1.TabIndex = 3;
            label1.Text = "na base";
            // 
            // rtbPassos
            // 
            rtbPassos.Location = new Point(56, 219);
            rtbPassos.Name = "rtbPassos";
            rtbPassos.Size = new Size(707, 753);
            rtbPassos.TabIndex = 4;
            rtbPassos.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 995);
            Controls.Add(rtbPassos);
            Controls.Add(label1);
            Controls.Add(txtB);
            Controls.Add(txtA);
            Controls.Add(btnCalcular);
            Name = "Form1";
            Text = "Calculo logaritmo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalcular;
        private TextBox txtA;
        private TextBox txtB;
        private Label label1;
        private RichTextBox rtbPassos;
    }
}
