using StudentEFCore.Models;
using System.Collections.Generic;
using System.Linq;
namespace StudentEFCore
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentContext db = new StudentContext();

            int roll = Convert.ToInt32(textBox1.Text);

            var check = db.Students.Find(roll);
            if (check != null)
            {
                MessageBox.Show("ID Already Exists!");
                return;
            }

            Student student = new Student
            {
                RollNo = roll,
                Name = textBox2.Text
            };

            db.Students.Add(student);
            db.SaveChanges();

            MessageBox.Show("Successfully Inserted!");
        }


        private void button2_Click(object sender, EventArgs e)
        {
            StudentContext db = new StudentContext();

            int roll = Convert.ToInt32(textBox1.Text);
            var student = db.Students.Find(roll);

            if (student != null)
            {
                student.Name = textBox2.Text;
                db.SaveChanges();
                MessageBox.Show("Successfully Updated!");
            }
            else
            {
                MessageBox.Show("ID Not Found!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            StudentContext db = new StudentContext();

            int roll = Convert.ToInt32(textBox1.Text);
            var student = db.Students.Find(roll);

            if (student != null)
            {
                db.Students.Remove(student);
                db.SaveChanges();
                MessageBox.Show("Successfully Deleted!");
                textBox1.Clear();
                textBox2.Clear();
            }
            else
            {
                MessageBox.Show("ID Not Found!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            StudentContext db = new StudentContext();

            int roll = Convert.ToInt32(textBox1.Text);
            var student = db.Students.Find(roll);

            if (student != null)
            {
                textBox2.Text = student.Name;
            }
            else
            {
                MessageBox.Show("ID Not Found!");
                textBox2.Clear();
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            StudentContext db = new StudentContext();
            dataGridView1.DataSource = db.Students.ToList();
        }
    }
}
