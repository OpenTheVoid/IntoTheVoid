// Decompiled with JetBrains decompiler
// Type: TPS.Utility.AutoSizeText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace TPS.Utility;

public class AutoSizeText : MonoBehaviour
{
  public float maxWidth = 521f;
  public float widthOffset = 30f;
  public float heightOffset = 16.5f;
  private TextMeshProUGUI text;
  private RectTransform rectTransform;
  public bool isUpdate;

  private void Awake()
  {
    this.rectTransform = this.GetComponent<RectTransform>();
    this.text = this.GetComponentInChildren<TextMeshProUGUI>();
  }

  private void Update()
  {
    if (!this.isUpdate)
      return;
    this.TextAreaChange();
  }

  public void TextAreaChange()
  {
    if (!(bool) (Object) this.text || !(bool) (Object) this.rectTransform)
      return;
    this.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((double) this.text.preferredWidth < (double) this.maxWidth ? this.text.preferredWidth : this.maxWidth) + this.widthOffset);
    this.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, this.text.preferredHeight + this.heightOffset);
  }
}
