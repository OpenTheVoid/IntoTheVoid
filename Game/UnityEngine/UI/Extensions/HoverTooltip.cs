// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.HoverTooltip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/HoverTooltip")]
public class HoverTooltip : MonoBehaviour
{
  public int horizontalPadding;
  public int verticalPadding;
  public Text thisText;
  public HorizontalLayoutGroup hlG;
  public RectTransform bgImage;
  private Image bgImageSource;
  private bool firstUpdate;
  private bool inside;
  private RenderMode GUIMode;
  private Camera GUICamera;
  private Vector3 lowerLeft;
  private Vector3 upperRight;
  private float currentYScaleFactor;
  private float currentXScaleFactor;
  private float defaultYOffset;
  private float defaultXOffset;
  private float tooltipRealHeight;
  private float tooltipRealWidth;

  private void Start()
  {
    this.GUICamera = GameObject.Find("GUICamera").GetComponent<Camera>();
    this.GUIMode = this.transform.parent.parent.GetComponent<Canvas>().renderMode;
    this.bgImageSource = this.bgImage.GetComponent<Image>();
    this.inside = false;
    this.HideTooltipVisibility();
    this.transform.parent.gameObject.SetActive(false);
  }

  public void SetTooltip(string text)
  {
    this.NewTooltip();
    this.thisText.text = text;
    this.OnScreenSpaceCamera();
  }

  public void SetTooltip(string[] texts)
  {
    this.NewTooltip();
    string str = "";
    int num = 0;
    foreach (string text in texts)
    {
      str = num != 0 ? $"{str}\n{text}" : str + text;
      ++num;
    }
    this.thisText.text = str;
    this.OnScreenSpaceCamera();
  }

  public void SetTooltip(string text, bool test)
  {
    this.NewTooltip();
    this.thisText.text = text;
    this.OnScreenSpaceCamera();
  }

  public void OnScreenSpaceCamera()
  {
    Vector3 viewportPoint = this.GUICamera.ScreenToViewportPoint(UIExtensionsInputManager.MousePosition);
    float num1 = 0.0f;
    float num2 = this.GUICamera.ViewportToScreenPoint(viewportPoint).x + this.tooltipRealWidth * this.bgImage.pivot.x;
    if ((double) num2 > (double) this.upperRight.x)
    {
      float num3 = this.upperRight.x - num2;
      float num4 = (double) num3 <= (double) this.defaultXOffset * 0.75 ? this.defaultXOffset - this.tooltipRealWidth * 2f : num3;
      Vector3 position = new Vector3(this.GUICamera.ViewportToScreenPoint(viewportPoint).x + num4, 0.0f, 0.0f);
      viewportPoint.x = this.GUICamera.ScreenToViewportPoint(position).x;
    }
    float num5 = this.GUICamera.ViewportToScreenPoint(viewportPoint).x - this.tooltipRealWidth * this.bgImage.pivot.x;
    if ((double) num5 < (double) this.lowerLeft.x)
    {
      float num6 = this.lowerLeft.x - num5;
      float num7 = (double) num6 >= (double) this.defaultXOffset * 0.75 - (double) this.tooltipRealWidth ? this.tooltipRealWidth * 2f : -num6;
      Vector3 position = new Vector3(this.GUICamera.ViewportToScreenPoint(viewportPoint).x - num7, 0.0f, 0.0f);
      viewportPoint.x = this.GUICamera.ScreenToViewportPoint(position).x;
    }
    float num8 = this.GUICamera.ViewportToScreenPoint(viewportPoint).y - (this.bgImage.sizeDelta.y * this.currentYScaleFactor * this.bgImage.pivot.y - this.tooltipRealHeight);
    if ((double) num8 > (double) this.upperRight.y)
    {
      float num9 = this.upperRight.y - num8;
      num1 = this.bgImage.sizeDelta.y * this.currentYScaleFactor * this.bgImage.pivot.y;
      float num10 = (double) num9 <= (double) this.defaultYOffset * 0.75 ? this.defaultYOffset - this.tooltipRealHeight * 2f : num9;
      Vector3 position = new Vector3(viewportPoint.x, this.GUICamera.ViewportToScreenPoint(viewportPoint).y + num10, 0.0f);
      viewportPoint.y = this.GUICamera.ScreenToViewportPoint(position).y;
    }
    float num11 = this.GUICamera.ViewportToScreenPoint(viewportPoint).y - this.bgImage.sizeDelta.y * this.currentYScaleFactor * this.bgImage.pivot.y;
    if ((double) num11 < (double) this.lowerLeft.y)
    {
      float num12 = this.lowerLeft.y - num11;
      num1 = this.bgImage.sizeDelta.y * this.currentYScaleFactor * this.bgImage.pivot.y;
      float num13 = (double) num12 >= (double) this.defaultYOffset * 0.75 - (double) this.tooltipRealHeight ? this.tooltipRealHeight * 2f : num12;
      Vector3 position = new Vector3(viewportPoint.x, this.GUICamera.ViewportToScreenPoint(viewportPoint).y + num13, 0.0f);
      viewportPoint.y = this.GUICamera.ScreenToViewportPoint(position).y;
    }
    this.transform.parent.transform.position = new Vector3(this.GUICamera.ViewportToWorldPoint(viewportPoint).x, this.GUICamera.ViewportToWorldPoint(viewportPoint).y, 0.0f);
    this.transform.parent.gameObject.SetActive(true);
    this.inside = true;
  }

