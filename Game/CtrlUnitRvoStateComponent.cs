// Decompiled with JetBrains decompiler
// Type: CtrlUnitRvoStateComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CtrlUnitRvoStateComponent : BuffComponentBase
{
  public SharedPBeUnit m_CtrlUnit;
  public SharedPBool m_OpenOrClose;

  public override void OnAwake(int uid)
  {
    this.m_CtrlUnit?.SafeSetReferenceID(uid);
    this.m_OpenOrClose?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CtrlUnitRvoStateComponent rvoStateComponent = ReferencePool.Acquire<CtrlUnitRvoStateComponent>();
    rvoStateComponent.m_CtrlUnit = this.m_CtrlUnit?.Copy();
    rvoStateComponent.m_OpenOrClose = this.m_OpenOrClose?.Copy();
    return (IComponent) rvoStateComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit ctrlUnit = this.m_CtrlUnit;
    if (ctrlUnit != null)
      ((IReference) ctrlUnit).Release();
    SharedPBool openOrClose = this.m_OpenOrClose;
    if (openOrClose == null)
      return;
    ((IReference) openOrClose).Release();
  }

  public override bool OnEnter()
  {
    if ((this.m_CtrlUnit?.Value ?? this.m_BuffTargetObj.beUnit) is BeAIUnit beAiUnit)
    {
      BeAIObject beObject = beAiUnit.beObject;
      SharedPBool openOrClose = this.m_OpenOrClose;
      int num = openOrClose != null ? (openOrClose.Value ? 1 : 0) : 0;
      beObject.ChangeRvoState(num != 0);
    }
    return true;
  }

  public override bool OnExit() => true;
}
