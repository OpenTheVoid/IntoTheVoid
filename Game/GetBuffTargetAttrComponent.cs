// Decompiled with JetBrains decompiler
// Type: GetBuffTargetAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetBuffTargetAttrComponent : BuffComponentBase
{
  public SharedPVector3 m_VectorValue;
  public GetBuffTargetAttrComponent.EntityMonoType m_Type;

  public override void EditorInit() => this.m_VectorValue = SharedPVector3.Acquire();

  public override void OnAwake(int uid) => this.m_VectorValue?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    GetBuffTargetAttrComponent targetAttrComponent = ReferencePool.Acquire<GetBuffTargetAttrComponent>();
    targetAttrComponent.m_Type = this.m_Type;
    targetAttrComponent.m_VectorValue = this.m_VectorValue?.Copy();
    return (IComponent) targetAttrComponent;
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
    if (!(bool) (Object) this.m_BuffTargetObj)
      return false;
    if (this.m_Type == GetBuffTargetAttrComponent.EntityMonoType.Scale)
      this.m_VectorValue?.SetValue(this.m_BuffTargetObj.transform.localScale);
    else if (this.m_Type == GetBuffTargetAttrComponent.EntityMonoType.Euler)
      this.m_VectorValue?.SetValue(this.m_BuffTargetObj.transform.localEulerAngles);
    return true;
  }

  public override bool OnExit() => true;

  public enum EntityMonoType : byte
  {
    Scale,
    Euler,
  }
}
