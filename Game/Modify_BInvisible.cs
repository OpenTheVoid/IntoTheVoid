// Decompiled with JetBrains decompiler
// Type: Modify_BInvisible
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class Modify_BInvisible : OnStateChangeTrigger
{
  protected BeUnit beUnit;
  private GrounderFBBIK footIK;

  protected override bool CurState => !this.beUnit.HasState(StateFlag.BInvisible);

  public virtual void Init(BeUnit beUnit)
  {
    this.beUnit = beUnit;
    this.footIK = beUnit.beObject.transform.GetComponentInChildren<GrounderFBBIK>();
  }

  public override void OnChange(bool curState)
  {
    this.beUnit.beObject.SetSkinInvisible(curState);
    if (!(bool) (Object) this.footIK)
      return;
    this.footIK.enabled = curState;
  }

  public override void Clear()
  {
    base.Clear();
    this.beUnit = (BeUnit) null;
    this.footIK = (GrounderFBBIK) null;
  }
}
