// Decompiled with JetBrains decompiler
// Type: DynamicPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class DynamicPos : 
  IEffectStartPos,
  IDynamicReference,
  IDynamicCopy<IEffectStartPos>,
  IReference
{
  public SharedPVector3 dynamicPos;

  public void SafeSetReferenceID(int uid) => this.dynamicPos?.SafeSetReferenceID(uid);

  public IEffectStartPos Copy()
  {
    DynamicPos dynamicPos = ReferencePool.Acquire<DynamicPos>();
    dynamicPos.dynamicPos = this.dynamicPos?.Copy();
    return (IEffectStartPos) dynamicPos;
  }

  public void Clear()
  {
    SharedPVector3 dynamicPos = this.dynamicPos;
    if (dynamicPos == null)
      return;
    ((IReference) dynamicPos).Release();
  }

  public Vector3 GetEffectPos(ComponentData componentData, ref Vector3 offsetPos)
  {
    if (this.dynamicPos != null)
      return this.dynamicPos.GetValue(componentData.UID);
    LogManager.LogError($"@策划 {componentData.OwnerExcelID} 特效动态位置配置不能为Null");
    return Vector3.zero;
  }

  public GameObject GetFollowObj(ComponentData componentData)
  {
    LogManager.LogError($"@策划 {componentData.OwnerExcelID} 动态位置无法做跟随需求");
    return (GameObject) null;
  }

  public bool CheckIsValid(ComponentData componentData) => this.dynamicPos != null;

  public BeUnit GetFollowUnit(ComponentData componentData) => (BeUnit) null;

  public Vector3 GetFollowScale(ComponentData componentData) => Vector3.one;
}
