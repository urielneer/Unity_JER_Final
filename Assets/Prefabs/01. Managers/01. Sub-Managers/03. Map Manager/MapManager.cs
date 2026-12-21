using UnityEngine;
using Photon.Pun;
using System.Threading.Tasks;
using Photon.Realtime;
using ExitGames.Client.Photon;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using static CustomExtension.ArrayExtensions;

#region    ...
#endregion ...

#region    "using" Script Clarification
    using Hashtable = ExitGames.Client.Photon.Hashtable;
using System.Collections.Generic;
using System;
using UnityEngine.UI;
#endregion "using" Script Clarification

public class MapManager : BaseManager<MapManager>, IOnEventCallback
{
    #region    Custom Package Transmission

    #endregion Custom Package Transmission
    #region    Custom Package Transmission
        // Event codes must be between 1 and 199 //
        private const byte EVENT_MATCH_PACKET = 51;
    #endregion Custom Package Transmission
    #region    Variables
        [Header(" LiveOps")]
            float[] IO_Flt_PowerUpSpeedLimits = new float[]{ 0, 0 };
            public float[] PowerUpSpeedLimits => IO_Flt_PowerUpSpeedLimits;
            float[] IO_Flt_PowerUpLifeLimits  = new float[] { 0, 0 };
    public float[] PowerUpLifeLimits => IO_Flt_PowerUpLifeLimits;
        [Space(10)]
        [Header(" API")]
            int IO_Int_ClimateRegion = 0;
            public int ClimateRegion => IO_Int_ClimateRegion;
            [SerializeField] Climate _climate;
            private Climate I_Clim_Climate;
            [SerializeField] Animator[] _haystackAnimator;
            Animator[] I_Anim_A1_HaystackAnimator;
    [Space(10)]
        [Header(" Misc")]
            #region    Container
                [SerializeField] private Transform _powerUpContainer;
                private Transform I_Trfm_PowerUpContainer;
            #endregion Container
            #region    Async Wait
                TaskCompletionSource<bool> R_Bool_StartupCompleted; 
                TaskCompletionSource<bool> R_Bool_AllPlayersFinished; 
                TaskCompletionSource<bool> R_Bool_MasterStartupCompleted;

