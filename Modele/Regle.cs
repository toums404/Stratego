public enum Equipe
{
    Rouge,
    Bleu,
    Aucune
}
public enum Grade
{ 
    Drapeau =0,
    Espion =1,
    Eclaireur =2,
    Demineur =3,
    Soldat =4,
    General =9,
    Marechal =10,
    Bombe = 11
}

public enum EtatJeu
{
    Placement,
    EnJeu,
    Termine
}
//permet de vérouiller les valeurs dispo pour les équipes, les grades et les états du jeu, ce qui facilite la gestion du code et évite les erreurs de saisie.