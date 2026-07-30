// Decompiled with JetBrains decompiler
// Type: BeforeAddBuffModifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;

#nullable disable
public class BeforeAddBuffModifier : BuffComponentBase
{
  public SharedPInt m_AddLayer;
  public SharedPInt m_SetLayer;

  public override void OnAwake(int uid)
  {
    this.m_AddLayer?.SafeSetReferenceID(uid);
    this.m_SetLayer?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BeforeAddBuffModifier beforeAddBuffModifier = ReferencePool.Acquire<BeforeAddBuffModifier>();
    beforeAddBuffModifier.m_AddLayer = this.m_AddLayer?.Copy();
    beforeAddBuffModifier.m_SetLayer = this.m_SetLayer?.Copy();
    return (IComponent) beforeAddBuffModifier;
  }

  public override void Clear()
  {
    SharedPInt addLayer = this.m_AddLayer;
    if (addLayer != null)
      ((IReference) addLayer).Release();
    SharedPInt setLayer = this.m_SetLayer;
    if (setLayer == null)
      return;
    ((IReference) setLayer).Release();
  }

  public override bool OnEnter()
  {
    this.m_BuffTarget.AddBeforeAddBuffModifier(new Action<BuffUnit>(this.BuffModifier));
    return true;
  }

  public override bool OnExit()
  {
    this.m_BuffTarget.RemoveBeforeAddBuffModifier(new Action<BuffUnit>(this.BuffModifier));
    return true;
  }

  private void BuffModifier(BuffUnit buff)
  {
    if (this.m_AddLayer != null)
      buff.buffLayer += this.m_AddLayer.Value;
    if (this.m_SetLayer == null)
      return;
    buff.buffLayer = this.m_SetLayer.Value;
  }
}
