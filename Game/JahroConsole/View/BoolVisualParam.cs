// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.BoolVisualParam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Registry;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class BoolVisualParam : BaseVisualParam
{
  public Image ImageOn;
  public Image ImageOff;
  private Toggle _toggle;

  public override void Init(string paramName, object defaultParam)
  {
    base.Init(paramName, defaultParam);
    this._toggle = this.GetComponentInChildren<Toggle>();
    this._toggle.onValueChanged.AddListener(new UnityAction<bool>(this.onValueChanged));
    this._toggle.isOn = defaultParam != null && TypesConverter.ToBool(defaultParam);
    this.onValueChanged(this._toggle.isOn);
  }

  public override object GetResult() => (object) this._toggle.isOn;

  private void onValueChanged(bool value)
  {
    this.ImageOn.gameObject.CustomActive(!value);
    this.ImageOff.gameObject.CustomActive(value);
  }
}
