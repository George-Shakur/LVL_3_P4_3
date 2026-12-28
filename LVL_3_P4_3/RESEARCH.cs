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
    public partial class RESEARCH : Form
    {
        Form1 m_basis;
        Insert m_Research;
        public RESEARCH()
        {
            InitializeComponent();
        }
        private void research_Click(object sender, EventArgs e)
        {
            if (Cheack_IS_NULL_DLL.Cheack.cheack(sershName.Text))
            {
                MessageBox.Show("الاسم فارغ", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                m_Research = new Insert();
                listView1.View = View.Details;
                listView1.Columns.Add("NAME ", 80);
                listView1.Columns.Add("PHONE ", 150);

                listView1.Items.Clear();
                m_Research.researchName(sershName.Text);

                while (m_Research.reader.Read())
                {
                    ListViewItem row = new ListViewItem(m_Research.reader["NAME_"].ToString());
                    row.SubItems.Add(m_Research.reader["PHONE_"].ToString());
                    listView1.Items.Add(row);
                }
                m_Research.reader.Close();
                m_Research.Conne_Plus.CloesConn();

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
