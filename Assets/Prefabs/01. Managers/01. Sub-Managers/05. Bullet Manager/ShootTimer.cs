using UnityEngine;
using System.Collections.Generic;
using static CustomExtension.ArrayExtensions;
using Photon.Pun;
using Photon.Realtime;
using System.Linq;
using UnityEngine.InputSystem;
using UnityEngine.UI;


#region    "using" Script Clarification
    using Hashtable = ExitGames.Client.Photon.Hashtable;
#endregion "using" Script Clarification

public class ShootTimer : MonoBehaviour
{
    #region    Variables
        #region    Menu
            [Header(" Timer Settings")]
                private float Flt_TrueTimer;
                private bool Bool_ShootoutTime;
                [Space(10)]
            [Header(" Appearance")]
                [SerializeField] private BaseMenuLabel _timer;     
                private BaseMenuLabel I_BML_Timer;
                [SerializeField] private UnityEngine.UI.Image _image;     
                private UnityEngine.UI.Image I_Image_Background;
                [SerializeField] private Sprite[] _backgrounds;
                private Sprite[] I_SpriteA1_Backgrounds;
                private double Dbl_PhaseEndServerTime;
                string UserID_KEY = "UserID_KEY";
                Hashtable[] HshA1_Action = {new Hashtable(), new Hashtable()}; // Master / Client //
        #endregion Menu
        #region    Manager-To-Manager Data
        #endregion Manager-To-Manager Data
    #endregion Variables
    #region    Methods
        #region    Unity Methods
            void Awake()
            {
            }
        #endregion Unity Methods
        #region    Override Methods
            #pragma warning disable CS1998
            public async void OnStartUp()
            #pragma warning restore CS1998
            {
                // Variables //
                    Bool_ShootoutTime = false;
                    I_BML_Timer = _timer;  
                    I_Image_Background = _image; 
                    I_SpriteA1_Backgrounds = _backgrounds;
                // Start //
                    #region    Lag Compensation/Lag Consideration
                        if (PhotonNetwork.IsMasterClient)
                        {
                            StartPhase(false);
                        }
                    #endregion Lag Compensation/Lag Consideration
            }
            #pragma warning disable CS1998
            public async void OnFixedUpdate(float Flt_FixedDT)
            #pragma warning restore CS1998
            {
                #region    Lag Compensation/Lag Consideration
                    // Both Master and Client calculate exact remaining time locally (zero lag drift) //
                        double Dbl_Remaining = Dbl_PhaseEndServerTime - PhotonNetwork.Time;
                        Flt_TrueTimer = Mathf.Max(0f, (float)Dbl_Remaining);

                        I_BML_Timer.Overwrite(Mathf.CeilToInt(Flt_TrueTimer).ToString("000"));

                    // Only Master switches phases when the shared server clock hits 0 //
                        if ((PhotonNetwork.IsMasterClient) && (Dbl_Remaining <= 0))
                        {
                            StartPhase(!Bool_ShootoutTime);
                        }
                #endregion Lag Compensation/Lag Consideration
            }
        #endregion Override Methods
        #region    Custom Methods
            #region    Lag Compensation/Lag Consideration
                private void StartPhase(bool Bool_IisShootout)
                {
                    float Flt_Duration = (Bool_IisShootout) ? 
                                            MasterManager.Instance.BulletManager.ShootoutWait : 
                                            MasterManager.Instance.BulletManager.RelocationWait;

                    double Dbl_EndTime = PhotonNetwork.Time + Flt_Duration;
                    GetComponent<PhotonView>().RPC(nameof(RPC_SynchronizeSwitch), RpcTarget.All, Bool_IisShootout, Dbl_EndTime);
                }
            #endregion Lag Compensation/Lag Consideration
        #endregion Custom Methods
        #region    PUN 
            [PunRPC]
            public void RPC_SynchronizeSwitch(bool Bool_IisShootout, double Dbl_EndTime)
            {
                Bool_ShootoutTime = Bool_IisShootout;
                Dbl_PhaseEndServerTime = Dbl_EndTime;

                MasterManager.Instance.BulletManager.ShootOutUpdate(Bool_ShootoutTime);
                I_Image_Background.sprite = I_SpriteA1_Backgrounds[(!Bool_ShootoutTime) ? 0 : 1];
            }    
        #endregion PUN 
    #endregion Methods
}