                TaskCompletionSource<bool> O_Bool_ClimateCompleted;
                TaskCompletionSource<bool> O_Bool_ClimateQuery;
                public TaskCompletionSource<bool> ClimatepCompleted => O_Bool_ClimateCompleted;
                int R_Int_PlayersRemaining;
            #endregion Async Wait
    #endregion Variables
    #region    Dictionaries
        // API: https://open-meteo.com/ //
            private static readonly Dictionary<string, (string City, float Lat, float Lon)> Dic_RegionCoords = new Dictionary<string, (string, float, float)>(StringComparer.OrdinalIgnoreCase)
            {
                { "us",   ("Ashburn, US East", 39.0438f, -77.4874f) },
                { "usw",  ("San Jose, US West", 37.3382f, -121.8863f) },
                { "ussc", ("Dallas, US South Central", 32.7767f, -96.7970f) },
                { "ca",   ("Montreal, Canada", 45.5017f, -73.5673f) },
                { "sa",   ("São Paulo, Brazil", -23.5505f, -46.6333f) },
                { "eu",   ("Amsterdam, Netherlands", 52.3676f, 4.9041f) },
                { "asia", ("Singapore", 1.3521f, 103.8198f) },
                { "jp",   ("Tokyo, Japan", 35.6762f, 139.6503f) },
                { "kr",   ("Seoul, South Korea", 37.5665f, 126.9780f) },
                { "in",   ("Chennai, India", 13.0827f, 80.2707f) },
                { "hk",   ("Hong Kong", 22.3193f, 114.1694f) },
                { "au",   ("Melbourne, Australia", -37.8136f, 144.9631f) },
                { "za",   ("Johannesburg, South Africa", -26.2041f, 28.0473f) },
                { "tr",   ("Istanbul, Turkey", 41.0082f, 28.9784f) },
                { "uae",  ("Dubai, UAE", 25.2048f, 55.2708f) }
            };
    #endregion Dictionaries
    #region    Methods
        #region    Unity Methods
            protected override void Awake()
            {
                // Singleton Operations //
                    base.Awake();
            }
            #region    Custom Package Transmission
                public override void OnEnable() => PhotonNetwork.AddCallbackTarget(this);
                public override void OnDisable() => PhotonNetwork.RemoveCallbackTarget(this);
            #endregion Custom Package Transmission
        #endregion Unity Methods
        #region    Override Methods
            public async override void OnStartUp()
            { 
                // Variables //
                    I_Clim_Climate = _climate;
                    I_Anim_A1_HaystackAnimator = _haystackAnimator;
                    I_Trfm_PowerUpContainer = _powerUpContainer;
                // Resume Base //
                    base.OnStartUp();
                // Scene dependant Behaviour //
                    switch (SceneManager.GetActiveScene().buildIndex) 
                    {
                        case 0:
                            // Menu Manager Communication - Change to Loading //
                                MasterManager.Instance.MenuManager.OpenMenu("LoadingMenu");
                        break;
                        case 1: // Level //
                            I_Trfm_PowerUpContainer.GetComponent<PowerUpContainer>().OnStartUp();
                            // Async Variables //
                                R_Bool_StartupCompleted = new TaskCompletionSource<bool>();
                                R_Bool_AllPlayersFinished = new TaskCompletionSource<bool>();
                                R_Bool_MasterStartupCompleted = new TaskCompletionSource<bool>();
                                R_Int_PlayersRemaining = PhotonNetwork.CurrentRoom.PlayerCount;
                            // Menu Manager Communication - Change to Loading //
                                MasterManager.Instance.MenuManager.OpenMenu("LoadingMenu");
                            // NetworkManager - PUN Network Code //
                                if (PhotonNetwork.IsMasterClient)
                                {
                                    // Master //
                                        // Remove Self From Countdown //
                                            ReduceCountdown();                                            
                                    // MenuManager - Switch Screen //
                                        // Async Await - Wait For "All Loads" //
                                            // Wait //
                                                bool Bool_Success = await R_Bool_AllPlayersFinished.Task;
                                            // Inform Completion //
                                                MasterWaitCompleted();
                                        // Proceed //
                                                MasterManager.Instance.StartUpProceed();

                                    Debug.Log("[Map Manager] Status: Master Generated Map");
                                }
                                else
                                { 
                                    LoadMap();
                                    // Clients //
                                        // Async Await - Wait For "Load" //
                                            // Wait //
                                                bool Bool_Success1 = await R_Bool_StartupCompleted.Task;
                                            // Inform Completion //
                                                ReduceClientLoadCounter();
                                        // Async Await - Wait For Master //
                                            // Wait //
                                                bool Bool_Success2 = await R_Bool_MasterStartupCompleted.Task;
                                            // Inform Completion //
                                                ReduceClientLoadCounter();
                                        // Proceed // 
                                                MasterManager.Instance.StartUpProceed();

                                    Debug.Log("[Map Manager] Status: Client Loaded Map");
                                }
                            // Character Colors //
                                MasterManager.Instance.MenuManager.OpenMenu("LoadingMenu");
                                #region    Custom Package Transmission
                                    MatchPacket MP_Packet = new MatchPacket
                                    {
                                        Color = CharacterManager.Instance.ColorIndex
                                    };
                                    SendMatchPacket(MP_Packet);
                                    Debug.Log("Send the color: "+ MP_Packet.Color + " / " + CharacterManager.Instance.ColorIndex);
                                #endregion Custom Package Transmission
                            // Weather //
                                // Get //
                                    O_Bool_ClimateQuery = new TaskCompletionSource<bool>();
                                    O_Bool_ClimateCompleted = new TaskCompletionSource<bool>();
                                    if (PhotonNetwork.IsMasterClient)
                                    {   
                                        FetchConnectedRegionClimate(); 
                                        bool Bool_Success1 = await O_Bool_ClimateQuery.Task;
                                        GetComponent<PhotonView>().RPC(nameof(RPC_InformClimateCompletion), RpcTarget.Others, IO_Int_ClimateRegion); 
                    
                                        bool Bool_Success2 = await O_Bool_ClimateCompleted.Task;
                                    }
                                    else
                                    {
                                        bool Bool_Success = await O_Bool_ClimateCompleted.Task;
                                        GetComponent<PhotonView>().RPC(nameof(RPC_InformClimateCompletion), RpcTarget.MasterClient, -1); 
                                    }
                                // Check //
                                    MasterManager.Instance.MenuManager.OpenMenu("HUD"); 
                                    switch (IO_Int_ClimateRegion)
                                    {
                                        // Cloudy //
                                            case 02: case 03:
                                                I_Clim_Climate.UpdateClimate(0);
                                            break;
                                        // Foggy //
                                            case 45: case 48:
                                                I_Clim_Climate.UpdateClimate(1);
                                            break;
                                        // Rainy //
                                            case 51: case 53: case 55: case 56: case 57: case 61: case 63: case 65: case 66: case 67: case 80: case 81: case 82: case 95: case 96: case 99:
                                                I_Clim_Climate.UpdateClimate(2);
                                            break;
                                        // Snowy //
                                            case 71: case 73: case 75: case 77: case 85: case 86:
                                                I_Clim_Climate.UpdateClimate(3);
                                            break;
                                        // Sunny //
                                            default:
                                                I_Clim_Climate.UpdateClimate(4);
                                            break;
                                    }
                            // Haystack //
                                I_Anim_A1_HaystackAnimator[0].speed = LiveOpsManager.Instance.IO_LOCD_Config.AnimationSpeed[10];
                                I_Anim_A1_HaystackAnimator[1].speed = LiveOpsManager.Instance.IO_LOCD_Config.AnimationSpeed[10];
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
                        break;
                        case 1: // Level //
                            I_Trfm_PowerUpContainer.GetComponent<PowerUpContainer>().OnFixedUpdate(Flt_FixedDT);
                        break;
                    }
            }
        #endregion Override Methods
        #region    Custom Methods
            #region    Regular Methods
                public void LiveOpsRequest(float[] FltA1_PowerUpSpeedLimits, float[] FltA1_PowerUpLifeLimits)
                {
                    IO_Flt_PowerUpSpeedLimits = FltA1_PowerUpSpeedLimits;
                    IO_Flt_PowerUpLifeLimits = FltA1_PowerUpLifeLimits;
                }
                public void LoadMap()
                {
                    #region    Spawn Map
                        R_Bool_StartupCompleted?.TrySetResult(true);
                    #endregion Spawn Map
                }
                public void ReduceCountdown() 
                {
                    R_Int_PlayersRemaining--;
                    if (R_Int_PlayersRemaining == 0) { R_Bool_AllPlayersFinished?.TrySetResult(true); }
                }
                public void MatserStartUpCompleted()
                {
                    R_Bool_MasterStartupCompleted?.TrySetResult(true);
                }
                public void ReduceClientLoadCounter()
                {
                    GetComponent<PhotonView>().RPC(nameof(RPC_ReduceClientLoadCounter), RpcTarget.MasterClient); 
                }
                public void MasterWaitCompleted()
                {
                    GetComponent<PhotonView>().RPC(nameof(RPC_MasterWaitCompleted), RpcTarget.All); 
                }
                public void UpdateAllMapManagers(Hashtable Hsh_MapKeys)
                {
                    GetComponent<PhotonView>().RPC(nameof(RPC_ForceMapUpdateToClients), RpcTarget.All, Hsh_MapKeys); 
                }
            #endregion Regular Methods
            #region    PUN          
                #region    RPC
                    #region    Await
                        [PunRPC]
                        private void RPC_ForceMapUpdateToClients(Hashtable Hsh_Properties)
                        {
                            if (!PhotonNetwork.IsMasterClient)
                            {                        
                                // Load Map //
                                    MasterManager.Instance.MapManager.LoadMap();
                                // MenuManager - Switch Screen //
                                    MasterManager.Instance.MenuManager.OpenMenu("HUD"); 
                            }
                        }
                        [PunRPC]
                        private void RPC_ReduceClientLoadCounter()
                        {
                            if (PhotonNetwork.IsMasterClient)
                            {
                                    MasterManager.Instance.MapManager.ReduceCountdown();     
                            }
                        }
                        [PunRPC]
                        private void RPC_MasterWaitCompleted()
                        {
                            if (!PhotonNetwork.IsMasterClient)
                            {
                                    MasterManager.Instance.MapManager.MatserStartUpCompleted();     
                            }
                        }
    
