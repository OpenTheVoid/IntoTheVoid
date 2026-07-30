// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ToolTip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform))]
[AddComponentMenu("UI/Extensions/Tooltip/Tooltip")]
public class ToolTip : MonoBehaviour
{
  private Text _text;
  private RectTransform _rectTransform;
  private RectTransform canvasRectTransform;
  [Tooltip("The canvas used by the tooltip as positioning and scaling reference. Should usually be the root Canvas of the hierarchy this component is in")]
  public Canvas canvas;
  [Tooltip("Sets if tooltip triggers will run ForceUpdateCanvases and refresh the tooltip's layout group (if any) when hovered, in order to prevent momentousness misplacement sometimes caused by ContentSizeFitters")]
  public bool tooltipTriggersCanForceCanvasUpdate;
  private LayoutGroup _layoutGroup;
  private bool _inside;
  private float width;
  private float height;
  public float YShift;
  public float xShift;
  [HideInInspector]
  public RenderMode guiMode;
  private Camera _guiCamera;
  private Vector3 screenLowerLeft;
  private Vector3 screenUpperRight;
  private Vector3 shiftingVector;
  private Vector3 baseTooltipPos;
  private Vector3 newTTPos;
  private Vector3 adjustedNewTTPos;
  private Vector3 adjustedTTLocalPos;
  private Vector3 shifterForBorders;
  private float borderTest;
  private static ToolTip instance;

  public Camera GuiCamera
  {
    get
    {
      if (!(bool) (Object) this._guiCamera)
        this._guiCamera = Camera.main;
      return this._guiCamera;
    }
  }

  public static ToolTip Instance
  {
    get
    {
      if ((Object) ToolTip.instance == (Object) null)
        ToolTip.instance = Object.FindObjectOfType<ToolTip>();
      return ToolTip.instance;
    }
  }

  private void Reset()
  {
    this.canvas = this.GetComponentInParent<Canvas>();
    this.canvas = this.canvas.rootCanvas;
  }

  public void Awake()
  {
    ToolTip.instance = this;
    if (!(bool) (Object) this.canvas)
    {
      this.canvas = this.GetComponentInParent<Canvas>();
      this.canvas = this.canvas.rootCanvas;
    }
    this._guiCamera = this.canvas.worldCamera;
    this.guiMode = this.canvas.renderMode;
    this._rectTransform = this.GetComponent<RectTransform>();
    this.canvasRectTransform = this.canvas.GetComponent<RectTransform>();
    this._layoutGroup = this.GetComponentInChildren<LayoutGroup>();
    this._text = this.GetComponentInChildren<Text>();
    this._inside = false;
    this.gameObject.SetActive(false);
  }

  public void SetTooltip(string ttext) => this.SetTooltip(ttext, this.transform.position);

  public void SetTooltip(string ttext, Vector3 basePos, bool refreshCanvasesBeforeGetSize = false)
  {
    this.baseTooltipPos = basePos;
    if ((bool) (Object) this._text)
      this._text.text = ttext;
    else
      Debug.LogWarning((object) "[ToolTip] Couldn't set tooltip text, tooltip has no child Text component");
    this.ContextualTooltipUpdate(refreshCanvasesBeforeGetSize);
  }

  public void HideTooltip()
  {
    this.gameObject.SetActive(false);
    this._inside = false;
  }

  private void Update()
  {
    if (!this._inside)
      return;
    this.ContextualTooltipUpdate();
  }

  public void RefreshTooltipSize()
  {
    if (!this.tooltipTriggersCanForceCanvasUpdate)
      return;
    Canvas.ForceUpdateCanvases();
    if (!(bool) (Object) this._layoutGroup)
      return;
    this._layoutGroup.enabled = false;
    this._layoutGroup.enabled = true;
  }

  public void ContextualTooltipUpdate(bool refreshCanvasesBeforeGettingSize = false)
  {
    switch (this.guiMode)
    {
      case RenderMode.ScreenSpaceOverlay:
        this.OnScreenSpaceOverlay(refreshCanvasesBeforeGettingSize);
        break;
      case RenderMode.ScreenSpaceCamera:
        this.OnScreenSpaceCamera(refreshCanvasesBeforeGettingSize);
        break;
    }
  }

