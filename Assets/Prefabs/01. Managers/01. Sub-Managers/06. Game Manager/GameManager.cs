using System;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using static CustomExtension.ArrayExtensions;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

#region    "using" Script Clarification
    using Hashtable = ExitGames.Client.Photon.Hashtable;
#endregion "using" Script Clarification

public class GameManager : BaseManager<GameManager>
{
    #region    Variables
        [Header(" LiveOps")]
            float IO_Flt_RelocationWait;
            public float RelocationWait => IO_Flt_RelocationWait;
            float IO_Flt_ShootoutWait;
            public float ShootoutWait => IO_Flt_ShootoutWait;
        [Space(10)]
        [Header(" Manager Settings")]
            [SerializeField] private float _respawnCooldown;
            float IO_Flt_RespawnCooldown;
            public float RespawnCooldown => IO_Flt_RespawnCooldown;
        #region    Dummy

            [Header("Timer State")]
                [SerializeField] private float _elapsedTime = 0f;
                private int _currentSeconds = 0;

            [Header("Shooting State")]
                [SerializeField] private bool O_Bool_CanShoot = false;
            public bool Bool_CanShoot => O_Bool_CanShoot;
        #endregion Dummy
    #endregion Variables
    #region    Methods
        #region    Unity Methods
            protected override void Awake()
            {
                // Singleton Operations //
                    base.Awake();
                // Variables //
                    IO_Flt_RespawnCooldown = _respawnCooldown;
            }
        #endregion Unity Methods
        #region    Override Methods
            #pragma warning disable CS1998
            public async override void OnStartUp()
            #pragma warning restore CS1998
            {
                // Resume Base //
                    base.OnStartUp();
                // Scene dependant Behaviour //
                    switch (SceneManager.GetActiveScene().buildIndex) 
                    {
                        case 0:
                        break;
                        case 1: // Level //
                                // Spawn Player //
                            MasterManager.Instance.MenuManager.OpenMenu("HUD");
                            _elapsedTime = 0f;
                            _currentSeconds = 0;
                            O_Bool_CanShoot = false;
                        break;
                    }
            }
            public override void OnFixedUpdate(float Flt_FixedDT)
            {
                // Resume Base //
                    base.OnFixedUpdate(Flt_FixedDT);
                // Scene dependant Behaviour //
                    switch (SceneManager.GetActiveScene().buildIndex) 
                    {
                        case 0:
                            MasterManager.Instance.InputManager.DisableInputPlayerActions();
                        break;
                        case 1: // Level //   
                        break;
                    }
            }
        #endregion Override Methods
        #region    Custom Methods
            public void LiveOpsRequest(float Flt_RelocationWait, float Flt_ShootoutWait)
            {
                IO_Flt_RelocationWait = Flt_RelocationWait;
                IO_Flt_ShootoutWait = Flt_ShootoutWait;
            }
            #region    Networking
                public void LeftRoom()
                {
                    // Variables //
                        MenuTypeHUD Ctm_MTH_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("HUD")).gameObject.GetComponent<MenuTypeHUD>();
                        MenuTypeWaitingRoom Ctm_MTWR_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("WaitingRoom")).gameObject.GetComponent<MenuTypeWaitingRoom>();
                    // Menu Manager Communication // 
                        Ctm_MTWR_Reference.LeftRoom(PhotonNetwork.LocalPlayer.NickName);
                        Ctm_MTH_Reference.LeftRoom();
                }
                public void JoinRoom()
                {
                    // Variables //
                        MenuTypeHUD Ctm_MTH_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("HUD")).gameObject.GetComponent<MenuTypeHUD>();
                        MenuTypeWaitingRoom Ctm_MTWR_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("WaitingRoom")).gameObject.GetComponent<MenuTypeWaitingRoom>();
                    // Menu Manager Communication // 
                        Ctm_MTWR_Reference.JoinRoom();
                        Ctm_MTH_Reference.JoinRoom();
                }
                public void GameStart()
                {
                    // Input Manager Communication // 
                        MasterManager.Instance.InputManager.OnStartUp();
                    // Variables //
                        MenuTypeHUD Ctm_MTH_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("HUD")).gameObject.GetComponent<MenuTypeHUD>();
                    // Menu Manager Communication // 
                        Ctm_MTH_Reference.GameStart();
                        OnStartUp();
                    MasterManager.Instance.InputManager.EnableInputPlayerActions();
                    Debug.Log("[Game Manager] Status: 'Game Started'");
                }
                public void GameEnd()
                {
                    // Variables //
                        MenuTypeHUD Ctm_MTH_Reference = (MasterManager.Instance.MenuManager.GetMenuReference("HUD")).gameObject.GetComponent<MenuTypeHUD>();
                    // Menu Manager Communication // 
                        Ctm_MTH_Reference.GameEnd();
                    MasterManager.Instance.InputManager.DisableInputPlayerActions();
                    Debug.Log("[Game Manager] Status: 'Game Over'");
                }
                public void ShowCursor()
                {
                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;
                }
                public void HideCursor()
                {
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.None;
                    //Cursor.lockState = CursorLockMode.Locked;
                }
            #endregion Networking
        #endregion Custom Methods
    #endregion Methods
}
