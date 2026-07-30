// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.CharacterIconGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class CharacterIconGroup : MiniMapIconGroupBase
{
  private CharacterIconObject _iconObject;

  public override void Init()
  {
    this._iconObject = ReferencePool.Acquire<CharacterIconObject>();
    this._iconObject.Init((BeUnit) null, 61266112, this.iconContent);
  }

  public override void UnInit()
  {
    CharacterIconObject iconObject = this._iconObject;
    if (iconObject != null)
      ((IReference) iconObject).Release();
    this._iconObject = (CharacterIconObject) null;
  }

  public override int UpdateIcons(float scale, int count, Vector2 yRange)
  {
    if (this._iconObject == null)
      return count;
    float offsetAngle = this.root.eulerAngles.z - this.iconContent.eulerAngles.z;
    this._iconObject.UpdatePos(this._cachedCharacterPos, scale, this.maxWidth, this.maxHeight, offsetAngle);
    return count - 1;
  }

  protected override bool ShowCond(BeUnit beUnit, Vector2 yRange) => true;
}
