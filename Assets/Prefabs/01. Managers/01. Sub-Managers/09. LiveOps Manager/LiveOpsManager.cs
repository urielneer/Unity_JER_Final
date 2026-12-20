using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Photon.Pun;
using ExitGames.Client.Photon;
using Hashtable = ExitGames.Client.Photon.Hashtable;
using UnityEngine.SceneManagement;


// LiveOps: https://gist.githubusercontent.com/urielneer/850dfdf71cea4e2584770cf90e68214c/raw/liveops_cowboy_Config.json //
    [Serializable]
    public class LiveOpsConfigData
    {
        [SerializeField] private float _maxHealth = 30f;
        [SerializeField] private float _healthRegen = 5f;
        [SerializeField] private float _damage = 20f;
        [SerializeField] private float _maxWindhorn = 50f;
        [SerializeField] private float _windhornRegen = 2.5f;
        [SerializeField] private float _windhornSpoil = 10f;
        [SerializeField] private float _WindhornDelay = 1.5f;
        [SerializeField] private float[] _powerUpSpeedLimits = new float[] { 3f, 7f, 1f, 1f, 1f, 1f };
        [SerializeField] private float[] _powerUpLifeLimits = new float[] { 8f, 15f, 1f, 1f, 1f, 1f };
        [SerializeField] private float[] _animationSpeed = new float[] { 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f };
            // 00: Idle | 01: Hide | 02: Damaged | 03: Stunned | 04: Shooting | 05: Reloading | 06: Windhorning | 07: Healing | 08: FullReloading //
            // 09: Climate | 10: Haystack //
            // 11: PowerUp //
            // 12: Bullet  //
            // 13: Health Idle | 14: Health Damage | 15: Health Death | 16: Health Heal //
            // 17: Windhorn Idle | 18: Windhorn Increase | 19: Windhorn Empty //
        [SerializeField] private float _relocationWait = 2f;
        [SerializeField] private float _shootoutWait = 0.75f;
        public float MaxHealth => _maxHealth;
        public float HealthRegen => _healthRegen;
        public float Damage => _damage;
        public float MaxWindhorn => _maxWindhorn;
        public float WindhornRegen => _windhornRegen;
        public float WindhornSpoil => _windhornSpoil;
        public float WindhornDelay => _WindhornDelay;
        public float[] PowerUpSpeedLimits => _powerUpSpeedLimits;
        public float[] PowerUpLifeLimits => _powerUpLifeLimits;
        public float[] AnimationSpeed => _animationSpeed;
        public float RelocationWait => _relocationWait;
        public float ShootoutWait => _shootoutWait;
    }

public class LiveOpsManager : BaseManager<LiveOpsManager>
{
    #region    Variables
        [Header("GitHub Gist Settings")]
            [SerializeField] private string _gistRawUrl = "https://gist.githubusercontent.com/urielneer/850dfdf71cea4e2584770cf90e68214c/raw/liveops_cowboy_Config.json";
            private const string Str_C_RoomConfigKey = "LiveOpsJson";
            public LiveOpsConfigData IO_LOCD_Config { get; private set; } = new LiveOpsConfigData();
            public bool R_Bool_IsConfigReady { get; private set; } = false;

            private TaskCompletionSource<LiveOpsConfigData> _configTcs;
    #endregion Variables
    #region    Methods
        #region    Unity Methods
            protected override void Awake()
            {
                // Singleton Operations //
                    base.Awake();
                    OnStartUp();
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
                    switch (SceneManager.GetActiveScene().buildIndex) 
                    {
                        case 0:
                        break;
                        case 1: // Level //
                            LiveOpsConfigData liveOps = await LoadAndSyncConfigAsync();
                        
                            CharacterManager.Instance.LiveOpsRequest(IO_LOCD_Config.MaxHealth, IO_LOCD_Config.HealthRegen, IO_LOCD_Config.Damage, IO_LOCD_Config.MaxWindhorn, IO_LOCD_Config.WindhornRegen, IO_LOCD_Config.WindhornSpoil, IO_LOCD_Config.WindhornDelay, IO_LOCD_Config.AnimationSpeed);

                            MapManager.Instance.LiveOpsRequest(IO_LOCD_Config.PowerUpSpeedLimits, IO_LOCD_Config.PowerUpLifeLimits);

                            BulletManager.Instance.LiveOpsRequest(IO_LOCD_Config.RelocationWait, IO_LOCD_Config.ShootoutWait);
                        break;
                    }
                }
            #pragma warning disable CS1998
            public async override void OnUpdate(float Flt_DT)
            #pragma warning restore CS1998
            {
                // Resume Base //
                    base.OnUpdate(Flt_DT);
                // Variables //
            }
        #endregion Override Methods
        #region    Custom LiveOps Methods
        public async Task<LiveOpsConfigData> LoadAndSyncConfigAsync()
        {
            // 1. If Room Properties already have the config (Master finished early), apply immediately
            if (PhotonNetwork.CurrentRoom != null &&
                PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(Str_C_RoomConfigKey, out object existingJson))
            {
                ApplyJson((string)existingJson);
                return IO_LOCD_Config;
            }

            _configTcs ??= new TaskCompletionSource<LiveOpsConfigData>();

            // 2. Only Master Client fetches from GitHub Gist so every player shares the exact same snapshot
            if (PhotonNetwork.IsMasterClient)
            {
                await FetchGistOnMasterAsync();
            }

            // 3. Both Master and Clients wait until OnRoomPropertiesUpdate resolves _configTcs
            return await _configTcs.Task;
        }

        private async Task FetchGistOnMasterAsync()
        {
            // Append timestamp cache-buster so GitHub CDN returns your latest Gist edit immediately
            string cacheBustedUrl = $"{_gistRawUrl}?t={DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";

            using (UnityWebRequest request = UnityWebRequest.Get(cacheBustedUrl))
            {
                request.timeout = 10;
                var op = request.SendWebRequest();

                while (!op.isDone)
                {
                    await Task.Yield();
                }

                string jsonPayload;
                if (request.result == UnityWebRequest.Result.Success && !string.IsNullOrWhiteSpace(request.downloadHandler.text))
                {
                    jsonPayload = request.downloadHandler.text;
                }
                else
                {
                    Debug.LogWarning($"[LiveOps] Gist fetch failed ({request.error}). Using fallback defaults.");
                    jsonPayload = JsonUtility.ToJson(new LiveOpsConfigData());
                }

                // Replicate to all connected clients + persist in room for late joiners
                PhotonNetwork.CurrentRoom.SetCustomProperties(new Hashtable
                {
                    { Str_C_RoomConfigKey, jsonPayload }
                });
            }
        }

        public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
        {
            if (propertiesThatChanged.TryGetValue(Str_C_RoomConfigKey, out object rawJson))
            {
                ApplyJson((string)rawJson);
                _configTcs?.TrySetResult(IO_LOCD_Config);
            }
        }

        private void ApplyJson(string json)
        {
            IO_LOCD_Config = JsonUtility.FromJson<LiveOpsConfigData>(json);
            R_Bool_IsConfigReady = true;
            Debug.Log($"[LiveOps] Synced -> MaxHP: {IO_LOCD_Config.MaxHealth}, Damage: {IO_LOCD_Config.Damage}, P.Up SpeedLimits: [{IO_LOCD_Config.PowerUpSpeedLimits[0]}, {IO_LOCD_Config.PowerUpSpeedLimits[1]}]");
        }
        #endregion Custom LiveOps Methods
    #endregion Methods
}
