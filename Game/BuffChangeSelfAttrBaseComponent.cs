// Decompiled with JetBrains decompiler
// Type: BuffChangeSelfAttrBaseComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPSData;

#nullable disable
public class BuffChangeSelfAttrBaseComponent : BuffComponentBase
{
  public AttributeType m_BuffAddAttr;
  public SharedPFloat m_Value;
  private float oldValue;

  public override void EditorInit() => this.m_Value = SharedPFloat.Acquire();

  public override void OnAwake(int uid) => this.m_Value?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    BuffChangeSelfAttrBaseComponent attrBaseComponent = ReferencePool.Acquire<BuffChangeSelfAttrBaseComponent>();
    attrBaseComponent.m_BuffAddAttr = this.m_BuffAddAttr;
    attrBaseComponent.m_Value = this.m_Value?.Copy();
    return (IComponent) attrBaseComponent;
  }

  public override void Clear()
  {
    SharedPFloat reference = this.m_Value;
    if (reference == null)
      return;
    ((IReference) reference).Release();
  }

  public override bool OnEnter()
  {
    float num = this.m_Value.Value;
    if ((double) Math.Abs(this.oldValue - num) > 1.4012984643248171E-45)
      this.m_Buff.Target.GetBeUnit().SetAttrBaseValue(this.m_BuffAddAttr, num);
    return true;
  }

  public override bool OnExit() => true;
}
