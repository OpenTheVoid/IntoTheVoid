// Decompiled with JetBrains decompiler
// Type: CharacterDissolveConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;

#nullable disable
[Serializable]
public class CharacterDissolveConfig : DissolveConfigBase
{
  public void StartWeaponDissolve(
    DissolveInteractionType disType,
    Action endAct = null,
    float timeScale = 1f,
    float changeTime = -1f)
  {
    if (!(this.skinRendererGroup is CharacterSkinRendererGroup skinRendererGroup))
      return;
    skinRendererGroup.StartWeaponDissolve((DissolveConfigBase) this);
  }
}
