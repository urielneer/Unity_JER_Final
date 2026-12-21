using UnityEngine;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.SceneManagement;
using System.Collections;
using Photon.Pun.UtilityScripts;

#region    ...
#endregion ...

public class NetworkManager : BaseManager<NetworkManager>
{
    #region    Variables
        #region    Menu
            [SerializeField] NetworkLagTester _lagTester;
            public NetworkLagTester LagTester => _lagTester;
            private bool Bool_IsReconnecting = false;
            private bool Bool_IntentionalLeave = false;
        #endregion Menu
        #region    Manager-To-Manager Data
            private bool O_Bool_IsStatusOn = false;
            public bool IsStatusOn => O_Bool_IsStatusOn;
        #endregion Manager-To-Manager Data
    #endregion Variables
    #region    Methods
        #region    Unity Methods
            protected override void Awake()
            {
                // Singleton Operations //
                    base.Awake();
                // Variables //
            }
        #endregion Unity Methods
        #region    Override Methods
            #pragma warning disable CS1998
            public async override void OnStartUp()
            #pragma warning restore CS1998
            {
                if (!IsStatusOn)
                {
                    // Resume Base //
                        base.OnStartUp();
                    // Log On //
                        MasterManager.Instance.MenuManager.OpenMenu("LoadingMenu");
                        PhotonNetwork.OfflineMode = false;
                        PhotonNetwork.ConnectUsingSettings();
                        PhotonNetwork.SendRate = 30;
                        PhotonNetwork.SerializationRate = 30;
                        PhotonNetwork.NetworkingClient.LoadBalancingPeer.DisconnectTimeout = 2000;
                        O_Bool_IsStatusOn = true;
                        Debug.Log("[Network Manager] Status: 'On'");
                    // Lag Sumulator //
                        var Var_LagGui = GetComponent<PhotonLagSimulationGui>();
                        Var_LagGui.Peer = PhotonNetwork.NetworkingClient.LoadBalancingPeer;
                        LagTester.OnStartUp();
                }
            }
        #endregion Override Methods
        #region    PUN Methods
            #region    Title Room
                public override void OnConnectedToMaster()
                {
                    // PUN //
                        PhotonNetwork.JoinLobby();
                        PhotonNetwork.AutomaticallySyncScene = true;
                    // Menu Manager Communication - Change to Loading //
                        MasterManager.Instance.MenuManager.OpenMenu("TitleMenu");
                    Debug.Log("[Network Manager] Status: 'Joined Master'");
                }
                public override void OnJoinedLobby()
                {
                    Debug.Log("[Network Manager] Status: 'Joined Lobby'");
                }
            #endregion Title Room
            #region    Find Room
                public override void OnJoinedRoom()
                {
                    if (!Bool_IsReconnecting)
                    {
                        // Menu Manager Communication //
                            // Variables //
                                MenuTypeWaitingRoom Ctm_MTWR_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("WaitingRoom")).gameObject.GetComponent<MenuTypeWaitingRoom>();
                            // Update Room Name //
                                Ctm_MTWR_Reference.SetUpRoom();
                                Ctm_MTWR_Reference.JoinRoom();
                        Debug.Log("[Network Manager] Status: 'Joined room'");
                    }
                    else
                    {
                        Debug.Log("[Network Manager] Status: 'Rejoined room'");
                    }
                    Bool_IsReconnecting = false;
                }
                public override void OnRoomListUpdate(List<RoomInfo> Lst_PUNRI_RoomList)
                { 
                    // Menu Manager Communication - Update List //
                        MenuTypeFindRoom Ctm_MTFR_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("FindRoomMenu")).gameObject.GetComponent<MenuTypeFindRoom>();                 
                        Ctm_MTFR_Reference.ClearRoomList();
                        Ctm_MTFR_Reference.UpdateList(Lst_PUNRI_RoomList);
                    Debug.Log("[Network Manager] Status: 'Updated List'");
                }
            #endregion Find Room
            #region    Waiting Room
                public override void OnPlayerEnteredRoom(Player PUNPl_NewPlayer)
                {
                    Debug.Log("[Network Manager] Status: 'Player Entered Room'");
                }
                public override void OnPlayerLeftRoom(Player PUNPl_OtherPlayer) // ANYONE LEAVES THE ROOM //
                {
                    // Variables //
                        MenuTypeWaitingRoom Ctm_MTWR_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("WaitingRoom")).gameObject.GetComponent<MenuTypeWaitingRoom>();
                    // Menu Manager Communication //
                        // Update Room //
                            Ctm_MTWR_Reference.SetUpRoom();
                    // Si se fue el Vigilante, elegir otro y reiniciar //
                        ReassignVigilantIfNeeded(PUNPl_OtherPlayer);
                    Debug.Log("[Network Manager] Status: 'Player Left Room'");
                }
                private void ReassignVigilantIfNeeded(Player PUNPl_Gone)
                {
                    // Solo el Master decide //
                        if (!PhotonNetwork.IsMasterClient) return;
                        if (PhotonNetwork.CurrentRoom == null) return;
                    // Era el Vigilante el que se fue ? //
                        if (!PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue("VigilantActor", out object Obj_Actor)) return;
                        if ((int) Obj_Actor != PUNPl_Gone.ActorNumber) return;
                    // Elegir reemplazo //
                        Player PUNPl_New = null;
                        foreach (Player PUNPl_Candidate in PhotonNetwork.PlayerList)
                        {
                            if (PUNPl_Candidate.ActorNumber == PUNPl_Gone.ActorNumber) continue;
                            PUNPl_New = PUNPl_Candidate;
                            break;
                        }
                        if (PUNPl_New == null) return;
                    // Publicar nuevo Vigilante //
                        PhotonNetwork.CurrentRoom.SetCustomProperties(new ExitGames.Client.Photon.Hashtable { { "VigilantActor", PUNPl_New.ActorNumber } });
                        Debug.Log("[Network Manager] Vigilante se fue. Nuevo Vigilante: Actor " + PUNPl_New.ActorNumber + ". Reiniciando partida.");
                    // Reiniciar la ronda para todos //
                        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 1)
                            PhotonNetwork.LoadLevel(1);
                }
                public override void OnLeftRoom() // CURRENT PLAYER LEAVES THE ROOM //
                {
                    if (Bool_IntentionalLeave)
                    {
                        Bool_IntentionalLeave = false;
                        SceneManager.LoadScene(0);
                    }
                    else
                    {
                        MasterManager.Instance.GameManager.ShowCursor();
                        ReturnToTitle();
                    }
                    Debug.Log("[Network Manager] Status: 'Left Room'");
                }
            #endregion Waiting Room
            #region    Error Room
                public override void OnCreateRoomFailed(short Shrt_ReturnCode, string Str_Message)
                {
                    // Menu Manager Communication - Change to Loading //
                        MasterManager.Instance.MenuManager.OpenMenu("ErrorMenu"); 
                        (MasterManager.Instance.MenuManager.GetMenuReference("CreateRoomMenu")).gameObject.GetComponent<MenuTypeError>().PrintError(Str_Message);
                    Debug.Log("[Network Manager] Status: 'ERROR FOUND!: "+Str_Message+"'");
                }
            #endregion Error Room
            #region    Disconnectiong
                // Try Seamless Recconect //
                    public override void OnDisconnected(DisconnectCause DC_Cause)
                    {
Debug.Log("A: "+ Bool_IntentionalLeave +" || "+ (DC_Cause == DisconnectCause.DisconnectByClientLogic) +" || "+ (DC_Cause == DisconnectCause.None));
                        if (Bool_IntentionalLeave ||
                            DC_Cause == DisconnectCause.DisconnectByClientLogic ||
                            DC_Cause == DisconnectCause.None)
                        {
Debug.Log("B");
                            SceneManager.LoadScene(0);
                            return;
                        }
                        
Debug.Log("C: "+ !Bool_IsReconnecting);
                        if (!Bool_IsReconnecting)
                        {
Debug.Log("D");
                            StartCoroutine(AttemptSeamlessReconnect());
                        }
                    }
                private IEnumerator AttemptSeamlessReconnect()
                {
                    Bool_IsReconnecting = true;
                    float Flt_Timer = 0f;

                    while (Flt_Timer < 15)
                    {
                        // Reconnects to Master Server AND rejoins the same room using cached PlayerTtl slot
                        if (PhotonNetwork.ReconnectAndRejoin())
                        {
                            Debug.Log("[Reconnect] ReconnectAndRejoin succeeded.");
                            Bool_IsReconnecting = false;
                            yield break;
                        }

                        Flt_Timer += 2f;
                        yield return new WaitForSeconds(2f);
                    }

                    // Timed out -> Give up and return local player to Scene 0
                    Debug.LogWarning("[Reconnect] Failed to reconnect within timeout. Returning to Scene 0.");
                    Bool_IsReconnecting = false;
                    SceneManager.LoadScene(0);
                }
            #endregion Disconnectiong
        #endregion PUN Methods
        #region    Custom Methods
            private void EndSessionAndKickToMenu()
            {
                Bool_IntentionalLeave = true;

                if (PhotonNetwork.InRoom)
                    PhotonNetwork.LeaveRoom();

                SceneManager.LoadScene(0);
            }
            public void LeaveSessionToMenu()
            {
                Bool_IntentionalLeave = true;

                if (PhotonNetwork.InRoom)
                    PhotonNetwork.LeaveRoom();

                PhotonNetwork.LoadLevel(0);
            }
            public void StartGame()
            {
                // PUN //
                    PhotonNetwork.LoadLevel(1);
                // Lock Room Mid Game //
                    PhotonNetwork.CurrentRoom.IsOpen = false;
            }
            public void EndGame()
            {
                // PUN //
                    PhotonNetwork.LoadLevel(0);
                // Lock Room Mid Game //
                    PhotonNetwork.CurrentRoom.IsOpen = true;
            }
            public void LeaveGame()
            {
                Debug.Log("[Network Manager] Status: 'Leaving Game'");
                // Devolver el control del mouse antes de volver al menu //
                    MasterManager.Instance.GameManager.ShowCursor();
                    MasterManager.Instance.InputManager.DisableInputPlayerActions();
                // Limpiar HUD / Scoreboard / lista de la sala - Tiene que ser ANTES de salir, usa un RPC //
                    if (PhotonNetwork.InRoom) MasterManager.Instance.GameManager.LeftRoom();
                // Salir - El regreso al menu lo hace OnLeftRoom() //
                    if (PhotonNetwork.InRoom) PhotonNetwork.LeaveRoom();
                    else                      ReturnToTitle();
            }
            private void ReturnToTitle()
            {
                // Sacar la pantalla de resultado si quedo abierta //
                    GameResultScreen.Hide();
                // Volver a la escena de menu //
                    if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex != 0)
                        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
                // Menu Manager Communication //
                    MasterManager.Instance.MenuManager.OpenMenu("TitleMenu");
            }
            public void JoinRoom(RoomInfo PUNRI_Input)
            {
                // Variables //
                    MenuTypeFindRoom Ctm_MTFR_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("FindRoomMenu")).gameObject.GetComponent<MenuTypeFindRoom>();
                    MenuTypeWaitingRoom Ctm_MTWR_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("WaitingRoom")).gameObject.GetComponent<MenuTypeWaitingRoom>();
                // Menu Manager - Clear List //
                    Ctm_MTFR_Reference.ClearRoomList();
                // Join //
                    PhotonNetwork.JoinRoom(PUNRI_Input.Name);
                // Menu Manager Communication //
                    // Change to Loading //
                        MasterManager.Instance.MenuManager.OpenMenu("LoadingMenu");
                // Game Manager Communication // 
                    MasterManager.Instance.GameManager.LeftRoom();
                Debug.Log("[Network Manager] Status: 'Joining Room'");
            }
            public void CreateRoom()
            {
                // Variables //
                    MenuTypeCreateRoom Ctm_MTCR_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("CreateRoomMenu")).gameObject.GetComponent<MenuTypeCreateRoom>();
                    MenuTypeWaitingRoom Ctm_MTWR_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("WaitingRoom")).gameObject.GetComponent<MenuTypeWaitingRoom>();
                    Ctm_MTCR_Reference.UpdateRoomData();
                    RoomOptions PUNRO_Settings = new RoomOptions
                    {
                        MaxPlayers = 2,
                        IsVisible = true,
                        IsOpen = true,
                        CleanupCacheOnLeave = true,
                        PlayerTtl = 15000,   // 15 seconds to reconnect before Photon drops them permanently
                        EmptyRoomTtl = 5000  // Keeps room alive briefly if both drop simultaneously
                    };
                // Error Exit //
                    if (string.IsNullOrEmpty(Ctm_MTCR_Reference.RoomName))
                    {
                        return;
                    }
                // Create Room //
                    PhotonNetwork.CreateRoom(Ctm_MTCR_Reference.RoomName, PUNRO_Settings); 
                    Ctm_MTWR_Reference.SetUpRoom();
                // Menu Manager Communication - Change to Loading //
                    MasterManager.Instance.MenuManager.OpenMenu("LoadingMenu");
                Debug.Log("[Network Manager] Status: 'Creating Room'");
            }
            public void LeaveRoom()
            {
                // Variables //
                    MenuTypeFindRoom Ctm_MTFR_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("FindRoomMenu")).gameObject.GetComponent<MenuTypeFindRoom>();
                    MenuTypeWaitingRoom Ctm_MTWR_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("WaitingRoom")).gameObject.GetComponent<MenuTypeWaitingRoom>();
                // Game Manager Communication // 
                    // Leave Room //
                        MasterManager.Instance.GameManager.LeftRoom();
                // Menu Manager Communication // 
                    // Update GUI //
                        Ctm_MTWR_Reference.SetUpRoom();
                    // Change to Loading //
                        MasterManager.Instance.MenuManager.OpenMenu("LoadingMenu");
                // Menu Manager Communication // 
                    // Remove Room //
                        Ctm_MTFR_Reference.ClearRoomList();
                        Ctm_MTWR_Reference.ClearPlayerList();
                // Network anager - Leave //
                    PhotonNetwork.LeaveRoom();
                // Menu Manager Communication // 
                    // Clear All //
                        Ctm_MTFR_Reference.RemoveRoomFromList();
                        Ctm_MTFR_Reference.ClearRoomList();
                        Ctm_MTWR_Reference.ClearPlayerList();
                Debug.Log("[Network Manager] Status: 'Leaving Room'");
            }
        #endregion Custom Methods
    #endregion Methods
}
