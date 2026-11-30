using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace GestionStock
{
    public partial class FrmFournisseur : Form
    {
        SqlConnection cnx;
        SqlCommand cmd;
        SqlDataAdapter adap;
        SqlCommandBuilder cb;
        DataSet dset;
        DataTable tab;
        DataRow dtr;
        int indice;

        public FrmFournisseur()
        {
            InitializeComponent();
        }

        private void AfficherLigne()
        {
            if (tab.Rows.Count == 0)
            {
                ViderChamps();
                return;
            }
            txtCode.Text = tab.Rows[indice][0].ToString();
            txtNom.Text = tab.Rows[indice][1].ToString();
            txtAdr.Text = tab.Rows[indice][2].ToString();
            txtTel.Text = tab.Rows[indice][3].ToString();
            txtFax.Text = tab.Rows[indice][4].ToString();
        }

        private void ViderChamps()
        {
            txtCode.Text = "";
            txtNom.Text = "";
            txtAdr.Text = "";
            txtTel.Text = "";
            txtFax.Text = "";
        }

        private void ChargerDonnees()
        {
            dset = new DataSet();
            adap.Fill(dset, "Fournisseur");
            tab = dset.Tables["Fournisseur"];
        }

        private void FrmFournisseur_Load(object sender, EventArgs e)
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

                ChargerDonnees();
                indice = 0;
                AfficherLigne();
                btnAjout.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            ViderChamps();
            btnAjout.Enabled = true;
            txtCode.Focus();
        }

        private void btnPremier_Click(object sender, EventArgs e)
        {
            if (tab.Rows.Count == 0) return;
            indice = 0;
            AfficherLigne();
        }

        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            if (indice > 0)
            {
                indice--;
                AfficherLigne();
            }
        }

        private void btnSuivant_Click(object sender, EventArgs e)
        {
            if (indice < tab.Rows.Count - 1)
            {
                indice++;
                AfficherLigne();
            }
        }

        private void btnDernier_Click(object sender, EventArgs e)
        {
            if (tab.Rows.Count == 0) return;
            indice = tab.Rows.Count - 1;
            AfficherLigne();
        }

        private void btnAjout_Click(object sender, EventArgs e)
        {
            try
            {
                dtr = tab.NewRow();
                dtr[0] = int.Parse(txtCode.Text);
                dtr[1] = txtNom.Text;
                dtr[2] = txtAdr.Text;
                dtr[3] = txtTel.Text;
                if (txtFax.Text == "")
                    dtr[4] = DBNull.Value;
                else
                    dtr[4] = txtFax.Text;

                tab.Rows.Add(dtr);
                indice = tab.Rows.Count - 1;
                MessageBox.Show("Fournisseur ajouté (cliquez sur Enregistrer pour valider dans la base)");
                btnAjout.Enabled = false;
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
                if (tab.Rows.Count == 0) return;

                if (MessageBox.Show("Voulez vous vraiment supprimer ce fournisseur?",
                    "Confirmer suppression", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    tab.Rows[indice].Delete();
                    adap.Update(dset, "Fournisseur");

                    ChargerDonnees();
                    indice--;
                    if (indice < 0) indice = 0;
                    AfficherLigne();
                    MessageBox.Show("Fournisseur Supprimé");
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
                tab.Rows[indice][0] = int.Parse(txtCode.Text);
                tab.Rows[indice][1] = txtNom.Text;
                tab.Rows[indice][2] = txtAdr.Text;
                tab.Rows[indice][3] = txtTel.Text;
                if (txtFax.Text == "")
                    tab.Rows[indice][4] = DBNull.Value;
                else
                    tab.Rows[indice][4] = txtFax.Text;

                MessageBox.Show("Modification effectuée (cliquez sur Enregistrer pour valider dans la base)");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            try
            {
                cb = new SqlCommandBuilder(adap);
                adap.Update(dset, "Fournisseur");

                ChargerDonnees();
                if (indice > tab.Rows.Count - 1) indice = tab.Rows.Count - 1;
                if (indice < 0) indice = 0;
                AfficherLigne();

                MessageBox.Show("Données enregistrées dans la base");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}