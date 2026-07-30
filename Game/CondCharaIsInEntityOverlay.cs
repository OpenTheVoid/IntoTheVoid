// Decompiled with JetBrains decompiler
// Type: CondCharaIsInEntityOverlay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CondCharaIsInEntityOverlay : ConditionBase
{
  public SharedPBool sucessClose = new SharedPBool();
  public SharedPBool levelClose = new SharedPBool();
  public CondCharaIsInEntityOverlay.CheckTriggerType targetType;

  public override void OnAwake(int uid)
  {
    base.OnAwake(uid);
    this.sucessClose?.SafeSetReferenceID(uid);
    this.levelClose?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    SharedPBool sucessClose = this.sucessClose;
    if (sucessClose != null)
      ((IReference) sucessClose).Release();
    SharedPBool levelClose = this.levelClose;
    if (levelClose == null)
      return;
    ((IReference) levelClose).Release();
  }

  public override IConditionComponent Copy()
  {
    CondCharaIsInEntityOverlay isInEntityOverlay = ReferencePool.Acquire<CondCharaIsInEntityOverlay>();
    isInEntityOverlay.sucessClose = this.sucessClose?.Copy();
    isInEntityOverlay.targetType = this.targetType;
    isInEntityOverlay.levelClose = this.levelClose?.Copy();
    return (IConditionComponent) isInEntityOverlay;
  }

  public override bool OnCondition() => true;

  public enum CheckTriggerType
  {
    OnEnter = 1,
    OnLeave = 2,
  }
}
