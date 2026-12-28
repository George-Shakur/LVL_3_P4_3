using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LVL_3_P4_3.CREATE_SQL;

namespace LVL_3_P4_3
{
    public partial class ADD : Form
    {
        Form1 m_basis;
        Insert m_add;
        public ADD()
        {
            InitializeComponent();
        }
        private void add_Click(object sender, EventArgs e)
        {
            m_add = new Insert();
            if (Cheack_IS_NULL_DLL.Cheack.cheack(AddName.Text) || Cheack_IS_NULL_DLL.Cheack.cheack(AddPHONE.Text))
            {
                MessageBox.Show("الاسم أو الرقم فارغ", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (m_add.InsertName(AddName.Text, AddPHONE.Text))
                {
                    MessageBox.Show("تمت أضافة مستخدم جديد", "^_^", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AddName.Text = null;
                    AddPHONE.Text = null;
                }
                else
                {
                    MessageBox.Show("Error!!!", "You Can't ADD", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
