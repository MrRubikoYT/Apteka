namespace Apteka
{
    partial class Form3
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label nameLabel;
            System.Windows.Forms.Label kodLabel;
            System.Windows.Forms.Label formaLabel;
            System.Windows.Forms.Label dozirovkaLabel;
            System.Windows.Forms.Label proizvoditelLabel;
            System.Windows.Forms.Label srok_godnostiLabel;
            System.Windows.Forms.Label cenaLabel;
            this.lekarstvaDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lekarstvaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.database2DataSet = new Apteka.Database2DataSet();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.kodTextBox = new System.Windows.Forms.TextBox();
            this.formaTextBox = new System.Windows.Forms.TextBox();
            this.dozirovkaTextBox = new System.Windows.Forms.TextBox();
            this.proizvoditelTextBox = new System.Windows.Forms.TextBox();
            this.srok_godnostiTextBox = new System.Windows.Forms.TextBox();
            this.cenaTextBox = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button4 = new System.Windows.Forms.Button();
            this.lekarstvaTableAdapter = new Apteka.Database2DataSetTableAdapters.LekarstvaTableAdapter();
            this.tableAdapterManager = new Apteka.Database2DataSetTableAdapters.TableAdapterManager();
            nameLabel = new System.Windows.Forms.Label();
            kodLabel = new System.Windows.Forms.Label();
            formaLabel = new System.Windows.Forms.Label();
            dozirovkaLabel = new System.Windows.Forms.Label();
            proizvoditelLabel = new System.Windows.Forms.Label();
            srok_godnostiLabel = new System.Windows.Forms.Label();
            cenaLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.lekarstvaDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lekarstvaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.database2DataSet)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new System.Drawing.Point(13, 15);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new System.Drawing.Size(60, 13);
            nameLabel.TabIndex = 4;
            nameLabel.Text = "Название:";
            // 
            // kodLabel
            // 
            kodLabel.AutoSize = true;
            kodLabel.Location = new System.Drawing.Point(13, 41);
            kodLabel.Name = "kodLabel";
            kodLabel.Size = new System.Drawing.Size(29, 13);
            kodLabel.TabIndex = 6;
            kodLabel.Text = "Код;";
            // 
            // formaLabel
            // 
            formaLabel.AutoSize = true;
            formaLabel.Location = new System.Drawing.Point(13, 67);
            formaLabel.Name = "formaLabel";
            formaLabel.Size = new System.Drawing.Size(47, 13);
            formaLabel.TabIndex = 8;
            formaLabel.Text = "Форма;";
            // 
            // dozirovkaLabel
            // 
            dozirovkaLabel.AutoSize = true;
            dozirovkaLabel.Location = new System.Drawing.Point(13, 93);
            dozirovkaLabel.Name = "dozirovkaLabel";
            dozirovkaLabel.Size = new System.Drawing.Size(89, 13);
            dozirovkaLabel.TabIndex = 10;
            dozirovkaLabel.Text = "Дозировка (шт.)";
            // 
            // proizvoditelLabel
            // 
            proizvoditelLabel.AutoSize = true;
            proizvoditelLabel.Location = new System.Drawing.Point(242, 15);
            proizvoditelLabel.Name = "proizvoditelLabel";
            proizvoditelLabel.Size = new System.Drawing.Size(89, 13);
            proizvoditelLabel.TabIndex = 12;
            proizvoditelLabel.Text = "Производитель;";
            // 
            // srok_godnostiLabel
            // 
            srok_godnostiLabel.AutoSize = true;
            srok_godnostiLabel.Location = new System.Drawing.Point(242, 41);
            srok_godnostiLabel.Name = "srok_godnostiLabel";
            srok_godnostiLabel.Size = new System.Drawing.Size(98, 13);
            srok_godnostiLabel.TabIndex = 14;
            srok_godnostiLabel.Text = "Срок годности (г.)";
            // 
            // cenaLabel
            // 
            cenaLabel.AutoSize = true;
            cenaLabel.Location = new System.Drawing.Point(242, 67);
            cenaLabel.Name = "cenaLabel";
            cenaLabel.Size = new System.Drawing.Size(62, 13);
            cenaLabel.TabIndex = 18;
            cenaLabel.Text = "Цена (руб.)";
            // 
            // lekarstvaDataGridView
            // 
            this.lekarstvaDataGridView.AutoGenerateColumns = false;
            this.lekarstvaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.lekarstvaDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn9});
            this.lekarstvaDataGridView.DataSource = this.lekarstvaBindingSource;
            this.lekarstvaDataGridView.Location = new System.Drawing.Point(1, 116);
            this.lekarstvaDataGridView.Name = "lekarstvaDataGridView";
            this.lekarstvaDataGridView.Size = new System.Drawing.Size(921, 313);
            this.lekarstvaDataGridView.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Id_lekarstva";
            this.dataGridViewTextBoxColumn1.HeaderText = "Id_lekarstva";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Name";
            this.dataGridViewTextBoxColumn2.HeaderText = "Name";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Kod";
            this.dataGridViewTextBoxColumn3.HeaderText = "Kod";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Forma";
            this.dataGridViewTextBoxColumn4.HeaderText = "Forma";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Dozirovka";
            this.dataGridViewTextBoxColumn5.HeaderText = "Dozirovka";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Proizvoditel";
            this.dataGridViewTextBoxColumn6.HeaderText = "Proizvoditel";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Srok_godnosti";
            this.dataGridViewTextBoxColumn7.HeaderText = "Srok_godnosti";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "Cena";
            this.dataGridViewTextBoxColumn9.HeaderText = "Cena";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            // 
            // lekarstvaBindingSource
            // 
            this.lekarstvaBindingSource.DataMember = "Lekarstva";
            this.lekarstvaBindingSource.DataSource = this.database2DataSet;
            // 
            // database2DataSet
            // 
            this.database2DataSet.DataSetName = "Database2DataSet";
            this.database2DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // nameTextBox
            // 
            this.nameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Name", true));
            this.nameTextBox.Location = new System.Drawing.Point(108, 12);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(100, 20);
            this.nameTextBox.TabIndex = 5;
            // 
            // kodTextBox
            // 
            this.kodTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Kod", true));
            this.kodTextBox.Location = new System.Drawing.Point(108, 38);
            this.kodTextBox.Name = "kodTextBox";
            this.kodTextBox.Size = new System.Drawing.Size(100, 20);
            this.kodTextBox.TabIndex = 7;
            // 
            // formaTextBox
            // 
            this.formaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Forma", true));
            this.formaTextBox.Location = new System.Drawing.Point(108, 64);
            this.formaTextBox.Name = "formaTextBox";
            this.formaTextBox.Size = new System.Drawing.Size(100, 20);
            this.formaTextBox.TabIndex = 9;
            // 
            // dozirovkaTextBox
            // 
            this.dozirovkaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Dozirovka", true));
            this.dozirovkaTextBox.Location = new System.Drawing.Point(108, 90);
            this.dozirovkaTextBox.Name = "dozirovkaTextBox";
            this.dozirovkaTextBox.Size = new System.Drawing.Size(100, 20);
            this.dozirovkaTextBox.TabIndex = 11;
            // 
            // proizvoditelTextBox
            // 
            this.proizvoditelTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Proizvoditel", true));
            this.proizvoditelTextBox.Location = new System.Drawing.Point(367, 12);
            this.proizvoditelTextBox.Name = "proizvoditelTextBox";
            this.proizvoditelTextBox.Size = new System.Drawing.Size(100, 20);
            this.proizvoditelTextBox.TabIndex = 13;
            // 
            // srok_godnostiTextBox
            // 
            this.srok_godnostiTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Srok_godnosti", true));
            this.srok_godnostiTextBox.Location = new System.Drawing.Point(367, 38);
            this.srok_godnostiTextBox.Name = "srok_godnostiTextBox";
            this.srok_godnostiTextBox.Size = new System.Drawing.Size(100, 20);
            this.srok_godnostiTextBox.TabIndex = 15;
            // 
            // cenaTextBox
            // 
            this.cenaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.lekarstvaBindingSource, "Cena", true));
            this.cenaTextBox.Location = new System.Drawing.Point(367, 64);
            this.cenaTextBox.Name = "cenaTextBox";
            this.cenaTextBox.Size = new System.Drawing.Size(100, 20);
            this.cenaTextBox.TabIndex = 19;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(516, 25);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 20;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(516, 54);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 21;
            this.button2.Text = "Удалить";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(516, 83);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 22;
            this.button3.Text = "Изменить";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button4);
            this.groupBox1.Location = new System.Drawing.Point(713, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 104);
            this.groupBox1.TabIndex = 23;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Отчет";
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(18, 61);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(173, 23);
            this.button4.TabIndex = 0;
            this.button4.Text = "Печать";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // lekarstvaTableAdapter
            // 
            this.lekarstvaTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.LekarstvaTableAdapter = this.lekarstvaTableAdapter;
            this.tableAdapterManager.PostavshikTableAdapter = null;
            this.tableAdapterManager.ProdagiTableAdapter = null;
            this.tableAdapterManager.ScladTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = Apteka.Database2DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(928, 429);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(nameLabel);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(kodLabel);
            this.Controls.Add(this.kodTextBox);
            this.Controls.Add(formaLabel);
            this.Controls.Add(this.formaTextBox);
            this.Controls.Add(dozirovkaLabel);
            this.Controls.Add(this.dozirovkaTextBox);
            this.Controls.Add(proizvoditelLabel);
            this.Controls.Add(this.proizvoditelTextBox);
            this.Controls.Add(srok_godnostiLabel);
            this.Controls.Add(this.srok_godnostiTextBox);
            this.Controls.Add(cenaLabel);
            this.Controls.Add(this.cenaTextBox);
            this.Controls.Add(this.lekarstvaDataGridView);
            this.Name = "Form3";
            this.Text = "Лекарства";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lekarstvaDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lekarstvaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.database2DataSet)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Database2DataSet database2DataSet;
        private System.Windows.Forms.BindingSource lekarstvaBindingSource;
        private Database2DataSetTableAdapters.LekarstvaTableAdapter lekarstvaTableAdapter;
        private Database2DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridView lekarstvaDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox kodTextBox;
        private System.Windows.Forms.TextBox formaTextBox;
        private System.Windows.Forms.TextBox dozirovkaTextBox;
        private System.Windows.Forms.TextBox proizvoditelTextBox;
        private System.Windows.Forms.TextBox srok_godnostiTextBox;
        private System.Windows.Forms.TextBox cenaTextBox;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button4;
    }
}