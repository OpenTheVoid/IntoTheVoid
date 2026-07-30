// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Decorate.FurnitureMobileRotController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace CODEROR.Scripts.Decorate;

public class FurnitureMobileRotController : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IDragHandler,
  IPointerUpHandler
{
  private bool _isPressed;
  private Vector2 _lastPosition;
  private RectTransform _rectRotate;
  private Vector2 _minAndMaxX;
  private float _len;
  private float _firstAngle;
  private float _lastAngle;
  private DecorateFurniture decorateFurniture;

  public static bool IsChange { get; set; }

  private void Start()
  {
    this._rectRotate = this.transform.parent.Find("RotateAera").GetComponent<RectTransform>();
    Vector3[] fourCornersArray = new Vector3[4];
    this._rectRotate.GetWorldCorners(fourCornersArray);
    this._minAndMaxX = new Vector2(fourCornersArray[0].x, fourCornersArray[2].x);
    this._len = (float) (((double) fourCornersArray[2].x - (double) fourCornersArray[0].x) * 0.5);
  }

  private void OnEnable()
  {
    if ((bool) (Object) this._rectRotate)
      this.transform.position = (Vector3) new Vector2(this._rectRotate.position.x, this.transform.position.y);
    this.decorateFurniture = Singleton<DecorateManager>.instance.SelectFurniture;
    if ((Object) this.decorateFurniture != (Object) null)
      this.decorateFurniture.SetFirstRot();
    this._lastAngle = 0.0f;
  }

  private void LateUpdate()
  {
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    this._isPressed = true;
    Singleton<AudioManager>.GetInstance().PlayVoice(61258510);
    Singleton<AudioManager>.GetInstance().PlayVoice(61258511);
    Vector3 worldPoint;
    if (!RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform) this._rectRotate.parent, eventData.position, Singleton<UICameraManager>.instance.uiCamera, out worldPoint))
      return;
    this._lastPosition = (Vector2) worldPoint;
  }

  public void OnDrag(PointerEventData eventData)
  {
    Vector3 worldPoint;
    if (!this._isPressed || !RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform) this._rectRotate.parent, eventData.position, Singleton<UICameraManager>.instance.uiCamera, out worldPoint))
      return;
    Vector2 vector2 = (Vector2) worldPoint;
    if (Mathf.Approximately(vector2.x, this._lastPosition.x))
      return;
    float x = (vector2 - this._lastPosition).x;
    Vector3 position = this.transform.position;
    position.x += x;
    if ((double) position.x > (double) this._minAndMaxX.y)
      position.x = this._minAndMaxX.y;
    else if ((double) position.x < (double) this._minAndMaxX.x)
      position.x = this._minAndMaxX.x;
    this.transform.position = position;
    if ((bool) (Object) this.decorateFurniture)
    {
      float a = (float) ((double) position.x / (double) this._len * 90.0);
      if (!Mathf.Approximately(a, this._lastAngle))
      {
        this.decorateFurniture.SetRotation(a - this._lastAngle);
        this._lastAngle = a;
        FurnitureMobileRotController.IsChange = true;
      }
    }
    this._lastPosition = vector2;
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    this._isPressed = false;
    FurnitureMobileRotController.IsChange = false;
    Singleton<AudioManager>.GetInstance().PlayVoice(61258512);
    Singleton<AudioManager>.instance.StopVoiceByEventName("Stop_UI_Common_FurnitureRotate_End");
  }
}
