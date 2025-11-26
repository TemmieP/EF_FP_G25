namespace EF_FP_G25
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.GB_Client = new System.Windows.Forms.GroupBox();
            this.btnRegistProd = new System.Windows.Forms.Button();
            this.btnRegistClien = new System.Windows.Forms.Button();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtCat = new System.Windows.Forms.TextBox();
            this.txtNomProd = new System.Windows.Forms.TextBox();
            this.txtCodig = new System.Windows.Forms.TextBox();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.txtDNI = new System.Windows.Forms.TextBox();
            this.txtApell = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.GB_Asig = new System.Windows.Forms.GroupBox();
            this.btnAsigna = new System.Windows.Forms.Button();
            this.txtasigProduc = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtasigClient = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.listaproductos = new System.Windows.Forms.ListBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.DGVListaClient = new System.Windows.Forms.DataGridView();
            this.Nombres = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Apellidos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DNI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Celular = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotal = new System.Windows.Forms.TextBox();
            this.GB_Client.SuspendLayout();
            this.GB_Asig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVListaClient)).BeginInit();
            this.SuspendLayout();
            // 
            // GB_Client
            // 
            this.GB_Client.Controls.Add(this.btnRegistProd);
            this.GB_Client.Controls.Add(this.btnRegistClien);
            this.GB_Client.Controls.Add(this.txtPrecio);
            this.GB_Client.Controls.Add(this.txtCat);
            this.GB_Client.Controls.Add(this.txtNomProd);
            this.GB_Client.Controls.Add(this.txtCodig);
            this.GB_Client.Controls.Add(this.txtNumero);
            this.GB_Client.Controls.Add(this.txtDNI);
            this.GB_Client.Controls.Add(this.txtApell);
            this.GB_Client.Controls.Add(this.txtNombre);
            this.GB_Client.Controls.Add(this.label11);
            this.GB_Client.Controls.Add(this.label10);
            this.GB_Client.Controls.Add(this.label9);
            this.GB_Client.Controls.Add(this.label8);
            this.GB_Client.Controls.Add(this.label7);
            this.GB_Client.Controls.Add(this.label6);
            this.GB_Client.Controls.Add(this.label5);
            this.GB_Client.Controls.Add(this.label4);
            this.GB_Client.Controls.Add(this.label3);
            this.GB_Client.Controls.Add(this.label2);
            this.GB_Client.Location = new System.Drawing.Point(12, 44);
            this.GB_Client.Name = "GB_Client";
            this.GB_Client.Size = new System.Drawing.Size(343, 453);
            this.GB_Client.TabIndex = 1;
            this.GB_Client.TabStop = false;
            this.GB_Client.Text = "Registrar";
            // 
            // btnRegistProd
            // 
            this.btnRegistProd.Location = new System.Drawing.Point(66, 382);
            this.btnRegistProd.Name = "btnRegistProd";
            this.btnRegistProd.Size = new System.Drawing.Size(153, 23);
            this.btnRegistProd.TabIndex = 19;
            this.btnRegistProd.Text = "Registrar";
            this.btnRegistProd.UseVisualStyleBackColor = true;
            this.btnRegistProd.Click += new System.EventHandler(this.btnRegistProd_Click);
            // 
            // btnRegistClien
            // 
            this.btnRegistClien.Location = new System.Drawing.Point(66, 192);
            this.btnRegistClien.Name = "btnRegistClien";
            this.btnRegistClien.Size = new System.Drawing.Size(153, 23);
            this.btnRegistClien.TabIndex = 18;
            this.btnRegistClien.Text = "Registrar";
            this.btnRegistClien.UseVisualStyleBackColor = true;
            this.btnRegistClien.Click += new System.EventHandler(this.btnRegistClien_Click);
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(93, 347);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(142, 20);
            this.txtPrecio.TabIndex = 17;
            // 
            // txtCat
            // 
            this.txtCat.Location = new System.Drawing.Point(93, 318);
            this.txtCat.Name = "txtCat";
            this.txtCat.Size = new System.Drawing.Size(142, 20);
            this.txtCat.TabIndex = 16;
            // 
            // txtNomProd
            // 
            this.txtNomProd.Location = new System.Drawing.Point(93, 289);
            this.txtNomProd.Name = "txtNomProd";
            this.txtNomProd.Size = new System.Drawing.Size(142, 20);
            this.txtNomProd.TabIndex = 15;
            // 
            // txtCodig
            // 
            this.txtCodig.Location = new System.Drawing.Point(93, 260);
            this.txtCodig.Name = "txtCodig";
            this.txtCodig.Size = new System.Drawing.Size(142, 20);
            this.txtCodig.TabIndex = 14;
            // 
            // txtNumero
            // 
            this.txtNumero.Location = new System.Drawing.Point(93, 158);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(142, 20);
            this.txtNumero.TabIndex = 13;
            // 
            // txtDNI
            // 
            this.txtDNI.Location = new System.Drawing.Point(93, 125);
            this.txtDNI.Name = "txtDNI";
            this.txtDNI.Size = new System.Drawing.Size(142, 20);
            this.txtDNI.TabIndex = 12;
            // 
            // txtApell
            // 
            this.txtApell.Location = new System.Drawing.Point(93, 95);
            this.txtApell.Name = "txtApell";
            this.txtApell.Size = new System.Drawing.Size(142, 20);
            this.txtApell.TabIndex = 11;
            this.txtApell.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(93, 62);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(142, 20);
            this.txtNombre.TabIndex = 10;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(11, 350);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(40, 13);
            this.label11.TabIndex = 9;
            this.label11.Text = "Precio:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(11, 321);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(57, 13);
            this.label10.TabIndex = 8;
            this.label10.Text = "Categoría:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(11, 292);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 13);
            this.label9.TabIndex = 7;
            this.label9.Text = "Nombre:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(11, 263);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 13);
            this.label8.TabIndex = 6;
            this.label8.Text = "Código:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 229);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 16);
            this.label7.TabIndex = 5;
            this.label7.Text = "Productos";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 161);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 13);
            this.label6.TabIndex = 4;
            this.label6.Text = "Número celular:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(11, 128);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "DNI:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 98);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Apellidos:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Nombre(s):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Clientes";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Bienvenido!";
            // 
            // GB_Asig
            // 
            this.GB_Asig.Controls.Add(this.btnAsigna);
            this.GB_Asig.Controls.Add(this.txtasigProduc);
            this.GB_Asig.Controls.Add(this.label13);
            this.GB_Asig.Controls.Add(this.txtasigClient);
            this.GB_Asig.Controls.Add(this.label12);
            this.GB_Asig.Location = new System.Drawing.Point(361, 44);
            this.GB_Asig.Name = "GB_Asig";
            this.GB_Asig.Size = new System.Drawing.Size(223, 174);
            this.GB_Asig.TabIndex = 3;
            this.GB_Asig.TabStop = false;
            this.GB_Asig.Text = "Asignar productos comprados";
            // 
            // btnAsigna
            // 
            this.btnAsigna.Location = new System.Drawing.Point(9, 128);
            this.btnAsigna.Name = "btnAsigna";
            this.btnAsigna.Size = new System.Drawing.Size(153, 23);
            this.btnAsigna.TabIndex = 20;
            this.btnAsigna.Text = "Asignar";
            this.btnAsigna.UseVisualStyleBackColor = true;
            this.btnAsigna.Click += new System.EventHandler(this.btnAsigna_Click);
            // 
            // txtasigProduc
            // 
            this.txtasigProduc.Location = new System.Drawing.Point(9, 98);
            this.txtasigProduc.Name = "txtasigProduc";
            this.txtasigProduc.Size = new System.Drawing.Size(112, 20);
            this.txtasigProduc.TabIndex = 22;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(6, 79);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(105, 13);
            this.label13.TabIndex = 21;
            this.label13.Text = "Código del producto:";
            this.label13.Click += new System.EventHandler(this.label13_Click);
            // 
            // txtasigClient
            // 
            this.txtasigClient.Location = new System.Drawing.Point(9, 46);
            this.txtasigClient.Name = "txtasigClient";
            this.txtasigClient.Size = new System.Drawing.Size(112, 20);
            this.txtasigClient.TabIndex = 20;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(6, 28);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(80, 13);
            this.label12.TabIndex = 20;
            this.label12.Text = "DNI del cliente:";
            // 
            // listaproductos
            // 
            this.listaproductos.FormattingEnabled = true;
            this.listaproductos.Location = new System.Drawing.Point(361, 258);
            this.listaproductos.Name = "listaproductos";
            this.listaproductos.Size = new System.Drawing.Size(228, 212);
            this.listaproductos.TabIndex = 4;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(361, 230);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(135, 16);
            this.label14.TabIndex = 20;
            this.label14.Text = "Lista de productos";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(618, 42);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(120, 16);
            this.label15.TabIndex = 21;
            this.label15.Text = "Lista de clientes";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(618, 333);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(181, 16);
            this.label16.TabIndex = 22;
            this.label16.Text = "Total gastado por cliente";
            // 
            // DGVListaClient
            // 
            this.DGVListaClient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVListaClient.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Nombres,
            this.Apellidos,
            this.DNI,
            this.Celular});
            this.DGVListaClient.Location = new System.Drawing.Point(621, 72);
            this.DGVListaClient.Name = "DGVListaClient";
            this.DGVListaClient.ReadOnly = true;
            this.DGVListaClient.Size = new System.Drawing.Size(443, 258);
            this.DGVListaClient.TabIndex = 23;
            this.DGVListaClient.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVListaClient_CellContentClick);
            // 
            // Nombres
            // 
            this.Nombres.HeaderText = "Nombres";
            this.Nombres.Name = "Nombres";
            this.Nombres.ReadOnly = true;
            // 
            // Apellidos
            // 
            this.Apellidos.HeaderText = "Apellidos";
            this.Apellidos.Name = "Apellidos";
            this.Apellidos.ReadOnly = true;
            // 
            // DNI
            // 
            this.DNI.HeaderText = "DNI";
            this.DNI.Name = "DNI";
            this.DNI.ReadOnly = true;
            // 
            // Celular
            // 
            this.Celular.HeaderText = "Celular";
            this.Celular.Name = "Celular";
            this.Celular.ReadOnly = true;
            // 
            // lblTotal
            // 
            this.lblTotal.Location = new System.Drawing.Point(621, 362);
            this.lblTotal.Multiline = true;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.ReadOnly = true;
            this.lblTotal.Size = new System.Drawing.Size(170, 86);
            this.lblTotal.TabIndex = 28;
            this.lblTotal.TextChanged += new System.EventHandler(this.lblTotal_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1085, 562);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.DGVListaClient);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.listaproductos);
            this.Controls.Add(this.GB_Asig);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GB_Client);
            this.Name = "Form1";
            this.Text = "EF_FP_G25";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.GB_Client.ResumeLayout(false);
            this.GB_Client.PerformLayout();
            this.GB_Asig.ResumeLayout(false);
            this.GB_Asig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVListaClient)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox GB_Client;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtApell;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.TextBox txtDNI;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtCat;
        private System.Windows.Forms.TextBox txtNomProd;
        private System.Windows.Forms.TextBox txtCodig;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Button btnRegistProd;
        private System.Windows.Forms.Button btnRegistClien;
        private System.Windows.Forms.GroupBox GB_Asig;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtasigClient;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnAsigna;
        private System.Windows.Forms.TextBox txtasigProduc;
        private System.Windows.Forms.ListBox listaproductos;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DataGridView DGVListaClient;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombres;
        private System.Windows.Forms.DataGridViewTextBoxColumn Apellidos;
        private System.Windows.Forms.DataGridViewTextBoxColumn DNI;
        private System.Windows.Forms.DataGridViewTextBoxColumn Celular;
        private System.Windows.Forms.TextBox lblTotal;
    }
}

