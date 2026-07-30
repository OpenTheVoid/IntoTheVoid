// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.EquipAssetExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class EquipAssetExample : ScriptableObject
{
  public EquipSystemExample.EquipType equipType;
  public Sprite sprite;
  public string description;
  public int yourStats;
}
