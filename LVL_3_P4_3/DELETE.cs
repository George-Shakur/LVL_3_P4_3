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
    public partial class DELETE : Form
    {
        Form1 m_basis;
        Insert m_delete;

        public DELETE()
        {
            InitializeComponent();
        }
        private void delete_Click(object sender, EventArgs e)
        {
            if (Cheack_IS_NULL_DLL.Cheack.cheack(deleteName.Text))
            {
                MessageBox.Show("الاسم فارغ", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                m_delete = new Insert();
                if (m_delete.deleteName(deleteName.Text))
                {
                    MessageBox.Show("تمت حذف", "^_^", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    deleteName.Text = null;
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
