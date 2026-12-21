using Photon.Pun;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#region    Enumerators
    public enum E_MenuElementType
    {
        Null,
        InputFields,
        Scrollbars,
        Container,
        Labels,
        Buttons,
        ListContainer
    }
#endregion Enumerators
public class MenuManager : BaseManager<MenuManager>
{
    #region    Variables
        #region    Menu
            [SerializeField] private BaseMenuType[] _BaseMenuType;
            private BaseMenuType[] I_Ctm_Memt_A1_Menus;
            private BaseMenuType O_Ctm_Memt_Current;
            public BaseMenuType CurrentMenu => O_Ctm_Memt_Current;
            [SerializeField] private BaseMenuElement[] _localizableElements;
            private BaseMenuElement[] I_Ctm_BME_A1_LocalizableElements;
            private int Int_LanguajeIndex = 0;
            public int LanguajeIndex => Int_LanguajeIndex;
            [SerializeField] private Sprite[] _languageSprites;
            private Sprite[] Spr_LanguageSprites;
            [SerializeField] private UnityEngine.UI.Image _languageImage;
            private UnityEngine.UI.Image I_Image_Cillinder;
            [SerializeField] Transform _colorContaiiner;
            Transform Tfrm_ColorContaiiner;
    #endregion Menu
    #endregion Variables
    #region    Dictionaries
        private static readonly Dictionary<int, (string En, string Es)> Dic_Localization = new Dictionary<int, (string, string)>
        {
            // Loading //
                { 00, ("Loading..."    , "Cargando..."       ) },
            // Title //
                { 01, ("Cowboy Game"   , "Vaquero Game"      ) },
                { 02, ("Find Room"     , "Buscar Sala"       ) },
                { 03, ("Create Room"   , "Crear Sala"        ) },
                { 04, ("User Name:"    , "Nombre De Usuario:") },
                { 05, ("Username"      , "Usuario "          ) },
                { 06, ("Color:"        , "Color:"            ) },
                { 07, ("Language:"     , "Lenguaje:"         ) },
                { 08, ("Quit Game"     , "Salir Del Juego"   ) },
            // Find //
                { 09, ("Find Room"     , "Buscar Sala"       ) },
                { 10, ("Return"        , "Volver"            ) },
            // Create //
                { 11, ("Create Room"   , "Crear Sala"        ) },
                { 12, ("Room Name:"    , "Nombre De La Sala:") },
                { 13, ("Room Name"     , "Nombre De La Sala" ) },
                { 14, ("Create"        , "Crear"             ) },
                { 15, ("Return"        , "Volver"            ) },
            // Quit //
                { 16, ("Exit Game"     , "Salir Del Juego"   ) },
                { 17, ("Exit"          , "Salir"             ) },
                { 18, ("Return"        , "Volver"            ) },
            // Waiting //
                { 19, ("Waiting Room"  , "Sala De Espera"    ) },
                { 20, ("Room: "        , "Sala: "            ) },
                { 21, ("Leave Room"    , "Abandonar Sala"    ) },
                { 22, ("Start"         , "Empezar"           ) },
            // Pause //
                { 23, ("Leave Game"    , "Abandonar Juego"   ) },
                { 24, ("Return"        , "Volver"            ) },
                { 25, ("Main Menu"     , "Menu Principal"    ) },
            // HUD //
                { 26, ("Pause\r\n(Esc)", "Pausar\r\n(Esc)"   ) },
                { 27, ("Shoot = Left Mouse Button\r\nAir Horn = Middle Mouse Button\r\nReload = Right Mouse Button", "Disparar = Botón izquierdo (Mouse)\r\nBocina = Botón Medio (Mouse)\r\nRecargar = Botón derecho (Mouse)") }
        };
    #endregion Dictionaries
    #region    Methods
        #region    Unity Methods
            protected override void Awake()
            {
                // Singleton Operations //
                    base.Awake();
                // Variables //
                    I_Ctm_Memt_A1_Menus = _BaseMenuType;
                    I_Ctm_BME_A1_LocalizableElements = _localizableElements; 

                    Spr_LanguageSprites = _languageSprites;                    
                    I_Image_Cillinder = _languageImage;
                    
                    Tfrm_ColorContaiiner = _colorContaiiner;
            }

