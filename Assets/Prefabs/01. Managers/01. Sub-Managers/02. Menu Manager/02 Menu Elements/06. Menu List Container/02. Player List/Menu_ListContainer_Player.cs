using Photon.Realtime;
using Photon.Pun;
using System.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class MenuListContainerPlayer : BaseMenuListContainer
{
    #region    Variables
        [Header("Player List Container Settings")]
            [SerializeField] MenuListElementPlayer _prefab;
            MenuListElementPlayer Ctm_MLEP_Prefab;
            int[] Int_A1_ColorIndexes = new int[] { 0, 0 };
            public int[] ColorIndexes => Int_A1_ColorIndexes;
    #endregion Variables
    #region    Methods
        #region    Unity Methods
            protected override void Awake()
            {
                // Resume Base //
                    base.Awake();
                // Variables //
                    Ctm_MLEP_Prefab = _prefab;
            }
            protected override void OnValidate()
            {
                // Resume Base //
                    base.OnValidate();
                // Variables //
            }
        #endregion Unity Methods
        #region    Override Methods
            protected override void SetListVariables(List<object> Lst_Obj_Input)
            {
                I_Lst_Obj_List = Lst_Obj_Input;
            }
            public override void SetList(List<object> Lst_Obj_Input = null)
            {
                SetListVariables(Lst_Obj_Input);
                base.SetList(Lst_Obj_Input);
            }
            public override BaseMenuListElement SetUpElement(object Obj_Element) 
            { 
                // Variables //
                    MenuListElementPlayer Ctm_MLEP_Temp = Instantiate(Ctm_MLEP_Prefab, this.gameObject.transform);
                    string Str_Temp = (string) Obj_Element;
                // Add //
                    Ctm_MLEP_Temp.SetUp(MasterContainer.gameObject, Str_Temp);
                    return Ctm_MLEP_Temp;
            }

            public void UpdateColorIndex(int[] Int_A1_Index)
            {
                Int_A1_ColorIndexes[Int_A1_Index[0]] = Int_A1_Index[1];
                GetComponent<PhotonView>().RPC(nameof(RPC_UpdateColorIndex), RpcTarget.Others, Int_A1_Index[1]); 
            }
            [PunRPC]
            public void RPC_UpdateColorIndex(int Int_Index)
            {
                transform.GetChild((PhotonNetwork.IsMasterClient) ? 1 : 0).gameObject.GetComponent<MenuListElementPlayer>().UpdateColorIndex(Int_Index);
            }

            public void SetAllColors()
            {
                GetComponent<PhotonView>().RPC(nameof(RPC_SetAllColors), RpcTarget.All); 
            }
            [PunRPC]
            public void RPC_SetAllColors()
            {
                Transform Tfrm_Parent = this.transform;
                int Int_Master = CharacterManager.Instance.ColorIndex;
                    Tfrm_Parent.GetChild(0).gameObject.GetComponent<MenuListElementPlayer>().Button.image.color = (Tfrm_Parent.GetChild(0).gameObject.GetComponent<MenuListElementPlayer>().ColorIndex != -1) ?
                                                                                                                    (CharacterManager.Instance.Colors[Tfrm_Parent.GetChild(0).gameObject.GetComponent<MenuListElementPlayer>().ColorIndex]) :
                                                                                                                    Color.black;
                if (Tfrm_Parent.childCount > 1)
                {
                    Tfrm_Parent.GetChild(1).gameObject.GetComponent<MenuListElementPlayer>().Button.image.color = (Tfrm_Parent.GetChild(1).gameObject.GetComponent<MenuListElementPlayer>().ColorIndex != -1) ?
                                                                                                                    (CharacterManager.Instance.Colors[Tfrm_Parent.GetChild(1).gameObject.GetComponent<MenuListElementPlayer>().ColorIndex]) :
                                                                                                                    Color.black;
            
Debug.Log("F: " + Tfrm_Parent.GetChild(0).gameObject.GetComponent<MenuListElementPlayer>().ColorIndex + " / " + Tfrm_Parent.GetChild(1).gameObject.GetComponent<MenuListElementPlayer>().ColorIndex);
                }
                else
                {
Debug.Log("F: " + Tfrm_Parent.GetChild(0).gameObject.GetComponent<MenuListElementPlayer>().ColorIndex + " / -1");
                }
            }
        #endregion Override Methods
    #endregion Methods
}
