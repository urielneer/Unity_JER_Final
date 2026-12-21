using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuButtonColor : BaseMenuElement
{

    #region    Variables
        [Header("Base Button Settings")]
            [SerializeField] private Color[] _backgroundColor = { Color.black, Color.black };
            private Color[] I_Clr_A1_Background;
            [SerializeField] private bool _isActive;
            private bool R_BoolIsActive;
            [SerializeField] private int _index;
            private int R_Int_Index;
    #endregion Variables
    #region    Methods
    #region    Unity Methods
            protected override void Awake()
            {
                // Resume Base //
                    base.Awake();
                // Variables //
                    if (MenuManager.Instance != null)
                    {
                        if (MenuManager.Instance.CurrentMenu != null)
                            if ("TitleMenu" == MenuManager.Instance.CurrentMenu.MenuName)
                                SwitchStatus(_isActive);
                    }
            }
            protected override void OnValidate()
            {
                // Resume Base //
                    base.OnValidate();
                // Variables // 
                    if (MenuManager.Instance != null)
                    {
                        if (MenuManager.Instance.CurrentMenu != null)
                            if ("TitleMenu" == MenuManager.Instance.CurrentMenu.MenuName)
                                SwitchStatus(_isActive);
                    }
            }
            #pragma warning disable CS1998
            public async void OnStartUp()
            #pragma warning restore CS1998
            {
                // Variables //
                    if (MenuManager.Instance.CurrentMenu != null)
                        if ("TitleMenu" == MenuManager.Instance.CurrentMenu.MenuName)
                            SwitchStatus(R_BoolIsActive);
            }
        #endregion Unity Methods
        #region    Override Methods
            public override void Overwrite(string Str_Input = "ERROR") { }
            public override void RedrawElement()
            {
                // Resume Base //
                    base.RedrawElement();
                // Variables //
                    I_Clr_A1_Background = _backgroundColor;
                // Redraw //
                    if (I_Clr_A1_Background.Length > 0)
                    {
                        SetColor(R_BoolIsActive ? I_Clr_A1_Background[0] : I_Clr_A1_Background[1]);
                        this.GetComponent<RectTransform>().sizeDelta = (!R_BoolIsActive) ? new Vector2(70, 70) : new Vector2(80, 80);
                    }
            }
            public override void SetColor(Color Clr_ColorA, Color Clr_ColorB = new Color(), Color Clr_ColorC = new Color()) { this.gameObject.GetComponent<Image>().color = Clr_ColorA; }
            public void OverrideValues(Color Clr_ColorA, Color[] Clr_A1_ColorB) { I_Clr_A1_Background = Clr_A1_ColorB; }
        #endregion Override Methods
        #region    Custom Methods
            public void SwitchStatus(bool Bool_Input)
            {
                if (MenuManager.Instance.CurrentMenu != null)
                    if ("TitleMenu" == MenuManager.Instance.CurrentMenu.MenuName)
                    {
                        if (Bool_Input)
                            foreach (Transform Tfrm_Button in this.transform.parent.transform)
                                Tfrm_Button.GetComponent<MenuButtonColor>().ApplyStatus(false);
                        ApplyStatus(true);
                    }
            }
            public void ApplyStatus(bool Bool_Input)
            {
                R_Int_Index = _index;
                R_BoolIsActive = Bool_Input;
                RedrawElement();
                if (Bool_Input)
                {
                    if (CharacterManager.Instance != null)
                        CharacterManager.Instance.ColorUpdate(R_Int_Index);
                }
            }
            
        #endregion Custom Methods
    #endregion Methods
}
