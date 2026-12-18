using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Photon.Pun;
using Photon.Realtime;

public class MenuListElementPlayer : BaseMenuListElement
{
    #region    Variables
        [Space(10)]
        [Header("Room List Element Settings")]
            [SerializeField] BaseMenuLabel _label;
            protected static BaseMenuLabel I_BML_Element;
            [SerializeField] Button _button;
            protected static Button I_Btn_Button;
            public Button Button => I_Btn_Button;
            protected static string I_str_Value;
    #endregion Variables
    #region    Methods
        #region    Unity Methods
            protected override void Awake()
            {
                // Variables //
                    I_BML_Element = _label;
                    I_Btn_Button = _button;
                // Resume Base //
                    base.Awake();
            }
            protected override void OnValidate()
            {
                // Variables //
                    I_BML_Element = _label;
                // Resume Base //
                    base.OnValidate();
            }
        #endregion Unity Methods
        #region    Override Methods
            public override BaseMenuElement SetUp(GameObject GObj_Master, object Obj_Element)
            {   
                // Resume Base //
                    base.SetUp(GObj_Master, Obj_Element);
                // Appearance //
                    MasterContainer.AddNewElement(I_BML_Element);
                    if (CharacterManager.Instance != null)
                    {
                        if (!PhotonNetwork.IsMasterClient)
                            this.transform.parent.gameObject.GetComponent<MenuListContainerPlayer>().RequestMasterColorUpdate();
                        CharacterManager.Instance.ColorUpdate(-1);
                        //StartChangeColor();
                    }
                return this;
            }
            public override void SetMasterContainer(GameObject GObj_Master) 
            {
                // Variables //
                    MasterContainer = GObj_Master.GetComponent<ElementMasterContainer>();
                    I_BML_Element = _label;
                // Set Master //
                    I_BML_Element.SetMasterContainer(GObj_Master);
            }
            public override void RedrawElement()
            {
                // Variables //
                    I_BML_Element = _label;
                // Resume Base //
                    base.RedrawElement();
                // Redraw //
                    I_BML_Element.RedrawElement();
                    I_BML_Element.SetColor(I_Clr_A1_Font[0], I_Clr_A1_Font[1]);
            }
            public override void Overwrite(string Str_Input)
            {
                I_BML_Element.Overwrite(Str_Input);
            }
            public override void SetColor(Color Clr_ColorA, Color Clr_ColorB, Color Clr_ColorC = new Color()) // A: Background, B: Placeholder, C: Text //
            {
                I_BML_Element.SetColor(Clr_ColorA, Clr_ColorB);
            }
            public override void RemoveElement()
            {
                MasterContainer.RemoveElement(I_BML_Element);
            }
            protected override void SetElementText(object Obj_Element)
            {
                Overwrite((string)Obj_Element);
                I_str_Value = (string)Obj_Element;
            }
        #endregion Override Methods
        #region    Custom Methods
            public void StartChangeColor()
            {
                this.transform.parent.gameObject.GetComponent<MenuListContainerPlayer>().StartChangeColor();
            }
            public void ChangeColor(int Int_Other)
            {
                int Int_Self = CharacterManager.Instance.ColorIndex;

                if (CharacterManager.Instance != null)
                {
Debug.Log("A: "+ Int_Self);
                    // Next //
Debug.Log("1)"+(Int_Self+1)+" == "+(Int_Other));
                        if (Int_Self +1 == Int_Other)
{
Debug.Log("   B: "+ (Int_Self+2));
                            CharacterManager.Instance.ColorUpdate(Int_Self+2);
}
                        else
{
Debug.Log(   "C: "+ (Int_Self+1));
                            CharacterManager.Instance.ColorUpdate(Int_Self+1);
}
                    // Out Of Bounds //
Debug.Log("2)" + (Int_Self+1)+" >= "+(CharacterManager.Instance.Colors.Length));
                        if (Int_Self+1 >= CharacterManager.Instance.Colors.Length)
{ 
Debug.Log("   2.1) 0 >= "+(Int_Other));
                            if (0 >= Int_Other)
{
Debug.Log("      D: "+ 0);
                                CharacterManager.Instance.ColorUpdate(0);
}
                            else
{
Debug.Log("      E: "+ 1);
                                CharacterManager.Instance.ColorUpdate(1);
}      
}
                    // Color Update //  
                        SetAllColors(Int_Other); 
                }
            }
            public void SetAllColors(int Int_Other)
            {
                Transform Tfrm_Parent = this.transform;
                int Int_Self = CharacterManager.Instance.ColorIndex;
Debug.Log("F: " + Int_Self + " / " + Int_Other);
                    Tfrm_Parent.GetChild(0).gameObject.GetComponent<MenuListElementPlayer>().Button.image.color = (PhotonNetwork.IsMasterClient) ?
                                                                                                                      (
                                                                                                                          (Int_Self != -1) ?
                                                                                                                              (CharacterManager.Instance.Colors[Int_Self]) :
                                                                                                                              (CharacterManager.Instance.Colors[0])
                                                                                                                      ) :
                                                                                                                      (
                                                                                                                          (Int_Other != -1) ?
                                                                                                                              (CharacterManager.Instance.Colors[Int_Other]) :
                                                                                                                              (CharacterManager.Instance.Colors[0])
                                                                                                                      );
                if (Tfrm_Parent.childCount > 1)
                {
                    this.transform.parent.gameObject.GetComponent<MenuListContainerPlayer>().RequestMasterColorUpdate();
                    Tfrm_Parent.GetChild(1).gameObject.GetComponent<MenuListElementPlayer>().Button.image.color = (PhotonNetwork.IsMasterClient) ?
                                                                                                                      (
                                                                                                                          (Int_Other != -1) ?
                                                                                                                              (CharacterManager.Instance.Colors[Int_Other]) :
                                                                                                                              (CharacterManager.Instance.Colors[0])
                                                                                                                      ) :
                                                                                                                      (
                                                                                                                          (Int_Self != -1) ?
                                                                                                                              (CharacterManager.Instance.Colors[Int_Self]) :
                                                                                                                              (CharacterManager.Instance.Colors[0])
                                                                                                                      );
                }
            }
        #endregion Custom Methods
    #endregion Methods
}
