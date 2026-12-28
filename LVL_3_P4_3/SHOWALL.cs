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
    public partial class SHOWALL : Form
    {
        Form1 m_basis;
        Insert m_showall;
        public SHOWALL()
        {
            InitializeComponent();
        }
        private void research_Click(object sender, EventArgs e)
        {
            m_showall = new Insert();
            listView1.View = View.Details;
            listView1.Columns.Add("NAME ", 80);
            listView1.Columns.Add("PHONE ", 150);

            listView1.Items.Clear();
            m_showall.showallName();

            while (m_showall.readershowall.Read())
            {
                ListViewItem row = new ListViewItem(m_showall.readershowall["NAME_"].ToString());
                row.SubItems.Add(m_showall.readershowall["PHONE_"].ToString());
                listView1.Items.Add(row);
            }
            m_showall.readershowall.Close();
            m_showall.Conne_Plus.CloesConn();
        }
        private void BACK_Click(object sender, EventArgs e)
        {
            m_basis = new Form1();
            m_basis.Show();
            this.Close();
        }
    }
}
