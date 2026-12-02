using Stratego_TT_25_26.Vue;
using Stratego_TT_25_26.Modele;
using Stratego_TT_25_26.Reseau;
using System;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Windows.Forms;

namespace Stratego_TT_25_26
{
    public partial class FenetreAccueil : Form
    {
        //Controles dynamique pour LAN
        private Label lblTitreLocal;
        private Label lblTitreReseau;
        private Label lblMonIP;
        private Label lblStatutReseau;
        private Button btnHeberger;
        private Button btnHebergerSave;
        private TextBox txtIpServeur;
        private Button btnRejoindre;

        public FenetreAccueil()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.AutoScaleMode = AutoScaleMode.Dpi;

            OrganiserAccueilResponsive();
            AjusterPolicesAccueil();
        }

        //Separe en 2 part pour le mode reseau et le mode local, adaptation dynamique a l'écran
        private void OrganiserAccueilResponsive()
        {
            this.SuspendLayout();


            TableLayoutPanel layoutGlobal = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 3
            };
            layoutGlobal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12f));
            layoutGlobal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76f));
            layoutGlobal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12f));

            layoutGlobal.RowStyles.Add(new RowStyle(SizeType.Percent, 22f)); // Titre Stratego
            layoutGlobal.RowStyles.Add(new RowStyle(SizeType.Percent, 68f)); // 2 Cartes centrales
            layoutGlobal.RowStyles.Add(new RowStyle(SizeType.Percent, 10f)); // Statut bas


            label1.AutoSize = false;
            label1.Dock = DockStyle.Fill;
            label1.Text = "STRATEGO";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            layoutGlobal.Controls.Add(label1, 1, 0);


            TableLayoutPanel conteneurCartes = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 1
            };
            conteneurCartes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
            conteneurCartes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 4f)); 
            conteneurCartes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
            conteneurCartes.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // --- CARTE GAUCHE : MODE LOCAL ---
            TableLayoutPanel carteLocal = CreerCarteSombre(4);
            carteLocal.RowStyles.Add(new RowStyle(SizeType.Percent, 18f));
            carteLocal.RowStyles.Add(new RowStyle(SizeType.Percent, 16f));
            carteLocal.RowStyles.Add(new RowStyle(SizeType.Percent, 33f));
            carteLocal.RowStyles.Add(new RowStyle(SizeType.Percent, 33f));

            lblTitreLocal = new Label
            {
                Text = "MODE LOCAL (1 ÉCRAN)",
                ForeColor = Color.Gold,
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            checkBoxManuel.AutoSize = false;
            checkBoxManuel.Dock = DockStyle.Fill;
            checkBoxManuel.TextAlign = ContentAlignment.MiddleCenter;
            checkBoxManuel.CheckAlign = ContentAlignment.MiddleLeft;
            checkBoxManuel.Padding = new Padding(15, 0, 0, 0);

            bNouvellePartie.Dock = DockStyle.Fill;
            bNouvellePartie.Margin = new Padding(15, 8, 15, 8);

            button1.Dock = DockStyle.Fill;
            button1.Margin = new Padding(15, 8, 15, 8);

            carteLocal.Controls.Add(lblTitreLocal, 0, 0);
            carteLocal.Controls.Add(checkBoxManuel, 0, 1);
            carteLocal.Controls.Add(bNouvellePartie, 0, 2);
            carteLocal.Controls.Add(button1, 0, 3);


            TableLayoutPanel carteReseau = CreerCarteSombre(5);
            carteReseau.RowStyles.Add(new RowStyle(SizeType.Percent, 18f));
            carteReseau.RowStyles.Add(new RowStyle(SizeType.Percent, 16f));
            carteReseau.RowStyles.Add(new RowStyle(SizeType.Percent, 22f));
            carteReseau.RowStyles.Add(new RowStyle(SizeType.Percent, 22f));
            carteReseau.RowStyles.Add(new RowStyle(SizeType.Percent, 22f));

            lblTitreReseau = new Label
            {
                Text = "MULTIJOUEUR RÉSEAU (LAN)",
                ForeColor = Color.Gold,
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblMonIP = new Label
            {
                Text = $"Votre IP : {ObtenirAdresseIPLocale()}  |  Port : 5000",
                ForeColor = Color.LightSkyBlue,
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnHeberger = CreerBoutonStyle("Héberger une partie", Color.Maroon);
            btnHeberger.Click += btnHeberger_Click;

            btnHebergerSave = CreerBoutonStyle("Héberger une sauvegarde (.json)", Color.DarkSlateGray);
            btnHebergerSave.Click += btnHebergerSave_Click;


            TableLayoutPanel ligneRejoindre = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(15, 6, 15, 6)
            };
            ligneRejoindre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
            ligneRejoindre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
            ligneRejoindre.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            txtIpServeur = new TextBox
            {
                Dock = DockStyle.Fill,
                Text = "Ip de l'hôte",
                TextAlign = HorizontalAlignment.Center,
                BackColor = Color.FromArgb(30, 30, 38),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 8, 8, 8)
            };

            btnRejoindre = CreerBoutonStyle("Rejoindre", Color.FromArgb(34, 85, 52));
            btnRejoindre.Margin = new Padding(4, 2, 0, 2);
            btnRejoindre.Click += btnRejoindre_Click;

            ligneRejoindre.Controls.Add(txtIpServeur, 0, 0);
            ligneRejoindre.Controls.Add(btnRejoindre, 1, 0);

            carteReseau.Controls.Add(lblTitreReseau, 0, 0);
            carteReseau.Controls.Add(lblMonIP, 0, 1);
            carteReseau.Controls.Add(btnHeberger, 0, 2);
            carteReseau.Controls.Add(btnHebergerSave, 0, 3);
            carteReseau.Controls.Add(ligneRejoindre, 0, 4);

            conteneurCartes.Controls.Add(carteLocal, 0, 0);
            conteneurCartes.Controls.Add(carteReseau, 2, 0);
            layoutGlobal.Controls.Add(conteneurCartes, 1, 1);

            lblStatutReseau = new Label
            {
                Text = "Prêt — Choisissez un mode de jeu",
                ForeColor = Color.LightGray,
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            layoutGlobal.Controls.Add(lblStatutReseau, 1, 2);

            this.Controls.Clear();
            this.Controls.Add(layoutGlobal);

            this.Resize += (s, e) => AjusterPolicesAccueil();
            this.ResumeLayout(true);
        }

        private TableLayoutPanel CreerCarteSombre(int nombreLignes)
        {
            TableLayoutPanel carte = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(185, 16, 16, 22),
                ColumnCount = 1,
                RowCount = nombreLignes,
                Padding = new Padding(12)
            };
            carte.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            return carte;
        }

        private Button CreerBoutonStyle(string texte, Color couleurFond)
        {
            Button btn = new Button
            {
                Text = texte,
                BackColor = couleurFond,
                ForeColor = Color.Gold,
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Fill,
                Margin = new Padding(15, 6, 15, 6),
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderColor = Color.Gold;
            btn.FlatAppearance.BorderSize = 1;
            return btn;
        }

        //adaptation des polices en fonctions du pc cible 
        private void AjusterPolicesAccueil()
        {
            float h = Math.Max(600, this.ClientSize.Height);

            label1.Font = CreerPolice("Blacklisted", "Georgia", Math.Max(28f, h * 0.055f), FontStyle.Bold | FontStyle.Underline);

            Font policeTitreCarte = CreerPolice("Orbitron", "Segoe UI", Math.Max(11f, h * 0.020f), FontStyle.Bold);
            Font policeBouton = CreerPolice("Orbitron", "Segoe UI", Math.Max(10f, h * 0.017f), FontStyle.Bold);
            Font policeSecondaire = CreerPolice("Doctor Glitch", "Segoe UI", Math.Max(9f, h * 0.015f), FontStyle.Regular);

            lblTitreLocal.Font = policeTitreCarte;
            lblTitreReseau.Font = policeTitreCarte;

            bNouvellePartie.Font = policeBouton;
            button1.Font = policeBouton;
            btnHeberger.Font = policeBouton;
            btnHebergerSave.Font = policeBouton;
            btnRejoindre.Font = policeBouton;

            checkBoxManuel.Font = policeSecondaire;
            lblMonIP.Font = new Font("Segoe UI", Math.Max(9.5f, h * 0.015f), FontStyle.Bold);
            txtIpServeur.Font = new Font("Segoe UI", Math.Max(11f, h * 0.019f), FontStyle.Bold);
            lblStatutReseau.Font = new Font("Segoe UI", Math.Max(9f, h * 0.014f), FontStyle.Italic);
        }

        private Font CreerPolice(string nomPrefere, string nomSecours, float taille, FontStyle style)
        {
            bool existe = FontFamily.Families.Any(f => f.Name.Equals(nomPrefere, StringComparison.OrdinalIgnoreCase));
            return new Font(existe ? nomPrefere : nomSecours, taille, style);
        }

        //detecte l'ip de lhôte pour qu'il puisse la communiquer a la cible 
        private string ObtenirAdresseIPLocale()
        {
            try
            {
                var interfacesValides = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up &&
                                 ni.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                                 !ni.Description.ToLower().Contains("virtual") &&
                                 !ni.Description.ToLower().Contains("vmware") &&
                                 !ni.Description.ToLower().Contains("hyper-v") &&
                                 !ni.Name.ToLower().Contains("virtual"));

                // Priorité aux cartes Wi-Fi et Ethernet physiques
                foreach (NetworkInterface ni in interfacesValides.OrderByDescending(
                    n => n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ||
                         n.NetworkInterfaceType == NetworkInterfaceType.Ethernet))
                {
                    foreach (UnicastIPAddressInformation ip in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork &&
                            !ip.Address.ToString().StartsWith("192.168.56."))
                        {
                            return ip.Address.ToString();
                        }
                    }
                }
            }
            catch { }
            return "127.0.0.1";
        }

        // Evenemet local 

        private void bNouvellePartie_Click(object sender, EventArgs e)
        {
            FenetreJeu fenetreJeu = new FenetreJeu("", checkBoxManuel.Checked);
            fenetreJeu.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Fichier de sauvegarde Stratego (*.json)|*.json";
            ofd.Title = "Choisissez une partie à charger";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                FenetreJeu ecranJeu = new FenetreJeu(ofd.FileName);
                ecranJeu.Show();
                this.Hide();
            }
        }

        // evenement reseau 
        private void ActiverBoutonsReseau(bool actif)
        {
            btnHeberger.Enabled = actif;
            btnHebergerSave.Enabled = actif;
            btnRejoindre.Enabled = actif;
            bNouvellePartie.Enabled = actif;
            button1.Enabled = actif;
        }
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (this.Visible)
            {
                ActiverBoutonsReseau(true);
                lblStatutReseau.Text = "Prêt — Choisissez un mode de jeu";
                lblStatutReseau.ForeColor = Color.LightGray;
            }
        }
        private async void btnHeberger_Click(object sender, EventArgs e)
        {
            GestionnaireReseau reseau = new GestionnaireReseau();
            try
            {
                ActiverBoutonsReseau(false);
                lblStatutReseau.Text = $"Serveur démarré — En attente d'un joueur sur {ObtenirAdresseIPLocale()}:5000...";
                lblStatutReseau.ForeColor = Color.Gold;

                await reseau.DemarrerServeurAsync();

                // Le serveur est toujours l'équipe Rouge ; checkBoxManuel permet aussi le placement manuel en LAN
                FenetreJeu ecranJeu = new FenetreJeu("", checkBoxManuel.Checked, reseau, Equipe.Rouge);
                ecranJeu.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                reseau.Fermer();
                ActiverBoutonsReseau(true);
                MessageBox.Show("Erreur serveur : " + ex.Message, "Réseau", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnHebergerSave_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Fichier de sauvegarde Stratego (*.json)|*.json",
                Title = "Choisissez la sauvegarde à héberger en réseau"
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            GestionnaireReseau reseau = new GestionnaireReseau();
            try
            {
                ActiverBoutonsReseau(false);
                lblStatutReseau.Text = $"Sauvegarde prête ({System.IO.Path.GetFileName(ofd.FileName)}) — En attente du client sur {ObtenirAdresseIPLocale()}:5000...";
                lblStatutReseau.ForeColor = Color.Gold;

                await reseau.DemarrerServeurAsync();

                // Charge la sauvegarde côté serveur et l'enverra automatiquement au client
                FenetreJeu ecranJeu = new FenetreJeu(ofd.FileName, false, reseau, Equipe.Rouge);
                ecranJeu.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                reseau.Fermer();
                ActiverBoutonsReseau(true);
                MessageBox.Show("Erreur serveur : " + ex.Message, "Réseau", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void btnRejoindre_Click(object sender, EventArgs e)
        {
            string ip = txtIpServeur.Text.Trim();
            if (string.IsNullOrWhiteSpace(ip))
            {
                MessageBox.Show("Veuillez entrer l'adresse IP du serveur.", "IP manquante", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GestionnaireReseau reseau = new GestionnaireReseau();
            try
            {
                ActiverBoutonsReseau(false);
                lblStatutReseau.Text = $"Connexion à {ip}:5000 en cours...";
                lblStatutReseau.ForeColor = Color.LightSkyBlue;

                await reseau.ConnecterAuServeurAsync(ip);

                // Le client incarne toujours l'équipe Bleue et reçoit l'état initial depuis le serveur
                FenetreJeu ecranJeu = new FenetreJeu("", false, reseau, Equipe.Bleu);
                ecranJeu.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                reseau.Fermer();
                ActiverBoutonsReseau(true);
                lblStatutReseau.Text = "Échec de la connexion.";
                lblStatutReseau.ForeColor = Color.Tomato;
                MessageBox.Show("Impossible de rejoindre le serveur : " + ex.Message, "Erreur réseau", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}