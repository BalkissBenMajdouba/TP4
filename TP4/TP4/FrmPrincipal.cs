using System;
using System.Windows.Forms;

namespace GestionStock
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void mnuAjouterFournisseur_Click(object sender, EventArgs e)
        {
            FrmFournisseur f = new FrmFournisseur();
            f.MdiParent = this;
            f.Show();
        }

        private void mnuListeFournisseurs_Click(object sender, EventArgs e)
        {
            FrmListeFournisseurs f = new FrmListeFournisseurs();
            f.MdiParent = this;
            f.Show();
        }

        private void mnuAide_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Gestion du Stock - TP 4 : Accès aux données", "À propos");
        }
    }
}