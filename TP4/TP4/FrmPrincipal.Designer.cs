namespace GestionStock
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuClients = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAjouterClient = new System.Windows.Forms.ToolStripMenuItem();
            this.sepClients = new System.Windows.Forms.ToolStripSeparator();
            this.mnuListeClients = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFournisseurs = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAjouterFournisseur = new System.Windows.Forms.ToolStripMenuItem();
            this.sepFournisseurs = new System.Windows.Forms.ToolStripSeparator();
            this.mnuListeFournisseurs = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProduits = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAjouterProduit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuListeProduits = new System.Windows.Forms.ToolStripMenuItem();
            this.sepProduits = new System.Windows.Forms.ToolStripSeparator();
            this.mnuRechercherProduit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFactures = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCreerFacture = new System.Windows.Forms.ToolStripMenuItem();
            this.sepFactures = new System.Windows.Forms.ToolStripSeparator();
            this.mnuAfficherFacture = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuListeFactures = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAide = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuClients,
            this.mnuFournisseurs,
            this.mnuProduits,
            this.mnuFactures,
            this.mnuAide});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(900, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuClients
            // 
            this.mnuClients.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAjouterClient,
            this.sepClients,
            this.mnuListeClients});
            this.mnuClients.Name = "mnuClients";
            this.mnuClients.Text = "Clients";
            // 
            // mnuAjouterClient
            // 
            this.mnuAjouterClient.Name = "mnuAjouterClient";
            this.mnuAjouterClient.Text = "Ajouter un Client";
            // 
            // sepClients
            // 
            this.sepClients.Name = "sepClients";
            // 
            // mnuListeClients
            // 
            this.mnuListeClients.Name = "mnuListeClients";
            this.mnuListeClients.Text = "Liste des Clients";
            // 
            // mnuFournisseurs
            // 
            this.mnuFournisseurs.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAjouterFournisseur,
            this.sepFournisseurs,
            this.mnuListeFournisseurs});
            this.mnuFournisseurs.Name = "mnuFournisseurs";
            this.mnuFournisseurs.Text = "Fournisseurs";
            // 
            // mnuAjouterFournisseur
            // 
            this.mnuAjouterFournisseur.Name = "mnuAjouterFournisseur";
            this.mnuAjouterFournisseur.Text = "Ajouter un Fournisseur";
            this.mnuAjouterFournisseur.Click += new System.EventHandler(this.mnuAjouterFournisseur_Click);
            // 
            // sepFournisseurs
            // 
            this.sepFournisseurs.Name = "sepFournisseurs";
            // 
            // mnuListeFournisseurs
            // 
            this.mnuListeFournisseurs.Name = "mnuListeFournisseurs";
            this.mnuListeFournisseurs.Text = "Liste des Fournisseurs";
            this.mnuListeFournisseurs.Click += new System.EventHandler(this.mnuListeFournisseurs_Click);
            // 
            // mnuProduits
            // 
            this.mnuProduits.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAjouterProduit,
            this.mnuListeProduits,
            this.sepProduits,
            this.mnuRechercherProduit});
            this.mnuProduits.Name = "mnuProduits";
            this.mnuProduits.Text = "Produits";
            // 
            // mnuAjouterProduit
            // 
            this.mnuAjouterProduit.Name = "mnuAjouterProduit";
            this.mnuAjouterProduit.Text = "Ajouter un Produit";
            // 
            // mnuListeProduits
            // 
            this.mnuListeProduits.Name = "mnuListeProduits";
            this.mnuListeProduits.Text = "Liste des Produits";
            // 
            // sepProduits
            // 
            this.sepProduits.Name = "sepProduits";
            // 
            // mnuRechercherProduit
            // 
            this.mnuRechercherProduit.Name = "mnuRechercherProduit";
            this.mnuRechercherProduit.Text = "Rechercher un Produit";
            // 
            // mnuFactures
            // 
            this.mnuFactures.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCreerFacture,
            this.sepFactures,
            this.mnuAfficherFacture,
            this.mnuListeFactures});
            this.mnuFactures.Name = "mnuFactures";
            this.mnuFactures.Text = "Factures";
            // 
            // mnuCreerFacture
            // 
            this.mnuCreerFacture.Name = "mnuCreerFacture";
            this.mnuCreerFacture.Text = "Créer une Facture";
            // 
            // sepFactures
            // 
            this.sepFactures.Name = "sepFactures";
            // 
            // mnuAfficherFacture
            // 
            this.mnuAfficherFacture.Name = "mnuAfficherFacture";
            this.mnuAfficherFacture.Text = "Afficher Facture";
            // 
            // mnuListeFactures
            // 
            this.mnuListeFactures.Name = "mnuListeFactures";
            this.mnuListeFactures.Text = "Liste des Factures";
            // 
            // mnuAide
            // 
            this.mnuAide.Name = "mnuAide";
            this.mnuAide.Text = "?";
            this.mnuAide.Click += new System.EventHandler(this.mnuAide_Click);
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmPrincipal";
            this.Text = "Gestion du Stock";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuClients;
        private System.Windows.Forms.ToolStripMenuItem mnuAjouterClient;
        private System.Windows.Forms.ToolStripSeparator sepClients;
        private System.Windows.Forms.ToolStripMenuItem mnuListeClients;
        private System.Windows.Forms.ToolStripMenuItem mnuFournisseurs;
        private System.Windows.Forms.ToolStripMenuItem mnuAjouterFournisseur;
        private System.Windows.Forms.ToolStripSeparator sepFournisseurs;
        private System.Windows.Forms.ToolStripMenuItem mnuListeFournisseurs;
        private System.Windows.Forms.ToolStripMenuItem mnuProduits;
        private System.Windows.Forms.ToolStripMenuItem mnuAjouterProduit;
        private System.Windows.Forms.ToolStripMenuItem mnuListeProduits;
        private System.Windows.Forms.ToolStripSeparator sepProduits;
        private System.Windows.Forms.ToolStripMenuItem mnuRechercherProduit;
        private System.Windows.Forms.ToolStripMenuItem mnuFactures;
        private System.Windows.Forms.ToolStripMenuItem mnuCreerFacture;
        private System.Windows.Forms.ToolStripSeparator sepFactures;
        private System.Windows.Forms.ToolStripMenuItem mnuAfficherFacture;
        private System.Windows.Forms.ToolStripMenuItem mnuListeFactures;
        private System.Windows.Forms.ToolStripMenuItem mnuAide;
    }
}