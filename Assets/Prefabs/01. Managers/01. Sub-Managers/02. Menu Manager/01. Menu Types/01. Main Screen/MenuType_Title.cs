using TMPro;
using UnityEngine;
using System;
using System.Text.RegularExpressions;
using Photon.Pun;

public class MenuTypeTitle : BaseMenuType
{
    #region    Variables
        [Header("Create Room GUI Settings")]
            [SerializeField] MenuInputFieldTextOnly _name;
             MenuInputFieldTextOnly Ctm_BMIF_Name;
             public MenuInputFieldTextOnly Name => Ctm_BMIF_Name;
        #region    Manager-To-Manager Data
            private string O_Str_Name;
            public string RoomName => O_Str_Name;
            private byte O_Byte_Size;
            public byte RoomSize => O_Byte_Size;
            private int O_Int_Width;
            public int MapWidth => O_Int_Width;
            private int O_Int_Height;
            public int MapHeight => O_Int_Height;
        #endregion Manager-To-Manager Data
    #endregion Variables
    #region    Methods
        #region    Unity Methods
            protected override void Awake()
            {
                // Resume Base //
                    base.Awake();
                // Variables //
                    Ctm_BMIF_Name = _name;
            }
        #endregion Unity Methods
        #region    Custom Methods
            public void GetName(string Str_Input)
            {
                Ctm_BMIF_Name.Overwrite(Str_Input);
            }
            public void Update()
            {
                if (Ctm_BMIF_Name.GetComponent<TMP_InputField>().textComponent.text != O_Str_Name)
                {
                    string Str_Temp = Ctm_BMIF_Name.GetComponent<TMP_InputField>().textComponent.text;
                    Str_Temp = Regex.Replace(Str_Temp, @"[^\p{L}\s]", "");
               
                    O_Str_Name = Str_Temp;
                
                    if (CharacterManager.Instance != null)
                        CharacterManager.Instance.NameUpdate(O_Str_Name);
                }
            }
        #endregion Custom Methods
            #endregion Methods
}
