using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace system
{
    public partial class attendance : UserControl
    {
        SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS02;Initial Catalog=system;Integrated Security=True;TrustServerCertificate=True;");
        SqlDataAdapter da;
        DataSet ds = new DataSet();
        public attendance()
        {
            InitializeComponent();
            attendance_Load(null, null);
            this.Load += new EventHandler(attendance_Load);
        }
        private void attendance_Load(object sender, EventArgs e)
        {
            ds.Clear();
            if (ds.Tables["Table_1"] != null)
            {
                ds.Tables["Table_1"].Clear();
            }
            da = new SqlDataAdapter("SELECT [ID], [Status], [Date]  FROM Table_1", con);
            da.Fill(ds, "Table_1");
            dataGridView1.DataSource = ds.Tables["Table_1"];  
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void button1_Click_1(object sender, EventArgs e)
        {

            DataTable table = ds.Tables["Table_1"];
            if (table == null || da == null) { MessageBox.Show("Table or adapter not initialized."); return; }
            DataRow[] foundRows = table.Select($"id = '{textBox1.Text}'");

            if (foundRows.Length > 0)
            {
                DataRow r = foundRows[0];  
                r["Status"] = textBox2.Text; 
                r["Date"] = textBox3.Text; ; 

                try
                {
                    
                    SqlCommandBuilder cb = new SqlCommandBuilder(da);
                    da.Update(ds, "Table_1");

                    MessageBox.Show("تم تحديث بيانات الحضور لهذا الموظف بنجاح");
                    Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message);
                }
            }
            else
            {
               
                MessageBox.Show("هذا الـ ID غير موجود في قاعدة البيانات، برجاء إضافة الموظف أولاً.");
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            DataTable table = ds.Tables["Table_1"];
            if (table == null || da == null) { MessageBox.Show("Table or adapter not initialized."); return; }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("من فضلك ادخلي الـ ID المراد حذفه");
                return;
            }

            
            DataRow[] foundRows = table.Select($"ID = '{textBox1.Text}'");

            if (foundRows.Length > 0)
            {
                
                DialogResult result = MessageBox.Show("هل أنتِ متأكدة من حذف هذا السجل نهائياً؟ سيتم حذف الـ ID وبيانات الموظف والحضور معاً.", "تأكيد الحذف", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    DataRow r = foundRows[0];
                    r.Delete(); 

                    try
                    {
                        SqlCommandBuilder cb = new SqlCommandBuilder(da);
                        da.Update(ds, "Table_1");
                        table.AcceptChanges(); 
                        MessageBox.Show("تم حذف السجل بالكامل بنجاح");
                        Clear();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("حدث خطأ أثناء الحذف: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("هذا الـ ID غير موجود أصلاً");
            }
        
        }
        private void Clear()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox1.Focus();
        }
    }
    }


    
                  
        

