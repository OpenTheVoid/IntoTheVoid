// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ColorPicker.SVBoxSlider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions.ColorPicker;

[RequireComponent(typeof (BoxSlider), typeof (RawImage))]
[ExecuteInEditMode]
public class SVBoxSlider : MonoBehaviour
{
  public ColorPickerControl picker;
  private BoxSlider slider;
  private RawImage image;
  private float lastH = -1f;
  private bool listen = true;

  public RectTransform RectTransform => this.transform as RectTransform;

  private void Awake()
  {
    this.slider = this.GetComponent<BoxSlider>();
    this.image = this.GetComponent<RawImage>();
    this.RegenerateSVTexture();
  }

  private void OnEnable()
  {
    if (!Application.isPlaying || !((Object) this.picker != (Object) null))
      return;
    this.slider.OnValueChanged.AddListener(new UnityAction<float, float>(this.SliderChanged));
    this.picker.onHSVChanged.AddListener(new UnityAction<float, float, float>(this.HSVChanged));
  }

  private void OnDisable()
  {
    if (!((Object) this.picker != (Object) null))
      return;
    this.slider.OnValueChanged.RemoveListener(new UnityAction<float, float>(this.SliderChanged));
    this.picker.onHSVChanged.RemoveListener(new UnityAction<float, float, float>(this.HSVChanged));
  }

  private void OnDestroy()
  {
    if (!((Object) this.image.texture != (Object) null))
      return;
    Object.DestroyImmediate((Object) this.image.texture);
  }

  private void SliderChanged(float saturation, float value)
  {
    if (this.listen)
    {
      this.picker.AssignColor(ColorValues.Saturation, saturation);
      this.picker.AssignColor(ColorValues.Value, value);
    }
    this.listen = true;
  }

  private void HSVChanged(float h, float s, float v)
  {
    if ((double) this.lastH != (double) h)
    {
      this.lastH = h;
      this.RegenerateSVTexture();
    }
    if ((double) s != (double) this.slider.NormalizedValueX)
    {
      this.listen = false;
      this.slider.NormalizedValueX = s;
    }
    if ((double) v == (double) this.slider.NormalizedValueY)
      return;
    this.listen = false;
    this.slider.NormalizedValueY = v;
  }

  private void RegenerateSVTexture()
  {
    double h = (Object) this.picker != (Object) null ? (double) this.picker.H * 360.0 : 0.0;
    if ((Object) this.image.texture != (Object) null)
      Object.DestroyImmediate((Object) this.image.texture);
    Texture2D texture2D1 = new Texture2D(100, 100);
    texture2D1.hideFlags = HideFlags.DontSave;
    Texture2D texture2D2 = texture2D1;
    for (int x = 0; x < 100; ++x)
    {
      Color32[] colors = new Color32[100];
      for (int index = 0; index < 100; ++index)
        colors[index] = (Color32) HSVUtil.ConvertHsvToRgb(h, (double) x / 100.0, (double) index / 100.0, 1f);
      texture2D2.SetPixels32(x, 0, 1, 100, colors);
    }
    texture2D2.Apply();
    this.image.texture = (Texture) texture2D2;
  }
}