        #endregion Unity Methods
        #region    Override Methods
            #pragma warning disable CS1998
            public async override void OnStartUp()
            #pragma warning restore CS1998
            {
                // Resume Base //
                    base.OnStartUp();
                // Any Scene Behaviour //
                    this.gameObject.GetComponent<Canvas>().worldCamera = UnityEngine.Object.FindFirstObjectByType<Camera>();
                // Specific Scene Behaviour //
                    switch (SceneManager.GetActiveScene().buildIndex) 
                    {
                        case 0:
                            SetLocalization(Int_LanguajeIndex);
                            foreach (Transform Tfrm_Button in Tfrm_ColorContaiiner)
                                Tfrm_Button.GetComponent<MenuButtonColor>().OnStartUp();
                        break;
                        case 2: // Level //
                            // Transfer Map Bounds //
                        break;
                    }
            }
            public override void OnFixedUpdate(float Flt_FixedDT)
            {
                // Resume Base //
                    base.OnFixedUpdate(Flt_FixedDT);
                // Screen Resiza //
                    
            }
            public override void OnUpdate(float Flt_DT)
            {
                // Resume Base //
                    base.OnFixedUpdate(Flt_DT);
                // Screen Resiza //
                    if (O_Ctm_Memt_Current.MenuName == "HUD") ((MenuTypeHUD) O_Ctm_Memt_Current).OnUpdate(Flt_DT);
            }
        #endregion Override Methods
        #region    Custom Methods
            public void SetLocalization(int Int_Index1) 
            { 
                Int_LanguajeIndex = Int_Index1; 
                int Int_Index2 = 0;
                foreach (BaseMenuElement Ctm_BME_Elem in I_Ctm_BME_A1_LocalizableElements)
                {
                    Dic_Localization.TryGetValue(Int_Index2, out var Var_Info);
                    string Str_Text = (Int_LanguajeIndex) switch 
                                        {
                                            0 => Var_Info.En,   
                                            _ => Var_Info.Es,
                                        };
                    (
                        (Ctm_BME_Elem.Type) switch 
                        {
                            E_MenuElementType.InputFields   => Ctm_BME_Elem.GetComponent<BaseMenuInputField>(),   
                            E_MenuElementType.Container     => Ctm_BME_Elem.GetComponent<ElementMasterContainer>(),
                            E_MenuElementType.Labels        => Ctm_BME_Elem.GetComponent<BaseMenuLabel>(),
                            E_MenuElementType.Buttons       => Ctm_BME_Elem.GetComponent<BaseMenuButton>(),
                            E_MenuElementType.ListContainer => Ctm_BME_Elem.GetComponent<BaseMenuListContainer>(),
                            _                               => Ctm_BME_Elem.GetComponent<BaseMenuElement>(),
                        }
                    ).Overwrite(Str_Text);
                    Int_Index2++;
                }
                ((MenuTypeCreateRoom) GetMenuReference("CreateRoomMenu")).RoomNameField.Overwrite(PhotonNetwork.LocalPlayer.NickName);
                I_Image_Cillinder.sprite = Spr_LanguageSprites[Int_LanguajeIndex];
            }
            public string GetLocalizationText(int Int_Index)
            {
                Dic_Localization.TryGetValue(Int_Index, out var Var_Info);
                return (Int_LanguajeIndex) switch 
                       {
                           0 => Var_Info.En,   
                           _ => Var_Info.Es,
                       };
            }
            public BaseMenuType GetMenuReference(string Str_MenuName)
            {
                foreach (BaseMenuType Ctm_Memt_Menu in I_Ctm_Memt_A1_Menus)
                {
                    if (Ctm_Memt_Menu.MenuName == Str_MenuName) return Ctm_Memt_Menu;
                }
                return null;
            }
            public void OpenMenu(string Str_MenuName)
            {
                foreach (BaseMenuType Ctm_Memt_Menu in I_Ctm_Memt_A1_Menus)
                {
                    if (Ctm_Memt_Menu.MenuName == Str_MenuName) OpenMenu(Ctm_Memt_Menu);
                    else if (Ctm_Memt_Menu.IsOpen)              CloseMenu(Ctm_Memt_Menu);
                }
            }
            public void OpenMenu(BaseMenuType Ctm_MEmt_Menu)
            {

                foreach (BaseMenuType Ctm_Memt_MenuToClose in I_Ctm_Memt_A1_Menus)
                {
                    CloseMenu(Ctm_Memt_MenuToClose);
                }
                Ctm_MEmt_Menu.Open();
                O_Ctm_Memt_Current = Ctm_MEmt_Menu;
            }
            public void CloseMenu(BaseMenuType Ctm_MEmt_Menu)
            {
                Ctm_MEmt_Menu.Close();
            }
            public void QuitGame()
            {  
                #if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
                    return;
                #endif
                #pragma warning disable CS0162
                    Application.Quit();
                #pragma warning restore CS0162
            }
            public void SwitchScene(int Int_Index)
            {
                SceneManager.LoadScene(Int_Index);
            }
        #endregion Custom Methods
    #endregion Methods
}