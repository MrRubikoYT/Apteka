namespace Apteka
{
    partial class Form5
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
            System.Windows.Forms.Label adresLabel;
            System.Windows.Forms.Label otvetstvennoe_licoLabel;
            System.Windows.Forms.Label zapasiLabel;
            System.Windows.Forms.Label label1;
            this.adresTextBox = new System.Windows.Forms.TextBox();
            this.otvetstvennoe_licoTextBox = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.database2DataSet = new Apteka.Database2DataSet();
            this.scladBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.scladTableAdapter = new Apteka.Database2DataSetTableAdapters.ScladTableAdapter();
            this.tableAdapterManager = new Apteka.Database2DataSetTableAdapters.TableAdapterManager();
            this.scladDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            adresLabel = new System.Windows.Forms.Label();
            otvetstvennoe_licoLabel = new System.Windows.Forms.Label();
            zapasiLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.database2DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.scladBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.scladDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // adresLabel
            // 
            adresLabel.AutoSize = true;
            adresLabel.Location = new System.Drawing.Point(12, 20);
            adresLabel.Name = "adresLabel";
            adresLabel.Size = new System.Drawing.Size(80, 13);
            adresLabel.TabIndex = 3;
            adresLabel.Text = "Адрес склада:";
            // 
            // otvetstvennoe_licoLabel
            // 
            otvetstvennoe_licoLabel.AutoSize = true;
            otvetstvennoe_licoLabel.Location = new System.Drawing.Point(12, 46);
            otvetstvennoe_licoLabel.Name = "otvetstvennoe_licoLabel";
            otvetstvennoe_licoLabel.Size = new System.Drawing.Size(114, 13);
            otvetstvennoe_licoLabel.TabIndex = 5;
            otvetstvennoe_licoLabel.Text = "Ответственное лицо:";
            // 
            // zapasiLabel
            // 
            zapasiLabel.AutoEllipsis = true;
            zapasiLabel.AutoSize = true;
            zapasiLabel.Location = new System.Drawing.Point(12, 72);
            zapasiLabel.Name = "zapasiLabel";
            zapasiLabel.Size = new System.Drawing.Size(106, 13);
            zapasiLabel.TabIndex = 7;
            zapasiLabel.Text = "Кол-во препоратов:";
            // 
            // label1
            // 
            label1.AutoEllipsis = true;
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(12, 97);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(88, 13);
            label1.TabIndex = 28;
            label1.Text = "ID Поставщика:";
            // 
            // adresTextBox
            // 
            this.adresTextBox.Location = new System.Drawing.Point(127, 17);
            this.adresTextBox.Name = "adresTextBox";
            this.adresTextBox.Size = new System.Drawing.Size(100, 20);
            this.adresTextBox.TabIndex = 4;
            // 
            // otvetstvennoe_licoTextBox
            // 
            this.otvetstvennoe_licoTextBox.Location = new System.Drawing.Point(127, 43);
            this.otvetstvennoe_licoTextBox.Name = "otvetstvennoe_licoTextBox";
            this.otvetstvennoe_licoTextBox.Size = new System.Drawing.Size(100, 20);
            this.otvetstvennoe_licoTextBox.TabIndex = 6;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(263, 66);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 25;
            this.button3.Text = "Изменить";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(263, 37);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 24;
            this.button2.Text = "Удалить";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(263, 8);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 23;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(127, 69);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 26;
            // 
            // database2DataSet
            // 
            this.database2DataSet.DataSetName = "Database2DataSet";
            this.database2DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // scladBindingSource
            // 
            this.scladBindingSource.DataMember = "Sclad";
            this.scladBindingSource.DataSource = this.database2DataSet;
            // 
            // scladTableAdapter
            // 
            this.scladTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.LekarstvaTableAdapter = null;
            this.tableAdapterManager.PostavshikTableAdapter = null;
            this.tableAdapterManager.ProdagiTableAdapter = null;
            this.tableAdapterManager.ScladTableAdapter = this.scladTableAdapter;
            this.tableAdapterManager.UpdateOrder = Apteka.Database2DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // scladDataGridView
            // 
            this.scladDataGridView.AutoGenerateColumns = false;
            this.scladDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.scladDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5});
            this.scladDataGridView.DataSource = this.scladBindingSource;
            this.scladDataGridView.Location = new System.Drawing.Point(12, 134);
            this.scladDataGridView.Name = "scladDataGridView";
            this.scladDataGridView.Size = new System.Drawing.Size(784, 312);
            this.scladDataGridView.TabIndex = 27;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Id_sklada";
            this.dataGridViewTextBoxColumn1.HeaderText = "Id_sklada";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Adres";
            this.dataGridViewTextBoxColumn2.HeaderText = "Adres";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Otvetstvennoe_lico";
            this.dataGridViewTextBoxColumn3.HeaderText = "Otvetstvennoe_lico";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Zapasi";
            this.dataGridViewTextBoxColumn4.HeaderText = "Zapasi";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "id_postavshika";
            this.dataGridViewTextBoxColumn5.HeaderText = "id_postavshika";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(127, 97);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(100, 21);
            this.comboBox1.TabIndex = 29;
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(808, 458);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(label1);
            this.Controls.Add(this.scladDataGridView);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(adresLabel);
            this.Controls.Add(this.adresTextBox);
            this.Controls.Add(otvetstvennoe_licoLabel);
            this.Controls.Add(this.otvetstvennoe_licoTextBox);
            this.Controls.Add(zapasiLabel);
            this.Name = "Form5";
            this.Text = "Склад";
            this.Load += new System.EventHandler(this.Form5_Load);
            ((System.ComponentModel.ISupportInitialize)(this.database2DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.scladBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.scladDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox adresTextBox;
        private System.Windows.Forms.TextBox otvetstvennoe_licoTextBox;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private Database2DataSet database2DataSet;
        private System.Windows.Forms.BindingSource scladBindingSource;
        private Database2DataSetTableAdapters.ScladTableAdapter scladTableAdapter;
        private Database2DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridView scladDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}