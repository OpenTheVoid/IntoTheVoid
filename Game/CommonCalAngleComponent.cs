// Decompiled with JetBrains decompiler
// Type: CommonCalAngleComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonCalAngleComponent : CommonComponentBase
{
  public SharedPVector3 m_Dir1;
  public SharedPVector3 m_Dir2;
  public SharedPFloat m_MultiValue;
  public SharedPFloat R_Value;

  public override void OnAwake(int uid)
  {
    this.m_Dir1?.SafeSetReferenceID(uid);
    this.m_Dir2?.SafeSetReferenceID(uid);
    this.m_MultiValue?.SafeSetReferenceID(uid);
    this.R_Value?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCalAngleComponent calAngleComponent = ReferencePool.Acquire<CommonCalAngleComponent>();
    calAngleComponent.m_Dir1 = this.m_Dir1?.Copy();
    calAngleComponent.m_Dir2 = this.m_Dir2?.Copy();
    calAngleComponent.m_MultiValue = this.m_MultiValue?.Copy();
    calAngleComponent.R_Value = this.R_Value?.Copy();
    return (IComponent) calAngleComponent;
  }

  public override void Clear()
  {
    SharedPVector3 dir1 = this.m_Dir1;
    if (dir1 != null)
      ((IReference) dir1).Release();
    SharedPVector3 dir2 = this.m_Dir2;
    if (dir2 != null)
      ((IReference) dir2).Release();
    SharedPFloat multiValue = this.m_MultiValue;
    if (multiValue != null)
      ((IReference) multiValue).Release();
    SharedPFloat rValue = this.R_Value;
    if (rValue == null)
      return;
    ((IReference) rValue).Release();
  }

  public override bool OnEnter()
  {
    double num1 = (double) Vector3.Angle(this.m_Dir1.Value, this.m_Dir2.Value);
    SharedPFloat multiValue = this.m_MultiValue;
    double num2 = multiValue != null ? (double) multiValue.Value : 1.0;
    this.R_Value.SetValue((float) (num1 * num2));
    return true;
  }
}
