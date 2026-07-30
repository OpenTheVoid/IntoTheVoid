// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ColorPicker.ColorImage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions.ColorPicker;

[RequireComponent(typeof (Image))]
public class ColorImage : MonoBehaviour
{
  public ColorPickerControl picker;
  private Image image;

  private void Awake()
  {
    this.image = this.GetComponent<Image>();
    this.picker.onValueChanged.AddListener(new UnityAction<Color>(this.ColorChanged));
  }

  private void OnDestroy()
  {
    this.picker.onValueChanged.RemoveListener(new UnityAction<Color>(this.ColorChanged));
  }

  private void ColorChanged(Color newColor) => this.image.color = newColor;
}