                        [PunRPC]
                        private void RPC_InformClimateCompletion(int Int_Index)
                        {
                            if (
                                    (!PhotonNetwork.IsMasterClient) || 
                                    (Int_Index != -1)
                                )
                                IO_Int_ClimateRegion = Int_Index;
                            O_Bool_ClimateCompleted?.TrySetResult(true);
                        }
                    #endregion Await 
                #endregion RPC
            #endregion PUN
            #region    API   
                [Serializable]
                private class OpenMeteoResponse
                {
                    public CurrentWeather current;
                }

                [Serializable]
                private class CurrentWeather
                {
                    public string time;
                    public float temperature_2m;
                    public int relative_humidity_2m;
                    public int weather_code;
                    public float wind_speed_10m;
                }

                public void FetchConnectedRegionClimate()
                {
                    // PhotonNetwork.CloudRegion returns e.g. "sa/*" or "us"
                    string Str_RawRegion = PhotonNetwork.CloudRegion ?? "sa";
                    string Str_RegionCode = Str_RawRegion.Split('/')[0].Trim();

                    if (Dic_RegionCoords.TryGetValue(Str_RegionCode, out var info))
                        StartCoroutine(GetWeatherCoroutine(Str_RegionCode, info.City, info.Lat, info.Lon));
                    else
    /* ! */             Debug.LogWarning($"Unknown PUN region code: {Str_RegionCode}");
                }

