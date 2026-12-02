using Stratego_TT_25_26.Modele;
using Stratego_TT_25_26.Reseau;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Stratego_TT_25_26.Vue
{
    public partial class FenetreJeu : Form
    {
        private Manager jeu;
        private Button[,] boutonsGrille;
        private Point? caseSelectionnee = null;

        
        private GestionnaireReseau _reseau;
        private Equipe _monEquipe;
        private bool EstModeReseau => _reseau != null;

        
        private Panel conteneurPlateau;
        private Label labelScore;
        private Font policeBoutonsGrille = new Font("Segoe UI", 8f, FontStyle.Bold);

        public FenetreJeu(
            string cheminSauvegarde = "",
            bool placementManuel = false,
            GestionnaireReseau reseau = null,
            Equipe monEquipe = Equipe.Aucune)
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.AutoScaleMode = AutoScaleMode.Dpi;

            _reseau = reseau;
            _monEquipe = monEquipe;

            OrganiserInterfaceResponsive();

            jeu = new Manager();
            if (!string.IsNullOrEmpty(cheminSauvegarde) && System.IO.File.Exists(cheminSauvegarde))
            {
                jeu.ChargerPartie(cheminSauvegarde);
            }
            else if (placementManuel)
            {
                jeu.InitialiserPartieManuelle();
            }
            else
            {
                jeu.InitialiserPartieAleatoire();
            }

            boutonsGrille = new Button[Plateau.TAILLE, Plateau.TAILLE];
            GenererBoutons();
            AjusterGrilleCarree();

            if (EstModeReseau)
            {
                panelTransition.Visible = false;
                // sauvegarde coté serveur uniquement
                btnSauvegarder.Visible = (_monEquipe == Equipe.Rouge);

                _reseau.EtatRecu += OnEtatRecuDuReseau;
                _reseau.AdversaireDeconnecte += OnAdversaireDeconnecte;

                if (_reseau.EstServeur)
                {
                    // envoi de l'état initial (nouvelle partie ou sauvegarde .json) au client
                    _ = _reseau.EnvoyerEtatAsync(jeu.ExporterVersJson());
                }
                else
                {
                    
                    _reseau.NotifierPret();
                }
            }

            MajAffichage();
            MajInventaire();
        }

        private void OrganiserInterfaceResponsive()
        {
            this.SuspendLayout();

            TableLayoutPanel layoutPrincipal = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 3,
                Padding = new Padding(10)
            };

            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24f));
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));

            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 10f));  
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 79f));  
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 11f));  


            TableLayoutPanel bandeauHaut = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0)
            };
            bandeauHaut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            bandeauHaut.RowStyles.Add(new RowStyle(SizeType.Percent, 62f));
            bandeauHaut.RowStyles.Add(new RowStyle(SizeType.Percent, 38f));

            labelTour.Dock = DockStyle.Fill;
            labelTour.TextAlign = ContentAlignment.MiddleCenter;
            labelTour.Margin = new Padding(0);

            labelScore = new Label
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ForeColor = Color.Gold,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0)
            };

            bandeauHaut.Controls.Add(labelTour, 0, 0);
            bandeauHaut.Controls.Add(labelScore, 0, 1);
            layoutPrincipal.Controls.Add(bandeauHaut, 1, 0);


            label1.AutoSize = false;
            label1.Dock = DockStyle.Fill;
            label1.TextAlign = ContentAlignment.TopLeft;
            label1.Margin = new Padding(5, 10, 10, 10);
            layoutPrincipal.Controls.Add(label1, 0, 1);


            conteneurPlateau = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = new Padding(5)
            };
            tableLayoutPanel1.Anchor = AnchorStyles.None;
            conteneurPlateau.Controls.Add(tableLayoutPanel1);
            conteneurPlateau.Resize += (s, e) => AjusterGrilleCarree();
            layoutPrincipal.Controls.Add(conteneurPlateau, 1, 1);


            listBoxPieces.Dock = DockStyle.Fill;
            listBoxPieces.Margin = new Padding(10, 10, 5, 10);
            layoutPrincipal.Controls.Add(listBoxPieces, 2, 1);


            TableLayoutPanel barreBas = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(20, 5, 20, 5)
            };
            barreBas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            barreBas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            barreBas.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            btnRecommencer.Dock = DockStyle.Fill;
            btnRecommencer.Margin = new Padding(10, 5, 10, 5);
            btnSauvegarder.Dock = DockStyle.Fill;
            btnSauvegarder.Margin = new Padding(10, 5, 10, 5);

            barreBas.Controls.Add(btnRecommencer, 0, 0);
            barreBas.Controls.Add(btnSauvegarder, 1, 0);
            layoutPrincipal.Controls.Add(barreBas, 1, 2);

            // Pass & Play local 
            TableLayoutPanel layoutTransition = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 4
            };
            layoutTransition.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            layoutTransition.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));
            layoutTransition.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));

            layoutTransition.RowStyles.Add(new RowStyle(SizeType.Percent, 20f));
            layoutTransition.RowStyles.Add(new RowStyle(SizeType.Percent, 35f));
            layoutTransition.RowStyles.Add(new RowStyle(SizeType.Percent, 15f));
            layoutTransition.RowStyles.Add(new RowStyle(SizeType.Percent, 30f));

            labelTransition.Dock = DockStyle.Fill;
            labelTransition.TextAlign = ContentAlignment.MiddleCenter;
            boutonPret.Dock = DockStyle.Fill;

            panelTransition.Controls.Clear();
            layoutTransition.Controls.Add(labelTransition, 1, 1);
            layoutTransition.Controls.Add(boutonPret, 1, 2);
            panelTransition.Controls.Add(layoutTransition);

            this.Controls.Add(layoutPrincipal);
            panelTransition.BringToFront();

            this.Resize += (s, e) => AjusterPolicesInterface();
            this.ResumeLayout(true);
        }

        private void AjusterGrilleCarree()
        {
            if (conteneurPlateau == null || tableLayoutPanel1 == null) return;

            int cote = Math.Min(conteneurPlateau.ClientSize.Width, conteneurPlateau.ClientSize.Height) - 12;
            if (cote < 80) return;

            tableLayoutPanel1.Size = new Size(cote, cote);
            tableLayoutPanel1.Location = new Point(
                (conteneurPlateau.ClientSize.Width - cote) / 2,
                (conteneurPlateau.ClientSize.Height - cote) / 2
            );

            float taillePoliceCase = Math.Max(6.5f, (cote / (float)Plateau.TAILLE) * 0.13f);
            policeBoutonsGrille = new Font("Segoe UI", taillePoliceCase, FontStyle.Bold);

            if (boutonsGrille != null)
            {
                for (int y = 0; y < Plateau.TAILLE; y++)
                {
                    for (int x = 0; x < Plateau.TAILLE; x++)
                    {
                        if (boutonsGrille[x, y] != null)
                            boutonsGrille[x, y].Font = policeBoutonsGrille;
                    }
                }
            }
        }

        private void AjusterPolicesInterface()
        {
            float h = Math.Max(600, this.ClientSize.Height);
            labelTour.Font = new Font("Segoe UI", Math.Max(11f, h * 0.020f), FontStyle.Bold);
            if (labelScore != null)
                labelScore.Font = new Font("Segoe UI", Math.Max(9f, h * 0.015f), FontStyle.Bold);
            label1.Font = new Font("Segoe UI", Math.Max(8f, h * 0.013f), FontStyle.Regular);
            btnRecommencer.Font = new Font("Segoe UI", Math.Max(9f, h * 0.015f), FontStyle.Bold);
            btnSauvegarder.Font = new Font("Segoe UI", Math.Max(9f, h * 0.015f), FontStyle.Bold);
            listBoxPieces.Font = new Font("Segoe UI", Math.Max(9f, h * 0.015f), FontStyle.Regular);
            labelTransition.Font = new Font("Segoe UI", Math.Max(16f, h * 0.03f), FontStyle.Bold);
            boutonPret.Font = new Font("Segoe UI", Math.Max(12f, h * 0.022f), FontStyle.Bold);
        }


        private void OnEtatRecuDuReseau(string jsonEtat)
        {
            if (this.IsDisposed) return;

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<string>(OnEtatRecuDuReseau), jsonEtat);
                return;
            }

            jeu.ImporterDepuisJson(jsonEtat);
            caseSelectionnee = null;
            MajAffichage();
            MajInventaire();

            if (!string.IsNullOrEmpty(jeu.DernierRapportCombatRecu))
            {
                MessageBox.Show(jeu.DernierRapportCombatRecu, "Rapport de combat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (jeu.EtatActuel == EtatJeu.Termine)
            {
                MessageBox.Show($"Fin de la partie ! L'équipe {jeu.Vainqueur} a gagné !", "Victoire", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RetourAccueilPropre();
            }
        }

        private void OnAdversaireDeconnecte()
        {
            if (this.IsDisposed) return;

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(OnAdversaireDeconnecte));
                return;
            }

            MessageBox.Show("L'adversaire s'est déconnecté de la partie.", "Connexion perdue", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            RetourAccueilPropre();
        }

        private async void BoutonGrille_Click(object sender, EventArgs e)
        {
            //toute action est bloquée si on est en mode réseau et que ce n'est pas notre tour
            if (EstModeReseau && jeu.JoueurCourant != _monEquipe)
            {
                return;
            }

            Button btnClick = sender as Button;
            Point coordonnes = (Point)btnClick.Tag;
            int xClick = coordonnes.X;
            int yClick = coordonnes.Y;

            
            if (jeu.EtatActuel == EtatJeu.Placement)
            {
                if (listBoxPieces.SelectedIndex != -1)
                {
                    Grade gradeChoisi = (Grade)listBoxPieces.SelectedItem;
                    Piece pieceAPlacer = null;
                    foreach (Piece p in jeu.PiecesEnAttente)
                    {
                        if (p.GradePiece == gradeChoisi)
                        {
                            pieceAPlacer = p;
                            break;
                        }
                    }

                    Equipe ancienJoueur = jeu.JoueurCourant;
                    bool placementReussi = jeu.PlacerPieceManuelle(xClick, yClick, pieceAPlacer);

                    if (placementReussi)
                    {
                        MajAffichage();
                        MajInventaire();

                        if (EstModeReseau)
                        {
                            await _reseau.EnvoyerEtatAsync(jeu.ExporterVersJson());
                        }
                        else
                        {
                            if (ancienJoueur == Equipe.Rouge && jeu.JoueurCourant == Equipe.Bleu)
                            {
                                labelTransition.Text = "Placement terminé pour ROUGE !\nAu tour du joueur BLEU de placer ses pièces.";
                                labelTransition.ForeColor = Color.CornflowerBlue;
                                panelTransition.Visible = true;
                                panelTransition.BringToFront();
                            }
                            else if (ancienJoueur == Equipe.Bleu && jeu.EtatActuel == EtatJeu.EnJeu)
                            {
                                labelTransition.Text = "La phase de préparation est terminée !\nLa partie commence, c'est au joueur ROUGE.";
                                labelTransition.ForeColor = Color.Tomato;
                                panelTransition.Visible = true;
                                panelTransition.BringToFront();
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Placement impossible !\nRappel : Lignes 0-1 pour l'équipe Rouge, Lignes 6-7 pour l'équipe Bleue.\nLa case doit également être vide.", "Mouvement invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Veuillez d'abord sélectionner une pièce dans la liste à droite avant de cliquer sur la grille !", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            
            if (caseSelectionnee == null)
            {
                Piece piece = jeu.LePlateau.ObtenirPiece(xClick, yClick);
                if (piece != null && piece.EquipePiece == jeu.JoueurCourant && piece.PeutBouger())
                {
                    caseSelectionnee = coordonnes;
                    MajAffichage();

                    btnClick.FlatAppearance.BorderSize = 4;
                    btnClick.FlatAppearance.BorderColor = Color.Yellow;
                }
            }
            else
            {
                int xDepart = caseSelectionnee.Value.X;
                int yDepart = caseSelectionnee.Value.Y;

                if (xDepart == xClick && yDepart == yClick)
                {
                    caseSelectionnee = null;
                    MajAffichage();
                    return;
                }

                Piece attaquant = jeu.LePlateau.ObtenirPiece(xDepart, yDepart);
                Piece cible = jeu.LePlateau.ObtenirPiece(xClick, yClick);

                bool combat = (cible != null && cible.EquipePiece != attaquant.EquipePiece);
                string nomAttaquant = attaquant.GradePiece.ToString();
                string nomCible = combat ? cible.GradePiece.ToString() : "";

                bool deplacementReussi = jeu.DeplacerPiece(xDepart, yDepart, xClick, yClick);

                caseSelectionnee = null;
                MajAffichage();

                if (deplacementReussi)
                {
                    string rapportAttaquant = "";
                    string rapportDefenseur = "";

                    if (combat)
                    {
                        Piece gagnant = jeu.LePlateau.ObtenirPiece(xClick, yClick);
                        rapportAttaquant = $"Votre {nomAttaquant} a attaqué un(e) {nomCible} adverse !\n\n";
                        rapportDefenseur = $"L'adversaire a attaqué votre {nomCible} avec son {nomAttaquant} !\n\n";

                        if (gagnant == null)
                        {
                            rapportAttaquant += "Les deux pièces sont de force égale et se sont éliminées mutuellement.";
                            rapportDefenseur += "Les deux pièces sont de force égale et se sont éliminées mutuellement.";
                        }
                        else if (gagnant.EquipePiece == attaquant.EquipePiece)
                        {
                            rapportAttaquant += $"Votre {nomAttaquant} a gagné le combat et a pris la place du {nomCible} !";
                            rapportDefenseur += $"Votre {nomCible} a perdu le combat et a été retiré du plateau.";
                        }
                        else
                        {
                            rapportAttaquant += $"Votre {nomAttaquant} a perdu le combat contre le {nomCible} adverse et a été retiré du plateau.";
                            rapportDefenseur += $"Votre {nomCible} a repoussé l'attaque et éliminé le {nomAttaquant} adverse !";
                        }
                    }

                    if (EstModeReseau)
                    {
                        
                        await _reseau.EnvoyerEtatAsync(jeu.ExporterVersJson(indente: false, rapportCombat: rapportDefenseur));
                    }

                    if (combat)
                    {
                        MessageBox.Show(rapportAttaquant, "Rapport de combat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    if (jeu.EtatActuel == EtatJeu.Termine)
                    {
                        MessageBox.Show($"Fin de la partie ! L'équipe {jeu.Vainqueur} a gagné !", "Victoire", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RetourAccueilPropre();
                        return;
                    }

                    if (!EstModeReseau)
                    {
                        if (jeu.JoueurCourant == Equipe.Rouge)
                        {
                            labelTransition.Text = "C'est au tour du joueur ROUGE !";
                            labelTransition.ForeColor = Color.Tomato;
                        }
                        else
                        {
                            labelTransition.Text = "C'est au tour du joueur BLEU !";
                            labelTransition.ForeColor = Color.CornflowerBlue;
                        }

                        panelTransition.Visible = true;
                        panelTransition.BringToFront();
                    }
                }
            }
        }

        private void GenererBoutons()
        {
            tableLayoutPanel1.Controls.Clear();
            tableLayoutPanel1.ColumnStyles.Clear();
            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.ColumnCount = Plateau.TAILLE;
            tableLayoutPanel1.RowCount = Plateau.TAILLE;
            for (int i = 0; i < Plateau.TAILLE; i++)
            {
                tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / Plateau.TAILLE));
                tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / Plateau.TAILLE));
            }

            for (int y = 0; y < Plateau.TAILLE; y++)
            {
                for (int x = 0; x < Plateau.TAILLE; x++)
                {
                    Button btn = new Button
                    {
                        Dock = DockStyle.Fill,
                        Margin = new Padding(1),
                        FlatStyle = FlatStyle.Flat,
                        Font = policeBoutonsGrille,
                        Tag = new Point(x, y)
                    };
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Click += BoutonGrille_Click;

                    boutonsGrille[x, y] = btn;
                    tableLayoutPanel1.Controls.Add(btn, x, y);
                }
            }
        }

        private void MajAffichage()
        {
            // maj du bandeua de tour 
            if (EstModeReseau)
            {
                bool estMonTour = (jeu.JoueurCourant == _monEquipe);
                string nomMonEquipe = (_monEquipe == Equipe.Rouge) ? "ROUGE" : "BLEU";
                labelTour.Text = estMonTour
                    ? $"À VOUS DE JOUER ({nomMonEquipe})"
                    : $"TOUR DE L'ADVERSAIRE — En attente...";
                labelTour.ForeColor = (jeu.JoueurCourant == Equipe.Rouge) ? Color.Tomato : Color.CornflowerBlue;
            }
            else
            {
                if (jeu.JoueurCourant == Equipe.Rouge)
                {
                    labelTour.Text = "Tour du joueur : ROUGE";
                    labelTour.ForeColor = Color.Tomato;
                }
                else
                {
                    labelTour.Text = "Tour du joueur : BLEU";
                    labelTour.ForeColor = Color.CornflowerBlue;
                }
            }

            // maj du score 
            if (labelScore != null)
            {
                int capturesRouge = jeu.ObtenirPiecesCapturees(Equipe.Rouge);
                int capturesBleu = jeu.ObtenirPiecesCapturees(Equipe.Bleu);
                labelScore.Text = $"Score (pièces capturées) — Rouge : {capturesRouge}/16   |   Bleu : {capturesBleu}/16";
            }

            //cache le jeu adversaire si on est en mode reseau et que ce n'est pas notre tour
            Equipe equipeVisible = EstModeReseau ? _monEquipe : jeu.JoueurCourant;

            for (int y = 0; y < Plateau.TAILLE; y++)
            {
                for (int x = 0; x < Plateau.TAILLE; x++)
                {
                    Piece p = jeu.LePlateau.ObtenirPiece(x, y);
                    Button button = boutonsGrille[x, y];
                    button.FlatAppearance.BorderSize = 0;

                    if (p == null)
                    {
                        button.BackColor = Color.FromArgb(60, 60, 60);
                        button.Text = "";
                        button.BackgroundImage = null;
                    }
                    else
                    {
                        button.BackgroundImageLayout = ImageLayout.Zoom;
                        button.Font = policeBoutonsGrille;
                        button.ForeColor = Color.White;

                        if (p.EquipePiece == equipeVisible || p.EstDecouverte)
                        {
                            button.BackColor = (p.EquipePiece == Equipe.Rouge)
                                ? ColorTranslator.FromHtml("#D0021B")
                                : ColorTranslator.FromHtml("#4A90E2");

                            if (p.GradePiece == Grade.Bombe)
                            {
                                button.Text = "";
                                button.BackgroundImage = (p.EquipePiece == Equipe.Rouge)
                                    ? Properties.Resources.bombe_rouge
                                    : Properties.Resources.bombe_bleue;
                            }
                            else if (p.GradePiece == Grade.Drapeau)
                            {
                                button.Text = "";
                                button.BackgroundImage = (p.EquipePiece == Equipe.Rouge)
                                    ? Properties.Resources.drapeau_rouge
                                    : Properties.Resources.drapeau_bleu;
                            }
                            else
                            {
                                button.Text = p.GradePiece.ToString();
                                button.BackgroundImage = null;
                            }
                        }
                        else
                        {
                            button.Text = "";
                            button.BackgroundImage = (p.EquipePiece == Equipe.Rouge)
                                ? Properties.Resources.dos_rouge
                                : Properties.Resources.dos_bleu;
                        }
                    }
                }
            }
        }

        private void MajInventaire()
        {
            listBoxPieces.Items.Clear();

            bool afficherInventaire = (jeu.EtatActuel == EtatJeu.Placement) &&
                                      (!EstModeReseau || jeu.JoueurCourant == _monEquipe);

            if (afficherInventaire)
            {
                listBoxPieces.Visible = true;
                foreach (Piece p in jeu.PiecesEnAttente)
                {
                    listBoxPieces.Items.Add(p.GradePiece);
                }
            }
            else
            {
                listBoxPieces.Visible = false;
            }
        }

        private void boutonPret_Click(object sender, EventArgs e)
        {
            panelTransition.Visible = false;
        }

        private void RetourAccueilPropre()
        {
            _reseau?.Fermer();
            Form accueil = Application.OpenForms["FenetreAccueil"];
            if (accueil != null)
            {
                accueil.Show();
            }
            this.Close();
        }

        private void btnRecommencer_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Voulez-vous vraiment quitter la partie en cours ?",
                                          "Quitter la partie",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                RetourAccueilPropre();
            }
        }

        private void FenetreJeu_FormClosed(object sender, FormClosedEventArgs e)
        {
            _reseau?.Fermer();
            Form accueil = Application.OpenForms["FenetreAccueil"];
            if (accueil != null && !accueil.Visible)
            {
                Application.Exit();
            }
        }

        private void btnSauvegarder_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Fichier de sauvegarde Stratego (*.json)|*.json",
                Title = "Sauvegarder votre partie",
                FileName = "MaPartie.json"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                jeu.SauvegarderPartie(sfd.FileName);
                MessageBox.Show("La partie a été sauvegardée avec succès !", "Sauvegarde", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}