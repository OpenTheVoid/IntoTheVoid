// Decompiled with JetBrains decompiler
// Type: ColorHueBoard
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class ColorHueBoard : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IDragHandler
{
  private Texture2D tex2d;
  private RawImage ri;
  private Image circleImg;
  private int TexPixelLength = 600;
  private int TexPixelHeight = 600;
  private Texture2D tex2dSlider;
  private RawImage imgSlider;
  private Image imgSliderHandle;
  private int sliderPixelHeight = 600;
  private int sliderPixelLength = 40;
  private RectTransform rt;
  public RectTransform circleRect;
  public Slider valueSlider;
  private Action<Color> changeHander;
  private Action<Color> OnColorChanged;
  private Color[,] arrayColor;
  private Color[] arrayColorSlider;

  public void AddColorChangedHander(Action<Color> cb)
  {
    this.changeHander = cb;
    this.OnColorChanged += this.changeHander;
  }

  public void ClearColorChangedHander()
  {
    if (this.changeHander == null)
      return;
    this.OnColorChanged -= this.changeHander;
    this.changeHander = (Action<Color>) null;
  }

  private void Awake()
  {
    this.ri = this.GetComponent<RawImage>();
    this.rt = this.GetComponent<RectTransform>();
    this.TexPixelLength = (int) this.rt.sizeDelta.x;
    this.TexPixelHeight = (int) this.rt.sizeDelta.y;
    this.arrayColor = new Color[this.TexPixelHeight, this.TexPixelLength];
    this.circleRect = this.transform.Find("img_cursor").GetComponent<RectTransform>();
    this.circleImg = this.circleRect.GetComponent<Image>();
    this.tex2d = new Texture2D(this.TexPixelLength, this.TexPixelHeight, TextureFormat.RGB24, true);
    this.ri.texture = (Texture) this.tex2d;
    this.ri.texture.wrapMode = TextureWrapMode.Clamp;
    this.imgSlider = this.valueSlider.transform.FindChildComponent<RawImage>("Background");
    this.imgSliderHandle = this.valueSlider.transform.FindChildComponent<Image>("Handle Slide Area/Handle");
    this.sliderPixelHeight = (int) this.imgSlider.rectTransform.sizeDelta.y;
    this.sliderPixelLength = (int) this.imgSlider.rectTransform.sizeDelta.x;
    this.tex2dSlider = new Texture2D(this.sliderPixelLength, this.sliderPixelHeight, TextureFormat.RGB24, true);
    this.imgSlider.texture = (Texture) this.tex2dSlider;
    this.imgSlider.texture.wrapMode = TextureWrapMode.Clamp;
    this.arrayColorSlider = new Color[this.sliderPixelHeight];
    this.valueSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnSlierChanged));
    this.SetColorPanel();
  }

  public void InitDefaultClr(Color clr)
  {
    float H;
    float S;
    float V;
    Color.RGBToHSV(clr, out H, out S, out V);
    int y1 = (int) ((double) S * (double) this.TexPixelLength) - 1;
    int y2 = (int) ((double) H * (double) this.TexPixelHeight) - 1;
    int x = math.max(0, y1);
    int y3 = math.max(0, y2);
    this.circleRect.anchoredPosition = new Vector2((float) x, (float) y3);
    this.circleImg.color = this.arrayColor[y3, x];
    this.valueSlider.SetValueWithoutNotify(1f - V);
    this.SetColorSlider(clr);
  }

  public void SetColorPanel()
  {
    this.tex2d.SetPixels(this.CalcArrayPixelColor());
    this.tex2d.Apply();
  }

  public void SetColorSlider(Color clr)
  {
    this.tex2dSlider.SetPixels(this.CalcArrayPixelValueColor(clr));
    this.tex2dSlider.Apply();
    this.imgSliderHandle.color = this.arrayColorSlider[math.min((int) ((double) this.sliderPixelHeight * (1.0 - (double) this.valueSlider.value)), this.sliderPixelHeight - 1)];
  }

  public Color[] CalcArrayPixelColor()
  {
    int texPixelHeight = this.TexPixelHeight;
    int texPixelLength = this.TexPixelLength;
    Color[] colorArray = new Color[texPixelHeight * texPixelLength];
    int index1 = 0;
    for (int index2 = 0; index2 < texPixelHeight; ++index2)
    {
      for (int index3 = 0; index3 < texPixelLength; ++index3)
      {
        colorArray[index1] = Color.HSVToRGB((float) index2 / (float) this.TexPixelHeight, (float) index3 / (float) this.TexPixelLength, 1f);
        this.arrayColor[index2, index3] = colorArray[index1];
        ++index1;
      }
    }
    return colorArray;
  }

  public Color[] CalcArrayPixelValueColor(Color clr)
  {
    Color[] colorArray = new Color[this.sliderPixelHeight * this.sliderPixelLength];
    int index1 = 0;
    for (int index2 = 0; index2 < this.sliderPixelHeight; ++index2)
    {
      for (int index3 = 0; index3 < this.sliderPixelLength; ++index3)
      {
        colorArray[index1] = Color.Lerp(Color.black, clr, (float) index2 / (float) this.sliderPixelHeight);
        this.arrayColorSlider[index2] = colorArray[index1];
        ++index1;
      }
    }
    return colorArray;
  }

  public Color GetColorByPosition(Vector2 pos)
  {
    return ((Texture2D) this.ri.texture).GetPixel((int) pos.x, (int) pos.y);
  }

  public Vector2 GetClampPosition(Vector2 touchPos)
  {
    Vector2 clampPosition = new Vector2(touchPos.x, touchPos.y);
    clampPosition.x = Mathf.Clamp(clampPosition.x, 1f / 1000f, this.rt.sizeDelta.x);
    clampPosition.y = Mathf.Clamp(clampPosition.y, 1f / 1000f, this.rt.sizeDelta.y);
    return clampPosition;
  }

  public void OnPointerClick(PointerEventData eventData) => this.OnChoosePixel(eventData);

  public void OnDrag(PointerEventData eventData) => this.OnChoosePixel(eventData);

  private void OnChoosePixel(PointerEventData eventData)
  {
    Vector3 worldPoint;
    if (RectTransformUtility.ScreenPointToWorldPointInRectangle(this.rt, eventData.position, eventData.pressEventCamera, out worldPoint))
      this.circleRect.position = worldPoint;
    this.circleRect.anchoredPosition = this.GetClampPosition(this.circleRect.anchoredPosition);
    Color colorByPosition = this.GetColorByPosition(this.circleRect.anchoredPosition);
    this.circleImg.color = colorByPosition;
    this.SetColorSlider(colorByPosition);
    float H;
    float S;
    Color.RGBToHSV(colorByPosition, out H, out S, out float _);
    float V = 1f - this.valueSlider.value;
    Color rgb = Color.HSVToRGB(H, S, V);
    Action<Color> onColorChanged = this.OnColorChanged;
    if (onColorChanged == null)
      return;
    onColorChanged(rgb);
  }

  private void OnSlierChanged(float value)
  {
    Color colorByPosition = this.GetColorByPosition(this.circleRect.anchoredPosition);
    this.imgSliderHandle.color = this.arrayColorSlider[math.min((int) ((double) this.sliderPixelHeight * (1.0 - (double) value)), this.sliderPixelHeight - 1)];
    float H = 0;
    ref float local1 = ref H;
    float S = 0;
    ref float local2 = ref S;
    float num = 0;
    ref float local3 = ref num;
    Color.RGBToHSV(colorByPosition, out local1, out local2, out local3);
    float V = 1f - this.valueSlider.value;
    Color rgb = Color.HSVToRGB(H, S, V);
    Action<Color> onColorChanged = this.OnColorChanged;
    if (onColorChanged == null)
      return;
    onColorChanged(rgb);
  }

  private void OnDestroy()
  {
    if (this.changeHander == null)
      return;
    this.OnColorChanged -= this.changeHander;
    this.changeHander = (Action<Color>) null;
  }
}