                private IEnumerator GetWeatherCoroutine(string code, string city, float lat, float lon)
                {
                    string Str_Url = string.Format(
                        CultureInfo.InvariantCulture,
                        "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&current=temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m",
                        lat, lon
                    );

                    using (UnityWebRequest request = UnityWebRequest.Get(Str_Url))
                    {
                        yield return request.SendWebRequest();

                        if (request.result == UnityWebRequest.Result.Success)
                        {
                            OpenMeteoResponse OMR_Data = JsonUtility.FromJson<OpenMeteoResponse>(request.downloadHandler.text);
                            IO_Int_ClimateRegion = OMR_Data.current.weather_code;
                            O_Bool_ClimateQuery?.TrySetResult(true);
                            Debug.Log($"[{code.ToUpper()} - {city}] Temp: {OMR_Data.current.temperature_2m:F1}°C | Humidity: {OMR_Data.current.relative_humidity_2m}% | Wind: {OMR_Data.current.wind_speed_10m:F1} km/h | WMO Code: {OMR_Data.current.weather_code}");
                        }
                        else
                        {
    /* ! */                 Debug.LogError($"Open-Meteo request failed: {request.error}");
                        }
                    }
                } 
            #endregion API 
            #region    Custom Package Transmission
                public void SendMatchPacket(MatchPacket MP_Packet, bool Bool_Reliable = true)
                {
                    RaiseEventOptions REO_Options = new RaiseEventOptions
                    {
                        Receivers = ReceiverGroup.Others // or ReceiverGroup.All / MasterClient
                    };

                    SendOptions SO_SendOptions = new SendOptions
                    {
                        Reliability = Bool_Reliable
                    };

                    PhotonNetwork.RaiseEvent(EVENT_MATCH_PACKET, MP_Packet, REO_Options, SO_SendOptions);
                }
                public void OnEvent(EventData ED_PhotonEvent)
                {
                    if (ED_PhotonEvent.Code != EVENT_MATCH_PACKET) return;

                    MatchPacket MP_Received = (MatchPacket) ED_PhotonEvent.CustomData;
                    CharacterManager.Instance.EnemyRecolor(MP_Received.Color);
                    Debug.Log("Recieved the color: "+ MP_Received.Color);
                }
            #endregion Custom Package Transmission
        #endregion Custom Methods   
    #endregion Methods
}
