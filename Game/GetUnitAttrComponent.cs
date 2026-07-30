// Decompiled with JetBrains decompiler
// Type: GetUnitAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetUnitAttrComponent : EntityComponentBase
{
  public SharedPVector3 m_VectorValue;
  public GetUnitAttrComponent.EntityMonoType m_Type;

  public override void EditorInit() => this.m_VectorValue = SharedPVector3.Acquire();

  public override void OnAwake(int uid) => this.m_VectorValue?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    GetUnitAttrComponent unitAttrComponent = ReferencePool.Acquire<GetUnitAttrComponent>();
    unitAttrComponent.m_Type = this.m_Type;
    unitAttrComponent.m_VectorValue = this.m_VectorValue?.Copy();
    return (IComponent) unitAttrComponent;
  }

  public override void Clear()
  {
    SharedPVector3 vectorValue = this.m_VectorValue;
    if (vectorValue == null)
      return;
    ((IReference) vectorValue).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Entity == null || (Object) this.m_Entity.beObject == (Object) null)
      return false;
    if (this.m_Type == GetUnitAttrComponent.EntityMonoType.Scale)
      this.m_VectorValue?.SetValue(this.m_Entity.beObject.transform.localScale);
    else if (this.m_Type == GetUnitAttrComponent.EntityMonoType.Euler)
      this.m_VectorValue?.SetValue(this.m_Entity.beObject.transform.localEulerAngles);
    return true;
  }

  public override bool OnExit() => true;

  public enum EntityMonoType : byte
  {
    Scale,
    Euler,
  }
}
