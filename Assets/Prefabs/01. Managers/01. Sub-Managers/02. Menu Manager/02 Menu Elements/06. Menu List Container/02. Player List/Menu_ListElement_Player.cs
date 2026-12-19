using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.RuleTile.TilingRuleOutput;
using Transform = UnityEngine.Transform;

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
            int Int_ColorIndex = 0;
            public int ColorIndex => Int_ColorIndex;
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
                        CharacterManager.Instance.ColorUpdate(-1);
Debug.Log(transform.GetSiblingIndex());
                    Int_ColorIndex = transform.parent.GetComponent<MenuListContainerPlayer>().ColorIndexes[0];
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
            public void UpdateColorIndex(int Int_Index)
            {   
                Int_ColorIndex = Int_Index; 
            }
            public void ChangeColor()
            {   
                // Variables //
                    Transform Tfrm_Master = null;
                    Transform Tfrm_Other = null;
                    int Int_Master = -1;
                    int Int_Other = -1;
                    int[] Int_A1_Indexes = {-1, -1}; // 0: Self | 1: Enemy //
                    if (transform.parent.transform.childCount > 1)
                    {
                        Tfrm_Master = transform.parent.transform.GetChild((PhotonNetwork.IsMasterClient) ? 0 : 1).transform;
                        Tfrm_Other = transform.parent.transform.GetChild((PhotonNetwork.IsMasterClient) ? 1 : 0).transform;
                        Int_Master = Tfrm_Master.gameObject.GetComponent<MenuListElementPlayer>().ColorIndex;
                        Int_Other = Tfrm_Other.gameObject.GetComponent<MenuListElementPlayer>().ColorIndex;
                    }
                    else
                    {
                        Tfrm_Master = this.transform;
                        Tfrm_Other = null;
                        Int_Master = Tfrm_Master.gameObject.GetComponent<MenuListElementPlayer>().ColorIndex;
                        Int_Other = -1;
                    }
                    if (PhotonNetwork.IsMasterClient)
                        Int_A1_Indexes = new int[] { Int_Master, Int_Other };
                    else
                        Int_A1_Indexes = new int[] { Int_Other, Int_Master };
                // Indexes //
                    if (CharacterManager.Instance != null)
                    {
    Debug.Log("A: "+ Int_A1_Indexes[0]);
                        // Next //
    Debug.Log("1)"+(Int_A1_Indexes[0] + 1)+" == "+(Int_A1_Indexes[1]));
                            if (Int_A1_Indexes[0] + 1 == Int_A1_Indexes[1])
    {
    Debug.Log("   B: "+ (Int_A1_Indexes[0] + 2));
                                Int_A1_Indexes[0] += 2;
    }
                            else
    {
    Debug.Log(   "C: "+ (Int_A1_Indexes[0] + 1));
                                Int_A1_Indexes[0] += 1;
    }
                        // Out Of Bounds //
    Debug.Log("2)" + (Int_A1_Indexes[0] + 1)+" >= "+(CharacterManager.Instance.Colors.Length));
                            if (Int_A1_Indexes[0] + 1 >= CharacterManager.Instance.Colors.Length)
    { 
    Debug.Log("   2.1) 0 >= "+(Int_A1_Indexes[1]));
                                if (0 >= Int_A1_Indexes[1])
    {
    Debug.Log("      D: "+ 0);
                                    Int_A1_Indexes[0] = 0;
    }
                                else
    {
    Debug.Log("      E: "+ 1);
                                    Int_A1_Indexes[0] = 1;
    }      
    }
                        transform.parent.transform.GetChild((PhotonNetwork.IsMasterClient) ? 0 : 1).gameObject.GetComponent<MenuListElementPlayer>().UpdateColorIndex(Int_A1_Indexes[0]);
                        transform.parent.GetComponent<MenuListContainerPlayer>().UpdateColorIndex(new int[] { transform.GetSiblingIndex(), Int_A1_Indexes[0] });
                        CharacterManager.Instance.ColorUpdate(Int_A1_Indexes[0]);
                    // Color Update //  
                        transform.parent.GetComponent<MenuListContainerPlayer>().SetAllColors(); 
                }
            }
        #endregion Custom Methods
    #endregion Methods
}
