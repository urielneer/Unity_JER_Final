using ExitGames.Client.Photon;
using Photon.Pun;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;




#region    ...
#endregion ...
#region    Custom Package Transmission
#region    Custom Package
        [Serializable]
        public class MatchPacket
        {
            public int Color;
        }
    #endregion Custom Package
    #region    Serialization
        public static class CustomTypeRegistration
        {
            // Must use an nused byte code (0–255) //
                private const byte MATCH_PACKET_CODE = 101;

            [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
                public static void Register()
                {
                    PhotonPeer.RegisterType(
                        typeof(MatchPacket),
                        MATCH_PACKET_CODE,
                        SerializeMatchPacket,
                        DeserializeMatchPacket
                    );
                }
                private static byte[] SerializeMatchPacket(object Obj_CustomObject)
                {
                    MatchPacket MP_Data = (MatchPacket) Obj_CustomObject;
                    using MemoryStream MS_Stream = new MemoryStream();
                    using BinaryWriter BW_Writer = new BinaryWriter(MS_Stream);
                    BW_Writer.Write(MP_Data.Color);
                    return MS_Stream.ToArray();
                }
                private static object DeserializeMatchPacket(byte[] By_A1_Bytes)
                {
                    using MemoryStream MS_Stream = new MemoryStream(By_A1_Bytes);
                    using BinaryReader BW_Reader = new BinaryReader(MS_Stream);
                    return new MatchPacket
                    {
                        Color = BW_Reader.ReadInt32()
                    };
                }
        }
    #endregion Serialization
#endregion Custom Package Transmission
#region    Custom Package Storage
    #region    Custom Package
        [Serializable]
        public class PlayerSessionData
        {
            public string Name = "Guest";
            public int Color = 0;
        }
    #endregion Custom Package
    #region    Serialization
        public class EncryptedSaveSystem
        {
            // 32 bytes = 256-bit AES key (keep consistent or derive per device/build) //
            private static readonly byte[] Key = Encoding.UTF8.GetBytes("YOUR_32_BYTE_SECRET_KEY_12345678");
            private const int IvLength = 16; // AES block size is 128 bits (16 bytes)

            private static string GetPath(string fileName) =>
                Path.Combine(Application.persistentDataPath, fileName);

            public static void Save<T>(T T_Data, string Str_FileName = "save.dat")
            {
                string Str_Json = JsonUtility.ToJson(T_Data);
                byte[] By_A1_PlainBytes = Encoding.UTF8.GetBytes(Str_Json);

                using Aes Aes_Created = Aes.Create();
                Aes_Created.Key = Key;
                Aes_Created.GenerateIV(); // Fresh random IV on every save

                using MemoryStream MS_Stream = new MemoryStream();
                // Prepend the 16-byte IV to the file so Load() can read it back
                MS_Stream.Write(Aes_Created.IV, 0, Aes_Created.IV.Length);

                using (CryptoStream CS_Stream = new CryptoStream(MS_Stream, Aes_Created.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    CS_Stream.Write(By_A1_PlainBytes, 0, By_A1_PlainBytes.Length);
                    CS_Stream.FlushFinalBlock();
                }

                File.WriteAllBytes(GetPath(Str_FileName), MS_Stream.ToArray());
                Debug.Log("[SaveSystem] Saved");
            }

            public static T Load<T>(string Str_FileName = "save.dat") where T : new()
            {
                string Str_Path = GetPath(Str_FileName);
        
                if (!File.Exists(Str_Path))
                {
                    T T_DefaultData = new T();
                    Save(T_DefaultData, Str_FileName);
                    return T_DefaultData;
                }

                try
                {
                    byte[] By_A1_FullData = File.ReadAllBytes(Str_Path);
                    if (By_A1_FullData.Length <= IvLength) return new T();

                    byte[] By_A1_IV = new byte[IvLength];
                    Buffer.BlockCopy(By_A1_FullData, 0, By_A1_IV, 0, IvLength);

                    using Aes Aes_Created = Aes.Create();
                    Aes_Created.Key = Key;
                    Aes_Created.IV = By_A1_IV;

                    using MemoryStream MS_Stream = new MemoryStream(By_A1_FullData, IvLength, By_A1_FullData.Length - IvLength);
                    using CryptoStream CS_Stream = new CryptoStream(MS_Stream, Aes_Created.CreateDecryptor(), CryptoStreamMode.Read);
                    using StreamReader SR_Reader = new StreamReader(CS_Stream, Encoding.UTF8);

                    string Str_Json = SR_Reader.ReadToEnd();
                    return JsonUtility.FromJson<T>(Str_Json);
                }
                catch (Exception EX_Message)
                {
                    Debug.LogWarning($"[SaveSystem] Decryption failed or file corrupted: {EX_Message.Message}");
                    T T_DefaultData = new T();
                    Save(T_DefaultData, Str_FileName);
                    return T_DefaultData;
                }
            }
        }
    #endregion Serialization
#endregion Custom Package Storage
public class MasterManager : BaseManager<MasterManager>
{
    #region    Variables
        [SerializeField] private MasterManager Prefab;
        #region    Sub-Managers
            // MAP //
                [SerializeField] private MapManager _mapManager;
                private MapManager I_Ctm_MpMgr_MapManager;
                public MapManager MapManager => I_Ctm_MpMgr_MapManager;
            // CHARACTER //
                [SerializeField] private CharacterManager _charManager;
                private CharacterManager I_Ctm_CMgr_CharManager;
                public CharacterManager CharacterManager => I_Ctm_CMgr_CharManager;
            // GAME //
                [SerializeField] private GameManager _gameManager;
                private GameManager I_Ctm_GMgr_GameManager;
                public GameManager GameManager => I_Ctm_GMgr_GameManager;
            // BULLET //
                [SerializeField] private BulletManager _bulletManager;
                private BulletManager I_Ctm_BMgr_BulletManager;
                public BulletManager BulletManager => I_Ctm_BMgr_BulletManager;
            // NETWORK //
                [SerializeField] private NetworkManager _networkManager;
                private NetworkManager I_Ctm_NMgr_NetworkManager;
                public NetworkManager NetworkManager => I_Ctm_NMgr_NetworkManager;
            // MENU //
                [SerializeField] private MenuManager _menuManager;
                private MenuManager I_Ctm_MnMgr_MenuManager;
                public MenuManager MenuManager => I_Ctm_MnMgr_MenuManager;
            // INPUT //
                [SerializeField] private CustomInputManager _inputManager;
                private CustomInputManager I_Ctm_IMgr_InputManager;
                public CustomInputManager InputManager => I_Ctm_IMgr_InputManager;
            // AUDIO //
                [SerializeField] private AudioManager _audioManager;
                private AudioManager I_Ctm_AMgr_AudioManager;
                public AudioManager AudioManager => I_Ctm_AMgr_AudioManager;
            // LIVE OPS //
                [SerializeField] private LiveOpsManager _liveOpsManager;
                private LiveOpsManager I_Ctm_LOMgr_LiveOpsManager;
                public LiveOpsManager LiveOpsManager => I_Ctm_LOMgr_LiveOpsManager;
        #endregion Sub-Managers
        #region    Flags
            TaskCompletionSource<bool> R_Bool_StartupAwait; 
            bool R_Bool_StartupCompleted = false;
        #endregion Flags
    #endregion Variables
    #region    Methods
        #region    Unity Methods
            public override void OnEnable()
            {
                // Resume Base //
                    base.OnEnable();
                // Scene Manager Subscribe //
                    SceneManager.sceneLoaded += OnSceneLoaded;
            }
            public override void OnDisable()
            {
                // Resume Base //
                    base.OnDisable();
                // Scene Manager Subscribe //
                    SceneManager.sceneLoaded -= OnSceneLoaded;
            }
            protected override void Awake()
            {
                // "Fuse" Managers //
                    if (_instance != null && _instance != this)
                    { 
                        if (_mapManager     != null) _instance._mapManager     =         (MapManager) UpdateSubManager(_instance._mapManager    , _mapManager    , _mapManager.gameObject    );
                        if (_charManager    != null) _instance._charManager    =   (CharacterManager) UpdateSubManager(_instance._charManager   , _charManager   , _charManager.gameObject   );
                        if (_gameManager    != null) _instance._gameManager    =        (GameManager) UpdateSubManager(_instance._gameManager   , _gameManager   , _gameManager.gameObject   );
                        if (_menuManager    != null) _instance._menuManager    =        (MenuManager) UpdateSubManager(_instance._menuManager   , _menuManager   , _menuManager.gameObject   );
                        if (_bulletManager  != null) _instance._bulletManager  =      (BulletManager) UpdateSubManager(_instance._bulletManager , _bulletManager , _bulletManager.gameObject );
                        if (_networkManager != null) _instance._networkManager =     (NetworkManager) UpdateSubManager(_instance._networkManager, _networkManager, _networkManager.gameObject);
                        if (_inputManager   != null) _instance._inputManager   = (CustomInputManager) UpdateSubManager(_instance._inputManager  , _inputManager  , _inputManager.gameObject  );
                        if (_audioManager   != null) _instance._audioManager   =       (AudioManager) UpdateSubManager(_instance._audioManager  , _audioManager  , _audioManager.gameObject  );
                        if (_liveOpsManager != null) _instance._liveOpsManager =     (LiveOpsManager) UpdateSubManager(_instance._liveOpsManager, _liveOpsManager, _liveOpsManager.gameObject);
                    }
                // Resume Base //
                    base.Awake();
                // Variables //
                    I_Ctm_MpMgr_MapManager     = _mapManager;         
                    I_Ctm_CMgr_CharManager     = _charManager;       
                    I_Ctm_GMgr_GameManager     = _gameManager;       
                    I_Ctm_MnMgr_MenuManager    = _menuManager;       
                    I_Ctm_BMgr_BulletManager   = _bulletManager;   
                    I_Ctm_NMgr_NetworkManager  = _networkManager;
                    I_Ctm_IMgr_InputManager    = _inputManager;
                    I_Ctm_AMgr_AudioManager    = _audioManager;
                    I_Ctm_LOMgr_LiveOpsManager = _liveOpsManager; 
                }
            private void Start()
            {
                OnStartUp();
            }
            private void Update()
            {
                OnUpdate(Time.fixedDeltaTime);
            }
            private void FixedUpdate()
            {
                OnFixedUpdate(Time.fixedDeltaTime);
            }
        #endregion Unity Methods
        #region    Scene Subscription Methods
            #pragma warning disable CS1998
            private async void OnSceneLoaded(Scene Scn_Scene, LoadSceneMode LSM_Mode)
            #pragma warning restore CS1998
            {
                    OnStartUp();
            }
        #endregion Scene Subscription Methods
        #region    Override Methods
            #pragma warning disable CS1998
            public async override void OnStartUp()
            #pragma warning restore CS1998
            {
                // Flag //
                    R_Bool_StartupCompleted = false;
                    R_Bool_StartupAwait = new TaskCompletionSource<bool>(); 
                // Resume Base //
                    base.OnStartUp();
                    PlayerSessionData PSD_Loaded = EncryptedSaveSystem.Load<PlayerSessionData>();
                    I_Ctm_CMgr_CharManager.NameUpdate(PSD_Loaded.Name);
                    I_Ctm_CMgr_CharManager.ColorUpdate(PSD_Loaded.Color);
                // Start Up Sub-Managers //
                    // Start //
                        I_Ctm_LOMgr_LiveOpsManager.OnStartUp();         // 01) Import Live Ops Values?            //
                        I_Ctm_AMgr_AudioManager.OnStartUp();            // 02) Setup Audio                        //
                        I_Ctm_NMgr_NetworkManager.OnStartUp();          // 03) Set Nework status On (If It's Off) //
                        I_Ctm_IMgr_InputManager.OnStartUp();            // 04) Set Key Actions                    //
                        I_Ctm_MnMgr_MenuManager.OnStartUp();            // 05) Set Menu Up                        //
                        I_Ctm_MpMgr_MapManager.OnStartUp();             // 06) Wait For All Players To Join Map   //
                    // Await - Resume Startup //
                         R_Bool_StartupCompleted = await R_Bool_StartupAwait.Task;
                    // Resume //
                        I_Ctm_GMgr_GameManager.OnStartUp();             // 07) Assign Spawnpoints                 //
                        I_Ctm_CMgr_CharManager.OnStartUp();             // 08) Spawn Players                      //
                        MasterManager.Instance.GameManager.GameStart(); // 09) Game Manager Communication         // 
                        I_Ctm_BMgr_BulletManager.OnStartUp();           // 10) Setup Bullet Manager               //
                // Flag //
                    R_Bool_StartupCompleted = true;
            }
            public override void OnUpdate(float Flt_DT)
            {
                // Flag Check //
                    if (!R_Bool_StartupCompleted) return;
                // Resume Base //
                    base.OnUpdate(Flt_DT);
                // Start Up Sub-Managers //
                    I_Ctm_MnMgr_MenuManager.OnUpdate(Flt_DT);  // 01) Manage in-game GUI //
                    I_Ctm_CMgr_CharManager.OnUpdate(Flt_DT);   // 02) Player Controls    //
                    I_Ctm_BMgr_BulletManager.OnUpdate(Flt_DT); // 03) Bullet "Chooser"   //
                    I_Ctm_AMgr_AudioManager.OnUpdate(Flt_DT);  // 04) Voice-Chat         //
            }
            public override void OnFixedUpdate(float Flt_FixedDT)
            {
                // Flag Check //
                    if (!R_Bool_StartupCompleted) return;
                // Resume Base //
                    base.OnFixedUpdate(Flt_FixedDT);
                // Start Up Sub-Managers //
                    I_Ctm_MnMgr_MenuManager.OnFixedUpdate(Flt_FixedDT);  // 01) Manage Menus                   //
                    I_Ctm_CMgr_CharManager.OnFixedUpdate(Flt_FixedDT);   // 03) Player Controls                //
                    I_Ctm_GMgr_GameManager.OnFixedUpdate(Flt_FixedDT);   // 04) Assign Spawnpoints & Respawn   //
                    I_Ctm_BMgr_BulletManager.OnFixedUpdate(Flt_FixedDT); // 05) Timer                          //
                    I_Ctm_MpMgr_MapManager.OnFixedUpdate(Flt_FixedDT);   // 06) Spawn, Move & Destroy PowerUps //
            }
        #endregion Override Methods
        #region    Custom Methods
            #region    Manager
                public void StartUpProceed()
                {
                    R_Bool_StartupAwait?.TrySetResult(true);
                }
                private object UpdateSubManager(object Obj_Instance, object Obj_This, GameObject GObj_This)
                {
                    switch (Obj_Instance)
                    {
                        case null:
                            GObj_This.transform.SetParent(_instance.gameObject.transform);
                            return Obj_This;
                        default:
                            return Obj_Instance;
                    }
                }
                private GameObject ClearSubManager(GameObject GObj_This) 
                {
                    Destroy(GObj_This);
                    return null;
                }
            #endregion Manager
        #endregion Custom Methods
    #endregion Methods
}
