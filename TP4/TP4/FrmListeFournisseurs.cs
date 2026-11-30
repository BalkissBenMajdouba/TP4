using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GestionStock
{
    public partial class FrmListeFournisseurs : Form
    {
        SqlConnection cnx;
        SqlCommand cmd;
        SqlDataAdapter adap;
        SqlCommandBuilder cb;
        DataSet dset;

        public FrmListeFournisseurs()
        {
            InitializeComponent();
        }

        private void FrmListeFournisseurs_Load(object sender, EventArgs e)
        {
            try
            {
                cnx = new SqlConnection();
                cnx.ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BDStock;Integrated Security=True;Encrypt=False";
                cnx.Open();

                cmd = new SqlCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from Fournisseur";
                cmd.Connection = cnx;

                adap = new SqlDataAdapter(cmd);
                cb = new SqlCommandBuilder(adap);

                dset = new DataSet();
                adap.Fill(dset, "Fournisseur");

                dataGridView1.DataSource = dset.Tables["Fournisseur"];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow) return;

                if (MessageBox.Show("Voulez vous vraiment supprimer ce fournisseur?",
                    "Confirmer suppression", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    int i = dataGridView1.CurrentRow.Index;
                    dset.Tables["Fournisseur"].Rows[i].Delete();
                    cb = new SqlCommandBuilder(adap);
                    adap.Update(dset, "Fournisseur");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Voulez vous enregistrer les modifications?",
                    "Confirmer modification", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dataGridView1.EndEdit();
                    cb = new SqlCommandBuilder(adap);
                    adap.Update(dset, "Fournisseur");
                    MessageBox.Show("Modifications enregistrées");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}