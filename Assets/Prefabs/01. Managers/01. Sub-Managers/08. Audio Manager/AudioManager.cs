using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.Voice.PUN;
using Photon.Voice.Unity;

public class AudioManager : BaseManager<AudioManager>
{
    #region    Variables
        [SerializeField] private PunVoiceClient _voiceClient;
        private PunVoiceClient I_PVC_VoiceClient;
        [SerializeField] private Recorder _recorder;
        private Recorder I_Rec_Recorder;
    #endregion Variables
    #region    Methods
        #region    Unity Methods
            protected override void Awake()
            {
                // Singleton Operations //
                    base.Awake();
                    I_PVC_VoiceClient = _voiceClient;
                    I_Rec_Recorder = _recorder;
            }
            public override void OnEnable()
            {
                base.OnEnable();
                SceneManager.sceneLoaded += OnSceneLoaded;
            }

            public override void OnDisable()
            {
                base.OnDisable();
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }

            private void OnSceneLoaded(Scene Scn_Scene, LoadSceneMode LSM_Mode)
            {
                bool Bool_AllowVoice = (Scn_Scene.buildIndex == 1);
                SetVoiceState(Bool_AllowVoice);
            }
            public override void OnJoinedRoom()
            {
                if (SceneManager.GetActiveScene().buildIndex == 1)
                {
                    SetVoiceState(true);
                
                }
            }
        #endregion Unity Methods
        #region    Override Methods
            #pragma warning disable CS1998
            public async override void OnStartUp()
            #pragma warning restore CS1998
            {
                // Resume Base //
                    base.OnStartUp();
                // Variables //
            }
            #pragma warning disable CS1998
            public async override void OnUpdate(float Flt_DT)
            #pragma warning restore CS1998
            {
                // Resume Base //
                    base.OnUpdate(Flt_DT);
                // Variables //
            }
            public void SetVoiceState(bool Bool_Enabled)
            {
                bool Bool_HasMic = Microphone.devices.Length > 0;
                if (I_Rec_Recorder != null)
                {
                    I_Rec_Recorder.RecordingEnabled = Bool_Enabled && Bool_HasMic;
                    I_Rec_Recorder.TransmitEnabled = Bool_Enabled && Bool_HasMic;
                }

                if (I_PVC_VoiceClient != null)
                {
                    if (Bool_Enabled)
                    {
                        // Join the Voice room matching the current PUN2 room //
                        if (PhotonNetwork.InRoom && !I_PVC_VoiceClient.Client.IsConnected)
                        {
                            I_PVC_VoiceClient.ConnectAndJoinRoom();
                        }
                    }
                    else
                    {
                        // Disconnect Voice client cleanly when leaving the target scene //
                        if (I_PVC_VoiceClient.Client.IsConnected)
                        {
                            I_PVC_VoiceClient.Disconnect();
                        }
                    }
                }
            }
        #endregion Override Methods
        #region    Custom Methods
        #endregion Custom Methods
    #endregion Methods
}
