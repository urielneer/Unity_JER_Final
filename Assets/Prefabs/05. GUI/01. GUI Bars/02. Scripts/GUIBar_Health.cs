using UnityEngine;

public class GUIBar_Health : GUIBar
{
    #region    Variables
        private int R_Int_MovementSpeedIndex = 0;
        private bool Bool_IsDead;
        public bool IsDead => Bool_IsDead;
        private bool Bool_IsDamaged;
        public bool IsDamaged => Bool_IsDamaged;
        private bool Bool_IsHealing;
        public bool IsHealing => Bool_IsHealing;
    #endregion Variables
    #region    Methods
        #region    Unity Methods
            protected override void Awake()
            {
                base.Awake();
            }
        #endregion Unity Methods
        #region    Override Methods
            #pragma warning disable CS1998
            public async override void OnStartUp()
            #pragma warning restore CS1998
            {
                I_Flt_Max = MasterManager.Instance.LiveOpsManager.IO_LOCD_Config.MaxHealth;
                R_Flt_Current = I_Flt_Max;
                base.OnStartUp();
                ResetAnimBooleans(-1); // -1: None / 0: IsDamaged / 1: IsDead / 2: IsHealing / 3: ??? //
                UpdateAnimator();
                // Variables //
            }
            #pragma warning disable CS1998
            public async override void OnUpdate(float Flt_DT)
            #pragma warning restore CS1998
            {
                base.OnUpdate(Flt_DT);
            }
        #endregion Override Methods
        #region    Custom Methods
            #region    Bar
                public override void Increase()
                {
                    base.Increase();
                    if (R_Flt_Current > 0)
                    {
                        R_Flt_Current += MasterManager.Instance.LiveOpsManager.IO_LOCD_Config.HealthRegen;
                        ResetAnimBooleans(2); // -1: None / 0: IsDamaged / 1: IsDead / 2: IsHealing / 3: ??? //
                    }
                    else
                        ResetAnimBooleans(1); // -1: None / 0: IsDamaged / 1: IsDead / 2: IsHealing / 3: ??? //
                     UpdateAnimator();
                }
                public override void Reduce()
                {
                    base.Reduce();
                    R_Flt_Current -= MasterManager.Instance.LiveOpsManager.IO_LOCD_Config.Damage;
                    if (R_Flt_Current > 0)
                        ResetAnimBooleans(0); // -1: None / 0: IsDamaged / 1: IsDead / 2: IsHealing / 3: ??? //
                    else
                    {
                        ResetAnimBooleans(1); // -1: None / 0: IsDamaged / 1: IsDead / 2: IsHealing / 3: ??? //
                        R_Flt_Current = 0;
                    }
                     UpdateAnimator();
                }
            #endregion Bar
            #region    Animation
                public override void AnimOver()
                {
                    // Player //
                        // Reset //
                            if (Bool_IsDead || Bool_IsHealing)
                                ((PlayerCharacter)(MasterManager.Instance.CharacterManager.OwnPlayer)).ResetAllFlags();
                        // Force Update //
                            if (Bool_IsDamaged || Bool_IsDead || Bool_IsHealing)
                                ((PlayerCharacter)(MasterManager.Instance.CharacterManager.OwnPlayer)).UpdateAnimator();
                    // Game Over //
                        if (R_Flt_Current == 0) 
                            { }
                    // GUI //
                        base.AnimOver();
                        ResetAnimBooleans(-1); // -1: None / 0: IsDamaged / 1: IsDead / 2: IsHealing / 3: ??? //
                        UpdateAnimator();
                }
                public override void ResetAnimBooleans(int Int_Input) // -1: None / 0: IsDamaged / 1: IsDead / 2: IsHealing / 3: ??? //
                {
                    Bool_IsDamaged = (Int_Input == 0) ?
                                        true : false;
                    Bool_IsDead    = (Int_Input == 1) ?
                                        true : false;
                    Bool_IsHealing = (Int_Input == 2) ?
                                        true : false;
                    R_Int_MovementSpeedIndex = 14 + Int_Input;
                }
                public override void UpdateAnimator()
                {
                    I_Anim_Bar = _animator;
                    I_Anim_Bar.SetBool("IsDamaged", Bool_IsDamaged);
                    I_Anim_Bar.SetBool("IsDead"   , Bool_IsDead);
                    I_Anim_Bar.SetBool("IsHealing", Bool_IsHealing);
                    base.UpdateAnimator();  
                    I_Anim_Bar.speed = LiveOpsManager.Instance.IO_LOCD_Config.AnimationSpeed[R_Int_MovementSpeedIndex];
                }
            #endregion Animation
        #endregion Custom Methods
    #endregion Methods
}
