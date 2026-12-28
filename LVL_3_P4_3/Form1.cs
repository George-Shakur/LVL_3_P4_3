using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using LVL_3_P4_3.CREATE_SQL;

namespace LVL_3_P4_3
{
    //taskkill /f /im LVL_3_P4_3.exe
    public partial class Form1 : Form
    {
        InterFaecCreatDB m_Create;
        ADD m_ADD;
        DELETE m_delete;
        EDAIT m_Edait;
        RESEARCH m_Research;
        SHOWALL m_showall;
        public Form1()
        {
            InitializeComponent();
        }
        private void Create_Click(object sender, EventArgs e)
        {
            m_Create = new InterFaecCreatDB();
            m_Create.Show();
            this.Hide();
        }
        private void ADD_Click(object sender, EventArgs e)
        {
            m_ADD = new ADD();
            m_ADD.Show();
            this.Hide();
        }
        private void DELETE_Click(object sender, EventArgs e)
        {
            m_delete = new DELETE();
            m_delete.Show();
            this.Hide();
        }
        private void Edait_Click(object sender, EventArgs e)
        {
            m_Edait = new EDAIT();
            m_Edait.Show();
            this.Hide();
        }
        private void Research_Click(object sender, EventArgs e)
        {
            m_Research = new RESEARCH();
            m_Research.Show();
            this.Hide();
        }
        private void ShowAll_Click(object sender, EventArgs e)
        {
            m_showall = new SHOWALL();
            m_showall.Show();
            this.Hide();
        }
        private void defult_db_se_Click(object sender, EventArgs e)
        {
            CREATE_DATABASE.new_Db = @"Server= .\MXM;Database= LVL_3_P4_3_Telephone_Directory ;User Id= sa ;Password= 123;";
            CREATE_DATABASE.conn = new SqlConnection(CREATE_DATABASE.new_Db);
            MessageBox.Show("تم الاتصال ع سيرفر MXM \n وقاعدة البيانات LVL_3_P4_3_Telephone_Directory ", "Welcome", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
        }
        private void Exit_Click(object sender, EventArgs e)
        {
            DialogResult end = MessageBox.Show("You Want Exit", "Make Suer", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (end == DialogResult.OK)
            {
                Application.Exit();
            }
        }

    }
}
