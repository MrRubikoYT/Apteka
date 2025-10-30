namespace Apteka
{
    partial class Form6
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
            System.Windows.Forms.Label id_LekarstvaLabel;
            System.Windows.Forms.Label kolichestvoLabel;
            System.Windows.Forms.Label cenaLabel;
            System.Windows.Forms.Label sposob_oplatiLabel;
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.database2DataSet = new Apteka.Database2DataSet();
            this.scladBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.scladTableAdapter = new Apteka.Database2DataSetTableAdapters.ScladTableAdapter();
            this.tableAdapterManager = new Apteka.Database2DataSetTableAdapters.TableAdapterManager();
            this.prodagiTableAdapter = new Apteka.Database2DataSetTableAdapters.ProdagiTableAdapter();
            this.prodagiBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.prodagiDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.id_LekarstvaTextBox = new System.Windows.Forms.TextBox();
            this.kolichestvoTextBox = new System.Windows.Forms.TextBox();
            this.cenaTextBox = new System.Windows.Forms.TextBox();
            this.sposob_oplatiTextBox = new System.Windows.Forms.TextBox();
            id_LekarstvaLabel = new System.Windows.Forms.Label();
            kolichestvoLabel = new System.Windows.Forms.Label();
            cenaLabel = new System.Windows.Forms.Label();
            sposob_oplatiLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.database2DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.scladBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.prodagiBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.prodagiDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // id_LekarstvaLabel
            // 
            id_LekarstvaLabel.AutoSize = true;
            id_LekarstvaLabel.Location = new System.Drawing.Point(12, 30);
            id_LekarstvaLabel.Name = "id_LekarstvaLabel";
            id_LekarstvaLabel.Size = new System.Drawing.Size(79, 13);
            id_LekarstvaLabel.TabIndex = 30;
            id_LekarstvaLabel.Text = "ID Лекарства:";
            // 
            // kolichestvoLabel
            // 
            kolichestvoLabel.AutoSize = true;
            kolichestvoLabel.Location = new System.Drawing.Point(12, 56);
            kolichestvoLabel.Name = "kolichestvoLabel";
            kolichestvoLabel.Size = new System.Drawing.Size(64, 13);
            kolichestvoLabel.TabIndex = 32;
            kolichestvoLabel.Text = "Количесво:";
            // 
            // cenaLabel
            // 
            cenaLabel.AutoSize = true;
            cenaLabel.Location = new System.Drawing.Point(12, 82);
            cenaLabel.Name = "cenaLabel";
            cenaLabel.Size = new System.Drawing.Size(36, 13);
            cenaLabel.TabIndex = 34;
            cenaLabel.Text = "Цена:";
            // 
            // sposob_oplatiLabel
            // 
            sposob_oplatiLabel.AutoSize = true;
            sposob_oplatiLabel.Location = new System.Drawing.Point(12, 108);
            sposob_oplatiLabel.Name = "sposob_oplatiLabel";
            sposob_oplatiLabel.Size = new System.Drawing.Size(87, 13);
            sposob_oplatiLabel.TabIndex = 36;
            sposob_oplatiLabel.Text = "Способ оплаты:";
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(269, 82);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 28;
            this.button3.Text = "Изменить";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(269, 53);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 27;
            this.button2.Text = "Удалить";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(269, 24);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 26;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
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
            this.tableAdapterManager.ProdagiTableAdapter = this.prodagiTableAdapter;
            this.tableAdapterManager.ScladTableAdapter = this.scladTableAdapter;
            this.tableAdapterManager.UpdateOrder = Apteka.Database2DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // prodagiTableAdapter
            // 
            this.prodagiTableAdapter.ClearBeforeFill = true;
            // 
            // prodagiBindingSource
            // 
            this.prodagiBindingSource.DataMember = "Prodagi";
            this.prodagiBindingSource.DataSource = this.database2DataSet;
            // 
            // prodagiDataGridView
            // 
            this.prodagiDataGridView.AutoGenerateColumns = false;
            this.prodagiDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.prodagiDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5});
            this.prodagiDataGridView.DataSource = this.prodagiBindingSource;
            this.prodagiDataGridView.Location = new System.Drawing.Point(12, 147);
            this.prodagiDataGridView.Name = "prodagiDataGridView";
            this.prodagiDataGridView.Size = new System.Drawing.Size(776, 315);
            this.prodagiDataGridView.TabIndex = 28;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Id_prodagi";
            this.dataGridViewTextBoxColumn1.HeaderText = "Id_prodagi";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "id_Lekarstva";
            this.dataGridViewTextBoxColumn2.HeaderText = "id_Lekarstva";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "kolichestvo";
            this.dataGridViewTextBoxColumn3.HeaderText = "kolichestvo";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Cena";
            this.dataGridViewTextBoxColumn4.HeaderText = "Cena";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Sposob_oplati";
            this.dataGridViewTextBoxColumn5.HeaderText = "Sposob_oplati";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // id_LekarstvaTextBox
            // 
            this.id_LekarstvaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.prodagiBindingSource, "id_Lekarstva", true));
            this.id_LekarstvaTextBox.Location = new System.Drawing.Point(107, 27);
            this.id_LekarstvaTextBox.Name = "id_LekarstvaTextBox";
            this.id_LekarstvaTextBox.Size = new System.Drawing.Size(100, 20);
            this.id_LekarstvaTextBox.TabIndex = 31;
            // 
            // kolichestvoTextBox
            // 
            this.kolichestvoTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.prodagiBindingSource, "kolichestvo", true));
            this.kolichestvoTextBox.Location = new System.Drawing.Point(107, 53);
            this.kolichestvoTextBox.Name = "kolichestvoTextBox";
            this.kolichestvoTextBox.Size = new System.Drawing.Size(100, 20);
            this.kolichestvoTextBox.TabIndex = 33;
            // 
            // cenaTextBox
            // 
            this.cenaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.prodagiBindingSource, "Cena", true));
            this.cenaTextBox.Location = new System.Drawing.Point(107, 79);
            this.cenaTextBox.Name = "cenaTextBox";
            this.cenaTextBox.Size = new System.Drawing.Size(100, 20);
            this.cenaTextBox.TabIndex = 35;
            // 
            // sposob_oplatiTextBox
            // 
            this.sposob_oplatiTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.prodagiBindingSource, "Sposob_oplati", true));
            this.sposob_oplatiTextBox.Location = new System.Drawing.Point(107, 105);
            this.sposob_oplatiTextBox.Name = "sposob_oplatiTextBox";
            this.sposob_oplatiTextBox.Size = new System.Drawing.Size(100, 20);
            this.sposob_oplatiTextBox.TabIndex = 37;
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(808, 482);
            this.Controls.Add(id_LekarstvaLabel);
            this.Controls.Add(this.id_LekarstvaTextBox);
            this.Controls.Add(kolichestvoLabel);
            this.Controls.Add(this.kolichestvoTextBox);
            this.Controls.Add(cenaLabel);
            this.Controls.Add(this.cenaTextBox);
            this.Controls.Add(sposob_oplatiLabel);
            this.Controls.Add(this.sposob_oplatiTextBox);
            this.Controls.Add(this.prodagiDataGridView);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "Form6";
            this.Text = "Продажи";
            this.Load += new System.EventHandler(this.Form6_Load);
            ((System.ComponentModel.ISupportInitialize)(this.database2DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.scladBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.prodagiBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.prodagiDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private Database2DataSet database2DataSet;
        private System.Windows.Forms.BindingSource scladBindingSource;
        private Database2DataSetTableAdapters.ScladTableAdapter scladTableAdapter;
        private Database2DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private Database2DataSetTableAdapters.ProdagiTableAdapter prodagiTableAdapter;
        private System.Windows.Forms.BindingSource prodagiBindingSource;
        private System.Windows.Forms.DataGridView prodagiDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.TextBox id_LekarstvaTextBox;
        private System.Windows.Forms.TextBox kolichestvoTextBox;
        private System.Windows.Forms.TextBox cenaTextBox;
        private System.Windows.Forms.TextBox sposob_oplatiTextBox;
    }
}