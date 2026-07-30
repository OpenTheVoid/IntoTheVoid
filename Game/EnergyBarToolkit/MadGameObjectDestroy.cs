// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadGameObjectDestroy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public static class MadGameObjectDestroy
{
  public static void SafeDestroy(Object go)
  {
    if (!Application.isPlaying)
      return;
    Object.Destroy(go);
  }
}
