namespace CalculadoraIVA
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.labelPrice = new System.Windows.Forms.Label();
            this.labelQty = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.grpDiscount = new System.Windows.Forms.GroupBox();
            this.rbD20 = new System.Windows.Forms.RadioButton();
            this.rbD10 = new System.Windows.Forms.RadioButton();
            this.rbD5 = new System.Windows.Forms.RadioButton();
            this.rbD0 = new System.Windows.Forms.RadioButton();
            this.chkPartner = new System.Windows.Forms.CheckBox();
            this.grpIva = new System.Windows.Forms.GroupBox();
            this.rbIva21 = new System.Windows.Forms.RadioButton();
            this.rbIva10 = new System.Windows.Forms.RadioButton();
            this.rbIva4 = new System.Windows.Forms.RadioButton();
            this.rbIva0 = new System.Windows.Forms.RadioButton(); // <--- NUEVO
            this.button1 = new System.Windows.Forms.Button();
            this.labelRes1 = new System.Windows.Forms.Label();
            this.txtNoIva = new System.Windows.Forms.TextBox();
            this.labelRes2 = new System.Windows.Forms.Label();
            this.txtWithIva = new System.Windows.Forms.TextBox();
            this.grpDiscount.SuspendLayout();
            this.grpIva.SuspendLayout();
            this.SuspendLayout();

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "CALCULADORA IVA";

            // labelPrice
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(14, 50);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(40, 15);
            this.labelPrice.Text = "Precio:";

            // txtPrice
            this.txtPrice.Location = new System.Drawing.Point(80, 47);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(100, 23);
            this.txtPrice.TabIndex = 1;

            // labelQty
            this.labelQty.AutoSize = true;
            this.labelQty.Location = new System.Drawing.Point(14, 90);
            this.labelQty.Name = "labelQty";
            this.labelQty.Size = new System.Drawing.Size(58, 15);
            this.labelQty.Text = "Cantidad:";

            // txtQuantity
            this.txtQuantity.Location = new System.Drawing.Point(80, 87);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(100, 23);
            this.txtQuantity.TabIndex = 2;
            this.txtQuantity.TextChanged += new System.EventHandler(this.txtQuantity_TextChanged);

            // grpDiscount
            this.grpDiscount.Controls.Add(this.rbD20);
            this.grpDiscount.Controls.Add(this.rbD10);
            this.grpDiscount.Controls.Add(this.rbD5);
            this.grpDiscount.Controls.Add(this.rbD0);
            this.grpDiscount.Location = new System.Drawing.Point(220, 40);
            this.grpDiscount.Name = "grpDiscount";
            this.grpDiscount.Size = new System.Drawing.Size(150, 130);
            this.grpDiscount.TabIndex = 3;
            this.grpDiscount.TabStop = false;
            this.grpDiscount.Text = "Descuento";

            // rbD20
            this.rbD20.AutoSize = true;
            this.rbD20.Location = new System.Drawing.Point(15, 97);
            this.rbD20.Name = "rbD20";
            this.rbD20.Size = new System.Drawing.Size(50, 19);
            this.rbD20.Text = "20 %";
            this.rbD20.UseVisualStyleBackColor = true;

            // rbD10
            this.rbD10.AutoSize = true;
            this.rbD10.Location = new System.Drawing.Point(15, 72);
            this.rbD10.Name = "rbD10";
            this.rbD10.Size = new System.Drawing.Size(50, 19);
            this.rbD10.Text = "10 %";
            this.rbD10.UseVisualStyleBackColor = true;

            // rbD5
            this.rbD5.AutoSize = true;
            this.rbD5.Location = new System.Drawing.Point(15, 47);
            this.rbD5.Name = "rbD5";
            this.rbD5.Size = new System.Drawing.Size(44, 19);
            this.rbD5.Text = "5 %";
            this.rbD5.UseVisualStyleBackColor = true;

            // rbD0
            this.rbD0.AutoSize = true;
            this.rbD0.Checked = true;
            this.rbD0.Location = new System.Drawing.Point(15, 22);
            this.rbD0.Name = "rbD0";
            this.rbD0.Size = new System.Drawing.Size(44, 19);
            this.rbD0.Text = "0 %";
            this.rbD0.UseVisualStyleBackColor = true;

            // chkPartner
            this.chkPartner.AutoSize = true;
            this.chkPartner.Location = new System.Drawing.Point(220, 180);
            this.chkPartner.Name = "chkPartner";
            this.chkPartner.Size = new System.Drawing.Size(104, 19);
            this.chkPartner.TabIndex = 4;
            this.chkPartner.Text = "Socio (30 %)";
            this.chkPartner.UseVisualStyleBackColor = true;
            this.chkPartner.CheckedChanged += new System.EventHandler(this.chkPartner_CheckedChanged);

            // grpIva
            this.grpIva.Controls.Add(this.rbIva21);
            this.grpIva.Controls.Add(this.rbIva10);
            this.grpIva.Controls.Add(this.rbIva4);
            this.grpIva.Controls.Add(this.rbIva0); // AÑADIR EL NUEVO AL GRUPO
            this.grpIva.Location = new System.Drawing.Point(390, 40);
            this.grpIva.Name = "grpIva";
            this.grpIva.Size = new System.Drawing.Size(120, 130); // MAS ALTO
            this.grpIva.TabIndex = 5;
            this.grpIva.TabStop = false;
            this.grpIva.Text = "IVA";

            // rbIva0 (NUEVO - Posición superior)
            this.rbIva0.AutoSize = true;
            this.rbIva0.Location = new System.Drawing.Point(15, 22);
            this.rbIva0.Name = "rbIva0";
            this.rbIva0.Size = new System.Drawing.Size(44, 19);
            this.rbIva0.Text = "0 %";
            this.rbIva0.UseVisualStyleBackColor = true;

            // rbIva4 (Mochido abajo)
            this.rbIva4.AutoSize = true;
            this.rbIva4.Checked = true; // Dejamos el 4% como marcado por defecto
            this.rbIva4.Location = new System.Drawing.Point(15, 47);
            this.rbIva4.Name = "rbIva4";
            this.rbIva4.Size = new System.Drawing.Size(44, 19);
            this.rbIva4.Text = "4 %";
            this.rbIva4.UseVisualStyleBackColor = true;

            // rbIva10 (Movido abajo)
            this.rbIva10.AutoSize = true;
            this.rbIva10.Location = new System.Drawing.Point(15, 72);
            this.rbIva10.Name = "rbIva10";
            this.rbIva10.Size = new System.Drawing.Size(50, 19);
            this.rbIva10.Text = "10 %";
            this.rbIva10.UseVisualStyleBackColor = true;

            // rbIva21 (Movido abajo)
            this.rbIva21.AutoSize = true;
            this.rbIva21.Location = new System.Drawing.Point(15, 97);
            this.rbIva21.Name = "rbIva21";
            this.rbIva21.Size = new System.Drawing.Size(50, 19);
            this.rbIva21.Text = "21 %";
            this.rbIva21.UseVisualStyleBackColor = true;

            // button1
            this.button1.Location = new System.Drawing.Point(390, 180); // Bajado un poco
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(120, 40);
            this.button1.TabIndex = 6;
            this.button1.Text = "CALCULAR";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);

            // labelRes1
            this.labelRes1.AutoSize = true;
            this.labelRes1.Location = new System.Drawing.Point(80, 240); // Bajado
            this.labelRes1.Name = "labelRes1";
            this.labelRes1.Size = new System.Drawing.Size(70, 15);
            this.labelRes1.Text = "Sin IVA (€):";

            // txtNoIva
            this.txtNoIva.Location = new System.Drawing.Point(160, 237); // Bajado
            this.txtNoIva.Name = "txtNoIva";
            this.txtNoIva.ReadOnly = true;
            this.txtNoIva.Size = new System.Drawing.Size(100, 23);
            this.txtNoIva.TabIndex = 7;

            // labelRes2
            this.labelRes2.AutoSize = true;
            this.labelRes2.Location = new System.Drawing.Point(280, 240); // Bajado
            this.labelRes2.Name = "labelRes2";
            this.labelRes2.Size = new System.Drawing.Size(74, 15);
            this.labelRes2.Text = "Con IVA (€):";

            // txtWithIva
            this.txtWithIva.Location = new System.Drawing.Point(360, 237); // Bajado
            this.txtWithIva.Name = "txtWithIva";
            this.txtWithIva.ReadOnly = true;
            this.txtWithIva.Size = new System.Drawing.Size(100, 23);
            this.txtWithIva.TabIndex = 8;
            this.txtWithIva.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 300);
            this.Controls.Add(this.txtWithIva);
            this.Controls.Add(this.labelRes2);
            this.Controls.Add(this.txtNoIva);
            this.Controls.Add(this.labelRes1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.grpIva);
            this.Controls.Add(this.chkPartner);
            this.Controls.Add(this.grpDiscount);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.labelQty);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.labelPrice);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Calculadora IVA";
            this.grpDiscount.ResumeLayout(false);
            this.grpDiscount.PerformLayout();
            this.grpIva.ResumeLayout(false);
            this.grpIva.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Label labelQty;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.GroupBox grpDiscount;
        private System.Windows.Forms.RadioButton rbD20;
        private System.Windows.Forms.RadioButton rbD10;
        private System.Windows.Forms.RadioButton rbD5;
        private System.Windows.Forms.RadioButton rbD0;
        private System.Windows.Forms.CheckBox chkPartner;
        private System.Windows.Forms.GroupBox grpIva;
        private System.Windows.Forms.RadioButton rbIva21;
        private System.Windows.Forms.RadioButton rbIva10;
        private System.Windows.Forms.RadioButton rbIva4;
        private System.Windows.Forms.RadioButton rbIva0; // Declaración del nuevo botón
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label labelRes1;
        private System.Windows.Forms.TextBox txtNoIva;
        private System.Windows.Forms.Label labelRes2;
        private System.Windows.Forms.TextBox txtWithIva;
    }
}