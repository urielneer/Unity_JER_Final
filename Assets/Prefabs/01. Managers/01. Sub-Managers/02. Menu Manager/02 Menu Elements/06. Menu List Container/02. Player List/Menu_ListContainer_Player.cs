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
            int Int_TempOtherColor;
            TaskCompletionSource<bool> R_Bool_RequestCompleted;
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

            public void RequestMasterColorUpdate()
            {
                GetComponent<PhotonView>().RPC(nameof(RPC_UpdateMasterColorUpdate), RpcTarget.MasterClient); 
            }
            [PunRPC]
            private void RPC_UpdateMasterColorUpdate()
            {
                CharacterManager.Instance.ColorUpdate(CharacterManager.Instance.ColorIndex);
            }

            public void StartChangeColor()
            {
                GetComponent<PhotonView>().RPC(nameof(RPC_RequestEnemyColor), RpcTarget.Others); 
            }   
            [PunRPC]
            private void RPC_RequestEnemyColor()
            {
                GetComponent<PhotonView>().RPC(nameof(RPC_RecieveEnemyColor), RpcTarget.Others, CharacterManager.Instance.ColorIndex);
            }
            [PunRPC]
            private void RPC_RecieveEnemyColor(int Int_Input)
            {
                Int_TempOtherColor = Int_Input;
                this.transform.GetChild((PhotonNetwork.IsMasterClient) ? 1 : 0).gameObject.GetComponent<MenuListElementPlayer>().ChangeColor(Int_TempOtherColor);
            }
        #endregion Override Methods
    #endregion Methods
}
