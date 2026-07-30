// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ColorPicker.ColorSampler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions.ColorPicker;

public class ColorSampler : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler,
  IDragHandler
{
  private Vector2 m_screenPos;
  [SerializeField]
  protected Button sampler;
  private RectTransform sampleRectTransform;
  [SerializeField]
  protected UnityEngine.UI.Outline samplerOutline;
  protected Texture2D screenCapture;
  public ColorChangedEvent oncolorSelected = new ColorChangedEvent();
  protected Color color;

  protected virtual void OnEnable()
  {
    this.screenCapture = ScreenCapture.CaptureScreenshotAsTexture();
    this.sampleRectTransform = this.sampler.GetComponent<RectTransform>();
    this.sampler.gameObject.SetActive(true);
    this.sampler.onClick.AddListener(new UnityAction(this.SelectColor));
  }

  protected virtual void OnDisable()
  {
    Object.Destroy((Object) this.screenCapture);
    this.sampler.gameObject.SetActive(false);
    this.sampler.onClick.RemoveListener(new UnityAction(this.SelectColor));
  }

  protected virtual void Update()
  {
    if ((Object) this.screenCapture == (Object) null)
      return;
    this.sampleRectTransform.position = (Vector3) this.m_screenPos;
    this.color = this.screenCapture.GetPixel((int) this.m_screenPos.x, (int) this.m_screenPos.y);
    this.HandleSamplerColoring();
  }

  protected virtual void HandleSamplerColoring()
  {
    this.sampler.image.color = this.color;
    if (!(bool) (Object) this.samplerOutline)
      return;
    this.samplerOutline.effectColor = Color.Lerp(Color.white, Color.black, (double) this.color.grayscale > 0.5 ? 1f : 0.0f) with
    {
      a = this.samplerOutline.effectColor.a
    };
  }

  protected virtual void SelectColor()
  {
    if (this.oncolorSelected != null)
      this.oncolorSelected.Invoke(this.color);
    this.enabled = false;
  }

  public void OnPointerDown(PointerEventData eventData) => this.m_screenPos = eventData.position;

  public void OnPointerUp(PointerEventData eventData) => this.m_screenPos = Vector2.zero;

  public void OnDrag(PointerEventData eventData) => this.m_screenPos = eventData.position;
}
