// Decompiled with JetBrains decompiler
// Type: ComponentAnimationData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ComponentAnimationData : 
  ICompAnimation,
  IDynamicReference,
  IDynamicCopy<ICompAnimation>,
  IReference
{
  public SharedPString parameters;
  public AnimatorParametersType parametersType;
  public SharedPFloat valueFloat;
  public SharedPBool valueBool;
  public SharedPInt valueInt;

  public void SafeSetReferenceID(int id)
  {
    this.parameters?.SafeSetReferenceID(id);
    this.valueFloat?.SafeSetReferenceID(id);
    this.valueBool?.SafeSetReferenceID(id);
    this.valueInt?.SafeSetReferenceID(id);
  }

  public ICompAnimation Copy()
  {
    return (ICompAnimation) new ComponentAnimationData()
    {
      parameters = this.parameters?.Copy(),
      parametersType = this.parametersType,
      valueFloat = this.valueFloat?.Copy(),
      valueBool = this.valueBool?.Copy(),
      valueInt = this.valueInt?.Copy()
    };
  }

  public void PlayAnimator(EntityUnit entity, Animator animator)
  {
    if ((UnityEngine.Object) animator == (UnityEngine.Object) null)
      return;
    switch (this.parametersType)
    {
      case AnimatorParametersType.Float:
        animator.SetFloat(this.parameters.Value, this.valueFloat.Value);
        break;
      case AnimatorParametersType.Bool:
        animator.SetBool(this.parameters.Value, this.valueBool.Value);
        break;
      case AnimatorParametersType.Int:
        animator.SetInteger(this.parameters.Value, this.valueInt.Value);
        break;
      case AnimatorParametersType.Trigger:
        animator.SetTrigger(this.parameters.Value);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public void Clear()
  {
    SharedPString parameters = this.parameters;
    if (parameters != null)
      ((IReference) parameters).Release();
    SharedPFloat valueFloat = this.valueFloat;
    if (valueFloat != null)
      ((IReference) valueFloat).Release();
    SharedPBool valueBool = this.valueBool;
    if (valueBool != null)
      ((IReference) valueBool).Release();
    SharedPInt valueInt = this.valueInt;
    if (valueInt == null)
      return;
    ((IReference) valueInt).Release();
  }
}
