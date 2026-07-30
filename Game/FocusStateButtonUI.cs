// Decompiled with JetBrains decompiler
// Type: FocusStateButtonUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class FocusStateButtonUI : BaseUIObject
{
  private TouchButtonCDSpriteBase _skillCdSprite;
  private TouchButtonSpriteAnimator _spriteAnimator;
  private int _iconID;
  private List<Sprite> _sprite;

  public void Awake()
  {
    this._skillCdSprite = this.transform.GetComponentInChildren<TouchButtonCDSpriteBase>();
    this._spriteAnimator = this.transform.GetComponentInChildren<TouchButtonSpriteAnimator>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterUnit>("OnCharaShow", new Action<CharacterUnit>(this.OnCharaChange));
  }

  protected override void OnDestroy()
  {
    this._spriteAnimator.SetStateSprite(TouchButtonSpriteAnimator.ControlState.Neutral, (Sprite) null);
    this._spriteAnimator.SetStateSprite(TouchButtonSpriteAnimator.ControlState.Pressed, (Sprite) null);
    this._spriteAnimator = (TouchButtonSpriteAnimator) null;
    if (this._sprite != null)
    {
      for (int index = 0; index < this._sprite.Count; ++index)
      {
        if ((UnityEngine.Object) this._sprite[index] != (UnityEngine.Object) null)
          GameEntry.Resource.UnloadAsset((object) this._sprite[index]);
      }
      this._sprite = (List<Sprite>) null;
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterUnit>("OnCharaShow", new Action<CharacterUnit>(this.OnCharaChange));
  }

  private void OnCharaChange(CharacterUnit charaUnit)
  {
    if (charaUnit == null || charaUnit.weaponSht == null)
      return;
    this.SetIcon(charaUnit.weaponSht.FocusIcon);
  }

  private void SetIcon(int iconID)
  {
    if ((UnityEngine.Object) this._spriteAnimator == (UnityEngine.Object) null || this._iconID == iconID)
      return;
    string path = "";
    if (!ResourceSheetMananger.GetPath(iconID, ref path))
      return;
    this._iconID = iconID;
    ResourceManager.LoadIcon(AssetPathUtility.GetSpriteAsset(path), (CallBack<Sprite>) (sprite =>
    {
      this._spriteAnimator.SetStateSprite(TouchButtonSpriteAnimator.ControlState.Neutral, sprite);
      this._spriteAnimator.SetStateSprite(TouchButtonSpriteAnimator.ControlState.Pressed, sprite);
      if (!((UnityEngine.Object) sprite != (UnityEngine.Object) null))
        return;
      if (this._sprite == null)
        this._sprite = new List<Sprite>();
      this._sprite.Add(sprite);
    }));
  }
}
