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
    public partial class EDAIT : Form
    {

        Form1 m_basis;
        Insert m_Edait;
        public EDAIT()
        {
            InitializeComponent();
        }
        private void add_Click(object sender, EventArgs e)
        {
            m_Edait = new Insert();
            if (Cheack_IS_NULL_DLL.Cheack.cheack(OldName.Text) || Cheack_IS_NULL_DLL.Cheack.cheack(OldPHONE.Text)
                || Cheack_IS_NULL_DLL.Cheack.cheack(NewName.Text) || Cheack_IS_NULL_DLL.Cheack.cheack(NewPHone.Text))
            {
                MessageBox.Show("الاسم أو الرقم فارغ", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (m_Edait.EdaitName(OldName.Text, OldPHONE.Text , NewName.Text , NewPHone.Text))
                {
                    MessageBox.Show("تم تعديل", "^_^", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    OldName.Text = null;
                    OldPHONE.Text = null;
                    NewName.Text = null;
                    NewPHone.Text = null;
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
