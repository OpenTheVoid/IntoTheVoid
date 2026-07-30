// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ColorPicker.ColorPickerTester
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions.ColorPicker;

public class ColorPickerTester : MonoBehaviour
{
  public Renderer pickerRenderer;
  public ColorPickerControl picker;

  private void Awake() => this.pickerRenderer = this.GetComponent<Renderer>();

  private void Start()
  {
    this.picker.onValueChanged.AddListener((UnityAction<Color>) (color => this.pickerRenderer.material.color = color));
  }
}
