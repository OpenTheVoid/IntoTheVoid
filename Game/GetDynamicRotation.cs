// Decompiled with JetBrains decompiler
// Type: GetDynamicRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetDynamicRotation : 
  IEffectRotation,
  IDynamicReference,
  IDynamicCopy<IEffectRotation>,
  IReference
{
  public SharedPVector3 dynamicDirection;

  public Quaternion GetEffectRotation(ComponentData componentData)
  {
    if (this.dynamicDirection != null)
      return Quaternion.Euler(this.dynamicDirection.GetValue(componentData.UID));
    LogManager.LogError("动态转向 dynamicRot=null");
    return Quaternion.identity;
  }

  public bool CheckIsValid(ComponentData componentData) => this.dynamicDirection != null;

  public void SafeSetReferenceID(int uid) => this.dynamicDirection?.SafeSetReferenceID(uid);

  public IEffectRotation Copy()
  {
    GetDynamicRotation getDynamicRotation = ReferencePool.Acquire<GetDynamicRotation>();
    getDynamicRotation.dynamicDirection = this.dynamicDirection?.Copy();
    return (IEffectRotation) getDynamicRotation;
  }

  public void Clear()
  {
    SharedPVector3 dynamicDirection = this.dynamicDirection;
    if (dynamicDirection == null)
      return;
    ((IReference) dynamicDirection).Release();
  }
}
