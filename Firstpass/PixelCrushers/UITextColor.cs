// Decompiled with JetBrains decompiler
// Type: PixelCrushers.UITextColor
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class UITextColor : MonoBehaviour
{
  public Color color;
  public Text text;
  private Color m_originalColor;

  private void Awake()
  {
    if ((Object) this.text == (Object) null)
      this.text = this.GetComponentInChildren<Text>();
    if (!((Object) this.text != (Object) null))
      return;
    this.m_originalColor = this.text.color;
  }

  public void ApplyColor()
  {
    if ((Object) this.text == (Object) null)
      return;
    this.m_originalColor = this.text.color;
    this.text.color = this.color;
  }

  public void UndoColor()
  {
    if ((Object) this.text == (Object) null)
      return;
    this.text.color = this.m_originalColor;
  }
}
