using UnityEngine;
using Photon.Pun;

public class NetworkLagTester : MonoBehaviour
{
    #region    Variables
        private bool O_Bool_Enabled;
        public bool Enabled => O_Bool_Enabled;
        [SerializeField] private int _lagMs;
        public int LagMs => _lagMs;
        [SerializeField] private int _JitterMs;
        public int JitterMs => _JitterMs;
        [SerializeField] private int _lossPercent;
        public int LossPercent => _lossPercent;
    #endregion Variables
    #region    Methods
        #region    Override Methods
            #pragma warning disable CS1998
            public async void OnStartUp()
            #pragma warning restore CS1998
            {
                O_Bool_Enabled = false;
            }
        #endregion Override Methods
        #region    Custom Methods
            public void Flip() { O_Bool_Enabled = !O_Bool_Enabled; }
            public void EnableLagSimulation(int Int_LagMs, int Int_JitterMs, int Int_LossPercent)
            {
                var Var_Peer = PhotonNetwork.NetworkingClient.LoadBalancingPeer;
                var Var_Sim = Var_Peer.NetworkSimulationSettings;

                // Delay (ms) before received packets are processed //
                    Var_Sim.IncomingLag = Int_LagMs;          
                // Delay (ms) before sent packets leave the client //
                    Var_Sim.OutgoingLag = Int_LagMs;          
                // Random variance (± ms) on incoming lag //
                    Var_Sim.IncomingJitter = Int_JitterMs;    
                    Var_Sim.OutgoingJitter = Int_JitterMs;    
                // % of outgoing unreliable packets dropped //
                    Var_Sim.IncomingLossPercentage = Int_LossPercent;
                    Var_Sim.OutgoingLossPercentage = Int_LossPercent; 

                Var_Peer.IsSimulationEnabled = true;
                Flip();
            }

            public void DisableLagSimulation()
            {
                PhotonNetwork.NetworkingClient.LoadBalancingPeer.IsSimulationEnabled = false;
                Flip();
            }
        #endregion Custom Methods
    #endregion Methods
}
