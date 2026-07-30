// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ViewToggleItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class ViewToggleItem : MonoBehaviour
{
  public Image Image;
  public Text Text;
  private Color ActiveColor = new Color(0.949f, 0.294f, 0.086f);
  private Color DeactiveColor = new Color(0.616f, 0.616f, 0.616f);
  private Toggle _toggle;

  private void Start()
  {
    this._toggle = this.GetComponent<Toggle>();
    this._toggle.onValueChanged.AddListener(new UnityAction<bool>(this.onValueChanged));
    this.onValueChanged(this._toggle.isOn);
  }

  private void onValueChanged(bool active)
  {
    if (active)
    {
      this.Text.color = this.ActiveColor;
      this.Image.color = this.ActiveColor;
    }
    else
    {
      this.Text.color = this.DeactiveColor;
      this.Image.color = this.DeactiveColor;
    }
  }
}
