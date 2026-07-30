// Decompiled with JetBrains decompiler
// Type: CameraPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CameraPos : 
  IEffectStartPos,
  IDynamicReference,
  IDynamicCopy<IEffectStartPos>,
  IReference
{
  public Vector3 GetEffectPos(ComponentData componentData, ref Vector3 offsetPos)
  {
    if ((Object) Singleton<CameraManager>.instance.MainCamera != (Object) null)
      return Singleton<CameraManager>.instance.MainCamera.transform.position;
    LogManager.LogError($"@策划 {componentData.OwnerExcelID} 特效动态位置配置不能为Null");
    return Vector3.zero;
  }

  public GameObject GetFollowObj(ComponentData componentData)
  {
    if (!((Object) Singleton<CameraManager>.instance.MainCamera == (Object) null))
      return Singleton<CameraManager>.instance.MainCamera.gameObject;
    LogManager.LogError($"{componentData.OwnerExcelID} 获取不到特效相机位置");
    return (GameObject) null;
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    return (Object) Singleton<CameraManager>.instance.MainCamera != (Object) null;
  }

  public BeUnit GetFollowUnit(ComponentData componentData) => (BeUnit) null;

  public Vector3 GetFollowScale(ComponentData componentData) => Vector3.one;

  public void SafeSetReferenceID(int uid)
  {
  }

  public IEffectStartPos Copy() => (IEffectStartPos) ReferencePool.Acquire<CameraPos>();

  public void Clear()
  {
  }
}
