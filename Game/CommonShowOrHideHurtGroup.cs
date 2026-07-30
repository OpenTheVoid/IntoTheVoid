// Decompiled with JetBrains decompiler
// Type: CommonShowOrHideHurtGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonShowOrHideHurtGroup : CommonComponentBase
{
  public SharedPBeUnit TargetUnit;
  public SharedPInt[] IDGroup;
  public SharedPInt ID;
  public SharedPBool Show;
  public SharedPFloat ShowTimer;

  public override void EditorInit()
  {
    this.ID = SharedPInt.Acquire();
    this.Show = SharedPBool.Acquire();
    this.ShowTimer = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.TargetUnit?.SafeSetReferenceID(uid);
    SharedPInt[] idGroup = this.IDGroup;
    if (idGroup != null)
      idGroup.SafeSetReferenceID(uid);
    this.ID?.SafeSetReferenceID(uid);
    this.Show?.SafeSetReferenceID(uid);
    this.ShowTimer?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonShowOrHideHurtGroup showOrHideHurtGroup = ReferencePool.Acquire<CommonShowOrHideHurtGroup>();
    showOrHideHurtGroup.TargetUnit = this.TargetUnit?.Copy();
    SharedPInt[] idGroup = this.IDGroup;
    showOrHideHurtGroup.IDGroup = idGroup != null ? idGroup.Copy() : (SharedPInt[]) null;
    showOrHideHurtGroup.ID = this.ID?.Copy();
    showOrHideHurtGroup.Show = this.Show?.Copy();
    showOrHideHurtGroup.ShowTimer = this.ShowTimer?.Copy();
    return (IComponent) showOrHideHurtGroup;
  }

  public override void Clear()
  {
    SharedPBeUnit targetUnit = this.TargetUnit;
    if (targetUnit != null)
      ((IReference) targetUnit).Release();
    SharedPInt[] idGroup = this.IDGroup;
    if (idGroup != null)
      idGroup.Release();
    SharedPInt id = this.ID;
    if (id != null)
      ((IReference) id).Release();
    SharedPBool show = this.Show;
    if (show != null)
      ((IReference) show).Release();
    SharedPFloat showTimer = this.ShowTimer;
    if (showTimer == null)
      return;
    ((IReference) showTimer).Release();
  }

  public override bool OnEnter()
  {
    if (this.TargetUnit == null || this.ID == null && this.IDGroup == null)
      return false;
    if (this.TargetUnit.Value is EnemyUnit enemyUnit)
    {
      BeAttachPointUnit[] attachPoints = enemyUnit.GetAttachPoints();
      if (attachPoints == null)
        return false;
      if (this.ID != null)
      {
        foreach (BeAttachPointUnit beAttachPointUnit1 in attachPoints)
        {
          if (beAttachPointUnit1 != null && beAttachPointUnit1.ExcelID == this.ID.Value)
          {
            BeAttachPointUnit beAttachPointUnit2 = beAttachPointUnit1;
            SharedPBool show = this.Show;
            int num = show != null ? (show.Value ? 1 : 0) : 0;
            SharedPFloat showTimer = this.ShowTimer;
            double autoHideTimer = showTimer != null ? (double) showTimer.Value : 0.0;
            beAttachPointUnit2.ShowOrHide(num != 0, (float) autoHideTimer);
            break;
          }
        }
      }
      if (this.IDGroup != null)
      {
        for (int index = 0; index < this.IDGroup.Length; ++index)
        {
          SharedPInt sharedPint = this.IDGroup[index];
          if (sharedPint != null)
          {
            int num1 = sharedPint.Value;
            foreach (BeAttachPointUnit beAttachPointUnit3 in attachPoints)
            {
              if (beAttachPointUnit3 != null && beAttachPointUnit3.ExcelID == num1)
              {
                BeAttachPointUnit beAttachPointUnit4 = beAttachPointUnit3;
                SharedPBool show = this.Show;
                int num2 = show != null ? (show.Value ? 1 : 0) : 0;
                SharedPFloat showTimer = this.ShowTimer;
                double autoHideTimer = showTimer != null ? (double) showTimer.Value : 0.0;
                beAttachPointUnit4.ShowOrHide(num2 != 0, (float) autoHideTimer);
              }
            }
          }
        }
      }
    }
    return true;
  }

  public override bool OnExit() => true;
}
