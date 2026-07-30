// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.VolumeAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class VolumeAsset : SerializedScriptableObject
{
  [HideInInspector]
  public string ShowName;
  public int ID;
  public IVolumeLerp[] VolumeSettings;

  public void Invoke()
  {
    foreach (IVolumeLerp volumeSetting in this.VolumeSettings)
      volumeSetting.TakeEffect();
  }

  public void ForceRevert()
  {
    foreach (IVolumeLerp volumeSetting in this.VolumeSettings)
      volumeSetting.OnComplete();
  }
}
