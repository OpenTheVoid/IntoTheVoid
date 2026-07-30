// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.DropDownListItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityEngine.UI.Extensions;

[Serializable]
public class DropDownListItem
{
  [SerializeField]
  private string _caption;
  [SerializeField]
  private Sprite _image;
  [SerializeField]
  private bool _isDisabled;
  [SerializeField]
  private string _id;
  public Action OnSelect;
  internal Action OnUpdate;

  public string Caption
  {
    get => this._caption;
    set
    {
      this._caption = value;
      if (this.OnUpdate == null)
        return;
      this.OnUpdate();
    }
  }

  public Sprite Image
  {
    get => this._image;
    set
    {
      this._image = value;
      if (this.OnUpdate == null)
        return;
      this.OnUpdate();
    }
  }

  public bool IsDisabled
  {
    get => this._isDisabled;
    set
    {
      this._isDisabled = value;
      if (this.OnUpdate == null)
        return;
      this.OnUpdate();
    }
  }

  public string ID
  {
    get => this._id;
    set => this._id = value;
  }

  public DropDownListItem(
    string caption = "",
    string inId = "",
    Sprite image = null,
    bool disabled = false,
    Action onSelect = null)
  {
    this._caption = caption;
    this._image = image;
    this._id = inId;
    this._isDisabled = disabled;
    this.OnSelect = onSelect;
  }
}