  public void OnScreenSpaceCamera(bool refreshCanvasesBeforeGettingSize = false)
  {
    this.shiftingVector.x = this.xShift;
    this.shiftingVector.y = this.YShift;
    this.baseTooltipPos.z = this.canvas.planeDistance;
    this.newTTPos = this.GuiCamera.ScreenToViewportPoint(this.baseTooltipPos - this.shiftingVector);
    this.adjustedNewTTPos = this.GuiCamera.ViewportToWorldPoint(this.newTTPos);
    this.gameObject.SetActive(true);
    if (refreshCanvasesBeforeGettingSize)
      this.RefreshTooltipSize();
    double x = (double) this.transform.lossyScale.x;
    Vector2 sizeDelta = this._rectTransform.sizeDelta;
    double num1 = (double) sizeDelta[0];
    this.width = (float) (x * num1);
    double y = (double) this.transform.lossyScale.y;
    sizeDelta = this._rectTransform.sizeDelta;
    double num2 = (double) sizeDelta[1];
    this.height = (float) (y * num2);
    RectTransformUtility.ScreenPointToWorldPointInRectangle(this.canvasRectTransform, Vector2.zero, this.GuiCamera, out this.screenLowerLeft);
    RectTransformUtility.ScreenPointToWorldPointInRectangle(this.canvasRectTransform, new Vector2((float) Screen.width, (float) Screen.height), this.GuiCamera, out this.screenUpperRight);
    this.borderTest = this.adjustedNewTTPos.x + this.width / 2f;
    if ((double) this.borderTest > (double) this.screenUpperRight.x)
    {
      this.shifterForBorders.x = this.borderTest - this.screenUpperRight.x;
      this.adjustedNewTTPos.x -= this.shifterForBorders.x;
    }
    this.borderTest = this.adjustedNewTTPos.x - this.width / 2f;
    if ((double) this.borderTest < (double) this.screenLowerLeft.x)
    {
      this.shifterForBorders.x = this.screenLowerLeft.x - this.borderTest;
      this.adjustedNewTTPos.x += this.shifterForBorders.x;
    }
    this.borderTest = this.adjustedNewTTPos.y - this.height / 2f;
    if ((double) this.borderTest < (double) this.screenLowerLeft.y)
    {
      this.shifterForBorders.y = this.screenLowerLeft.y - this.borderTest;
      this.adjustedNewTTPos.y += this.shifterForBorders.y;
    }
    this.borderTest = this.adjustedNewTTPos.y + this.height / 2f;
    if ((double) this.borderTest > (double) this.screenUpperRight.y)
    {
      this.shifterForBorders.y = this.borderTest - this.screenUpperRight.y;
      this.adjustedNewTTPos.y -= this.shifterForBorders.y;
    }
    this.adjustedNewTTPos = this.transform.rotation * this.adjustedNewTTPos;
    this.transform.position = this.adjustedNewTTPos;
    this.adjustedTTLocalPos = this.transform.localPosition;
    this.adjustedTTLocalPos.z = 0.0f;
    this.transform.localPosition = this.adjustedTTLocalPos;
    this._inside = true;
  }

  public void OnScreenSpaceOverlay(bool refreshCanvasesBeforeGettingSize = false)
  {
    this.shiftingVector.x = this.xShift;
    this.shiftingVector.y = this.YShift;
    this.newTTPos = (this.baseTooltipPos - this.shiftingVector) / this.canvas.scaleFactor;
    this.adjustedNewTTPos = this.newTTPos;
    this.gameObject.SetActive(true);
    if (refreshCanvasesBeforeGettingSize)
      this.RefreshTooltipSize();
    this.width = this._rectTransform.sizeDelta[0];
    this.height = this._rectTransform.sizeDelta[1];
    this.screenLowerLeft = Vector3.zero;
    this.screenUpperRight = (Vector3) this.canvasRectTransform.sizeDelta;
    this.borderTest = this.newTTPos.x + this.width / 2f;
    if ((double) this.borderTest > (double) this.screenUpperRight.x)
    {
      this.shifterForBorders.x = this.borderTest - this.screenUpperRight.x;
      this.adjustedNewTTPos.x -= this.shifterForBorders.x;
    }
    this.borderTest = this.adjustedNewTTPos.x - this.width / 2f;
    if ((double) this.borderTest < (double) this.screenLowerLeft.x)
    {
      this.shifterForBorders.x = this.screenLowerLeft.x - this.borderTest;
      this.adjustedNewTTPos.x += this.shifterForBorders.x;
    }
    this.borderTest = this.adjustedNewTTPos.y - this.height / 2f;
    if ((double) this.borderTest < (double) this.screenLowerLeft.y)
    {
      this.shifterForBorders.y = this.screenLowerLeft.y - this.borderTest;
      this.adjustedNewTTPos.y += this.shifterForBorders.y;
    }
    this.borderTest = this.adjustedNewTTPos.y + this.height / 2f;
    if ((double) this.borderTest > (double) this.screenUpperRight.y)
    {
      this.shifterForBorders.y = this.borderTest - this.screenUpperRight.y;
      this.adjustedNewTTPos.y -= this.shifterForBorders.y;
    }
    this.adjustedNewTTPos *= this.canvas.scaleFactor;
    this.transform.position = this.adjustedNewTTPos;
    this._inside = true;
  }
}
