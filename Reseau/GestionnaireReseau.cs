using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Stratego_TT_25_26.Reseau
{
    public class GestionnaireReseau
    {
        public const int PORT_DEFAUT = 5000;

        private TcpListener _serveur;
        private TcpClient _client;
        private StreamReader _lecteur;
        private StreamWriter _ecrivain;
        private bool _fermetureVolontaire = false;

        public bool EstServeur { get; private set; }
        public bool EstConnecte => _client != null && _client.Connected;

        
        public event Action<string> EtatRecu;
        public event Action AdversaireDeconnecte;

        //demarrage et attente du serv
        private string _messageEnAttente = null;
        public async Task DemarrerServeurAsync(int port = PORT_DEFAUT)
        {
            EstServeur = true;
            _fermetureVolontaire = false;
            _serveur = new TcpListener(IPAddress.Any, port);
            _serveur.Start();

            _client = await _serveur.AcceptTcpClientAsync();
            InitialiserFlux();
            _ = EcouterEnBoucleAsync();
        }

        //connecte le client au serveur TCP sans figer l'interface
        public async Task ConnecterAuServeurAsync(string ipServeur, int port = PORT_DEFAUT)
        {
            EstServeur = false;
            _fermetureVolontaire = false;
            _client = new TcpClient();
            await _client.ConnectAsync(ipServeur, port);
            InitialiserFlux();
            _ = EcouterEnBoucleAsync();
        }

        private void InitialiserFlux()
        {
            NetworkStream stream = _client.GetStream();
            _lecteur = new StreamReader(stream, Encoding.UTF8);
            _ecrivain = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
        }

        //envoie l'état du jeu sérialisé en JSON au client ou au serveur selon le rôle
        public async Task EnvoyerEtatAsync(string jsonEtat)
        {
            if (EstConnecte && _ecrivain != null)
            {
                await _ecrivain.WriteLineAsync(jsonEtat);
            }
        }

        private async Task EcouterEnBoucleAsync()
        {
            try
            {
                while (EstConnecte)
                {
                    string ligne = await _lecteur.ReadLineAsync();
                    if (ligne == null) break; // L'adversaire a fermé la connexion

                    if (EtatRecu != null)
                        EtatRecu.Invoke(ligne);
                    else
                        _messageEnAttente = ligne;
                }
            }
            catch
            {
                // Coupure réseau ou fermeture du socket
            }
            finally
            {
                if (!_fermetureVolontaire)
                {
                    AdversaireDeconnecte?.Invoke();
                }
            }
        }

        //ferme les flux et le serveur/client TCP
        public void Fermer()
        {
            _fermetureVolontaire = true;
            try { _lecteur?.Dispose(); } catch { }
            try { _ecrivain?.Dispose(); } catch { }
            try { _client?.Close(); } catch { }
            try { _serveur?.Stop(); } catch { }
        }
        public void NotifierPret()
        {
            if (_messageEnAttente != null && EtatRecu != null)
            {
                string msg = _messageEnAttente;
                _messageEnAttente = null;
                EtatRecu.Invoke(msg);
            }
        }
    }
}