  public void HideTooltip()
  {
    if (this.GUIMode != RenderMode.ScreenSpaceCamera || !((Object) this != (Object) null))
      return;
    this.transform.parent.gameObject.SetActive(false);
    this.inside = false;
    this.HideTooltipVisibility();
  }

  private void Update()
  {
    this.LayoutInit();
    if (!this.inside || this.GUIMode != RenderMode.ScreenSpaceCamera)
      return;
    this.OnScreenSpaceCamera();
  }

  private void LayoutInit()
  {
    if (!this.firstUpdate)
      return;
    this.firstUpdate = false;
    this.bgImage.sizeDelta = new Vector2(this.hlG.preferredWidth + (float) this.horizontalPadding, this.hlG.preferredHeight + (float) this.verticalPadding);
    this.defaultYOffset = this.bgImage.sizeDelta.y * this.currentYScaleFactor * this.bgImage.pivot.y;
    this.defaultXOffset = this.bgImage.sizeDelta.x * this.currentXScaleFactor * this.bgImage.pivot.x;
    this.tooltipRealHeight = this.bgImage.sizeDelta.y * this.currentYScaleFactor;
    this.tooltipRealWidth = this.bgImage.sizeDelta.x * this.currentXScaleFactor;
    this.ActivateTooltipVisibility();
  }

  private void NewTooltip()
  {
    this.firstUpdate = true;
    this.lowerLeft = this.GUICamera.ViewportToScreenPoint(new Vector3(0.0f, 0.0f, 0.0f));
    this.upperRight = this.GUICamera.ViewportToScreenPoint(new Vector3(1f, 1f, 0.0f));
    this.currentYScaleFactor = (float) Screen.height / this.transform.root.GetComponent<CanvasScaler>().referenceResolution.y;
    this.currentXScaleFactor = (float) Screen.width / this.transform.root.GetComponent<CanvasScaler>().referenceResolution.x;
  }

  public void ActivateTooltipVisibility()
  {
    Color color = this.thisText.color;
    this.thisText.color = new Color(color.r, color.g, color.b, 1f);
    this.bgImageSource.color = new Color(this.bgImageSource.color.r, this.bgImageSource.color.g, this.bgImageSource.color.b, 0.8f);
  }

  public void HideTooltipVisibility()
  {
    Color color = this.thisText.color;
    this.thisText.color = new Color(color.r, color.g, color.b, 0.0f);
    this.bgImageSource.color = new Color(this.bgImageSource.color.r, this.bgImageSource.color.g, this.bgImageSource.color.b, 0.0f);
  }
}
