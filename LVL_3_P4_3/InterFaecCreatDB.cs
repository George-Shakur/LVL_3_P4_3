using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using Cheack_IS_NULL_DLL;

namespace LVL_3_P4_3.CREATE_SQL
{
    public partial class InterFaecCreatDB : Form
    {
        Form1 m_basis;
        public InterFaecCreatDB()
        {
            InitializeComponent();
        }
        private void Create_Databaes_Click(object sender, EventArgs e)
        {
            if (Cheack_IS_NULL_DLL.Cheack.cheack(sv_name.Text) || Cheack_IS_NULL_DLL.Cheack.cheack(db_.Text))
            {
                MessageBox.Show("اسم الخادم أو قاعدة البيانات فارغ!!", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                int create_stat = CREATE_DATABASE.Create_New_DataBase(sv_name.Text, db_.Text);
                if (create_stat == 0)
                {
                    MessageBox.Show("القاعدة موجودة مسبقاً", "^_^", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (create_stat == 1)
                {
                    MessageBox.Show("خطأ في أسم السيرفر ", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (create_stat == 2)
                {
                    MessageBox.Show("تم أنشاء القاعدة بنجاح", "^_^", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private void BACK_Click(object sender, EventArgs e)
        {
            m_basis = new Form1();
            m_basis.Show();
            this.Close();
        }
    }
}

