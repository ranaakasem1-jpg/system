using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace system
{
    public partial class employee_information : UserControl

    {
        SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS02;Initial Catalog=system;Integrated Security=True;TrustServerCertificate=True;");
        SqlDataAdapter da;
        DataSet ds = new DataSet();
        
        public employee_information()
        {
            InitializeComponent();
            employee_information_Load(null, null);
            this.Load += new EventHandler(employee_information_Load);

        }
        private void employee_information_Load(object sender, EventArgs e)
        {
            ds.Clear();
            da = new SqlDataAdapter("SELECT ID, [Name], [Job Title], [Base Salary], [Allowances], [Deduction], [Net Salary], [Weekly Evaluation], [Monthly Evaluation] FROM Table_1", con);
            da.Fill(ds, "Table_1");
            dataGridView1.DataSource = ds.Tables["Table_1"];

        }
        private void button1_Click(object sender, EventArgs e)
        {

            DataTable table = ds.Tables["Table_1"]; 
            if (table == null || da == null) { MessageBox.Show("Table or adapter not initialized."); return; }
            DataRow[] foundRows = table.Select($"id = '{textBox1.Text}'");
            if (foundRows.Length == 0) 
            {
                DataRow r = table.NewRow();
                r["ID"] = textBox1.Text;
                r["Name"] = textBox2.Text; 
                r["Job Title"] = textBox3.Text;
                r["Base Salary"] = textBox4.Text;
                r["Allowances"] = textBox5.Text;
                r["Deduction"] = textBox6.Text;
                r["Net Salary"] = textBox7.Text;
                r["Weekly Evaluation"] = textBox8.Text;
                r["Monthly Evaluation"] = textBox9.Text;
                table.Rows.Add(r);
                SqlCommandBuilder cb = new SqlCommandBuilder(da); 
                da.Update(ds, "Table_1"); 
                Clear(); 
            }

            else 
            {
                MessageBox.Show("Record with the same ID already exists."); 
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {

            DataTable table = ds.Tables["Table_1"];
            if (table == null || da == null) { MessageBox.Show("Table or adapter not initialized."); return; }

            DataRow[] foundRows = table.Select($"id = '{textBox1.Text}'");

            if (foundRows.Length > 0)
            {
                DataRow r = foundRows[0];
                if (!string.IsNullOrWhiteSpace(textBox2.Text)) r["Name"] = textBox2.Text;
                if (!string.IsNullOrWhiteSpace(textBox3.Text)) r["Job Title"] = textBox3.Text;
                if (!string.IsNullOrWhiteSpace(textBox4.Text)) r["Base Salary"] = textBox4.Text;
                if (!string.IsNullOrWhiteSpace(textBox5.Text)) r["Allowances"] = textBox5.Text;
                if (!string.IsNullOrWhiteSpace(textBox6.Text)) r["Deduction"] = textBox6.Text;
                if (!string.IsNullOrWhiteSpace(textBox7.Text)) r["Net Salary"] = textBox7.Text;
                if (!string.IsNullOrWhiteSpace(textBox8.Text)) r["Weekly Evaluation"] = textBox8.Text;
                if (!string.IsNullOrWhiteSpace(textBox9.Text)) r["Monthly Evaluation"] = textBox9.Text;

                try
                {
                    
                    SqlCommandBuilder cb = new SqlCommandBuilder(da);

                   
                    da.Update(ds, "Table_1");

                   
                    table.AcceptChanges();

                    MessageBox.Show("تم التعديل في قاعدة البيانات بنجاح");
                    Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء التحديث: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Record not found.");
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {

            DataTable table = ds.Tables["Table_1"];
            if (table == null || da == null) { MessageBox.Show("Table or adapter not initialized."); return; }

            if (!int.TryParse(textBox1.Text, out int id))
            {
                MessageBox.Show("من فضلك ادخل رقم صحيح في خانة الـ ID");
                return;
            }

            DataRow[] foundRows = table.Select($"ID = '{id}'");

            if (foundRows.Length > 0)
            {
                DataRow r = foundRows[0];

               
                r["Name"] = DBNull.Value;
                r["Job Title"] = DBNull.Value;
                r["Base Salary"] = DBNull.Value;
                r["Allowances"] = DBNull.Value;
                r["Deduction"] = DBNull.Value;
                r["Net Salary"] = DBNull.Value;
                r["Weekly Evaluation"] = DBNull.Value;
                r["Monthly Evaluation"] = DBNull.Value;

               

                try
                {
                    SqlCommandBuilder cb = new SqlCommandBuilder(da);
                    da.Update(ds, "Table_1");
                    table.AcceptChanges();

                    MessageBox.Show("تم مسح بيانات الموظف بنجاح مع الإبقاء على سجل الحضور");
                    Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Record not found.");
            }
        } 
    private void Clear()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox1.Focus();
        }
    }
}


           
     

