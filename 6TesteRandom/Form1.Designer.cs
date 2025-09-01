namespace _6TesteRandom
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnNext = new System.Windows.Forms.Button();
            this.lblNext = new System.Windows.Forms.Label();
            this.btnNextParametro = new System.Windows.Forms.Button();
            this.txtBoxNextParametro = new System.Windows.Forms.TextBox();
            this.lblNextParametro = new System.Windows.Forms.Label();
            this.btnIntervalo = new System.Windows.Forms.Button();
            this.txtBoxMinValor = new System.Windows.Forms.TextBox();
            this.txtBoxMaxValor = new System.Windows.Forms.TextBox();
            this.lblResultadoIntervalo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnNext
            // 
            this.btnNext.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.Location = new System.Drawing.Point(12, 12);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(527, 70);
            this.btnNext.TabIndex = 0;
            this.btnNext.Text = "Next( )";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // lblNext
            // 
            this.lblNext.AutoSize = true;
            this.lblNext.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNext.Location = new System.Drawing.Point(168, 101);
            this.lblNext.Name = "lblNext";
            this.lblNext.Size = new System.Drawing.Size(225, 37);
            this.lblNext.TabIndex = 1;
            this.lblNext.Text = "ResultadoNext";
            this.lblNext.Click += new System.EventHandler(this.lblNext_Click);
            // 
            // btnNextParametro
            // 
            this.btnNextParametro.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextParametro.Location = new System.Drawing.Point(12, 159);
            this.btnNextParametro.Name = "btnNextParametro";
            this.btnNextParametro.Size = new System.Drawing.Size(527, 67);
            this.btnNextParametro.TabIndex = 2;
            this.btnNextParametro.Text = "Next(int maxValor)";
            this.btnNextParametro.UseVisualStyleBackColor = true;
            this.btnNextParametro.Click += new System.EventHandler(this.btnNextParametro_Click);
            // 
            // txtBoxNextParametro
            // 
            this.txtBoxNextParametro.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxNextParametro.Location = new System.Drawing.Point(12, 232);
            this.txtBoxNextParametro.Name = "txtBoxNextParametro";
            this.txtBoxNextParametro.Size = new System.Drawing.Size(527, 44);
            this.txtBoxNextParametro.TabIndex = 3;
            this.txtBoxNextParametro.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblNextParametro
            // 
            this.lblNextParametro.AutoSize = true;
            this.lblNextParametro.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNextParametro.Location = new System.Drawing.Point(96, 291);
            this.lblNextParametro.Name = "lblNextParametro";
            this.lblNextParametro.Size = new System.Drawing.Size(375, 37);
            this.lblNextParametro.TabIndex = 4;
            this.lblNextParametro.Text = "ResultadoNextParametro";
            // 
            // btnIntervalo
            // 
            this.btnIntervalo.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIntervalo.Location = new System.Drawing.Point(12, 364);
            this.btnIntervalo.Name = "btnIntervalo";
            this.btnIntervalo.Size = new System.Drawing.Size(527, 48);
            this.btnIntervalo.TabIndex = 5;
            this.btnIntervalo.Text = "Next(int minValor, maxValor)";
            this.btnIntervalo.UseVisualStyleBackColor = true;
            this.btnIntervalo.Click += new System.EventHandler(this.btnIntervalo_Click);
            // 
            // txtBoxMinValor
            // 
            this.txtBoxMinValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxMinValor.Location = new System.Drawing.Point(12, 436);
            this.txtBoxMinValor.Name = "txtBoxMinValor";
            this.txtBoxMinValor.Size = new System.Drawing.Size(250, 44);
            this.txtBoxMinValor.TabIndex = 6;
            // 
            // txtBoxMaxValor
            // 
            this.txtBoxMaxValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxMaxValor.Location = new System.Drawing.Point(292, 436);
            this.txtBoxMaxValor.Name = "txtBoxMaxValor";
            this.txtBoxMaxValor.Size = new System.Drawing.Size(247, 44);
            this.txtBoxMaxValor.TabIndex = 7;
            // 
            // lblResultadoIntervalo
            // 
            this.lblResultadoIntervalo.AutoSize = true;
            this.lblResultadoIntervalo.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultadoIntervalo.Location = new System.Drawing.Point(134, 510);
            this.lblResultadoIntervalo.Name = "lblResultadoIntervalo";
            this.lblResultadoIntervalo.Size = new System.Drawing.Size(281, 37);
            this.lblResultadoIntervalo.TabIndex = 8;
            this.lblResultadoIntervalo.Text = "ResultadoIntervalo";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(551, 578);
            this.Controls.Add(this.lblResultadoIntervalo);
            this.Controls.Add(this.txtBoxMaxValor);
            this.Controls.Add(this.txtBoxMinValor);
            this.Controls.Add(this.btnIntervalo);
            this.Controls.Add(this.lblNextParametro);
            this.Controls.Add(this.txtBoxNextParametro);
            this.Controls.Add(this.btnNextParametro);
            this.Controls.Add(this.lblNext);
            this.Controls.Add(this.btnNext);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblNext;
        private System.Windows.Forms.Button btnNextParametro;
        private System.Windows.Forms.TextBox txtBoxNextParametro;
        private System.Windows.Forms.Label lblNextParametro;
        private System.Windows.Forms.Button btnIntervalo;
        private System.Windows.Forms.TextBox txtBoxMinValor;
        private System.Windows.Forms.TextBox txtBoxMaxValor;
        private System.Windows.Forms.Label lblResultadoIntervalo;
    }
}

