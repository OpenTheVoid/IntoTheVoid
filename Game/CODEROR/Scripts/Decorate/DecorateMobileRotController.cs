// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Decorate.DecorateMobileRotController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace CODEROR.Scripts.Decorate;

public class DecorateMobileRotController : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IDragHandler,
  IPointerUpHandler
{
  private bool _isPressed;
  private Vector2 _lastPosition;
  private bool _isTrigger;

  private void Start()
  {
  }

  private void LateUpdate()
  {
    if (this._isPressed && !this._isTrigger)
      Singleton<DecorateManager>.instance.CameraRotDir = Vector2.zero;
    this._isTrigger = false;
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    if ((double) eventData.position.x <= (double) Screen.width / 2.0)
      return;
    this._isPressed = true;
    this._lastPosition = eventData.position;
  }

  public void OnDrag(PointerEventData eventData)
  {
    if (!this._isPressed || (double) (eventData.position - this._lastPosition).sqrMagnitude <= 1.0 / 1000.0)
      return;
    Singleton<DecorateManager>.instance.CameraRotDir = (eventData.position - this._lastPosition).normalized;
    this._lastPosition = eventData.position;
    this._isTrigger = true;
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    this._isPressed = false;
    Singleton<DecorateManager>.instance.CameraRotDir = Vector2.zero;
  }
}
