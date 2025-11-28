using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace btvn
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            var i1 = new ListViewItem("Ly");
            i1.SubItems.Add("Thi Bong");
            i1.SubItems.Add("23456");
            listViewStudents.Items.Add(i1);

            var i2 = new ListViewItem("Nguyen");
            i2.SubItems.Add("Van Chinh");
            i2.SubItems.Add("4555");
            listViewStudents.Items.Add(i2);

            var i3 = new ListViewItem("Tran");
            i3.SubItems.Add("Chanh Truc");
            i3.SubItems.Add("123456");
            listViewStudents.Items.Add(i3);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var last = txtLastName.Text.Trim();
            var first = txtFirstName.Text.Trim();
            var phone = txtPhone.Text.Trim();
            if (string.IsNullOrEmpty(last) && string.IsNullOrEmpty(first) && string.IsNullOrEmpty(phone))
            {
                return;
            }

            var item = new ListViewItem(last);
            item.SubItems.Add(first);
            item.SubItems.Add(phone);
            listViewStudents.Items.Add(item);


            txtLastName.Clear();
            txtFirstName.Clear();
            txtPhone.Clear();
        }

        private void listViewStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewStudents.SelectedItems.Count == 0)
            {
                return;
            }
            var it = listViewStudents.SelectedItems[0];
            txtLastName.Text = it.Text;
            txtFirstName.Text = it.SubItems.Count > 1 ? it.SubItems[1].Text : string.Empty;
            txtPhone.Text = it.SubItems.Count > 2 ? it.SubItems[2].Text : string.Empty;
        }
    }
}
