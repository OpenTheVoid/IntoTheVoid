// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ConsoleOpenButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

public class ConsoleOpenButton : MonoBehaviour
{
  public ConsoleMainWindow MainWindow;
  private Vector2 _dragOffset;
  private RectTransform _holderTransform;
  private RectTransform _canvasTransform;
  public Text fpsText;
  private FpsCounter m_FpsCounter;

  private void Awake()
  {
    this.GetComponentInChildren<Button>().onClick.AddListener(new UnityAction(this.OnClick));
    this._holderTransform = this.GetComponent<RectTransform>();
    this._canvasTransform = this.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
  }

  private void Start()
  {
    ConsoleStorageController.Instance.OnStorageSave += new Action<ConsoleStorage>(this.OnStateSave);
    this.MainWindow.SetOpenButton(this);
    this.LoadState(ConsoleStorageController.Instance.ConsoleStorage);
    this.GetComponent<EventTrigger>().triggers[1].callback.AddListener(new UnityAction<BaseEventData>(this.OnButtonPointerDrag));
  }

  private void Update()
  {
  }

  public void Show() => this.gameObject.CustomActive(true);

  public void Hide() => this.gameObject.CustomActive(false);

  private void OnClick()
  {
    this.MainWindow.Show();
    this.Hide();
  }

  private void OnStateSave(ConsoleStorage storage)
  {
    storage.GeneralSettings.OpenButtonPosition = this._holderTransform.anchoredPosition;
  }

  private void LoadState(ConsoleStorage storage)
  {
    this._holderTransform.anchoredPosition = storage.GeneralSettings.OpenButtonPosition;
  }

  private void OnButtonPointerDown(BaseEventData eventData)
  {
    PointerEventData pointerEventData = (PointerEventData) eventData;
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this._holderTransform, pointerEventData.position, pointerEventData.pressEventCamera, out localPoint);
    this._dragOffset.x = localPoint.x;
    this._dragOffset.y = localPoint.y;
  }

  private void OnButtonPointerDrag(BaseEventData eventData)
  {
    PointerEventData pointerEventData = (PointerEventData) eventData;
    if ((double) (pointerEventData.pressPosition - pointerEventData.position).magnitude < (double) EventSystem.current.pixelDragThreshold)
      return;
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this._canvasTransform, pointerEventData.position, pointerEventData.pressEventCamera, out localPoint);
    localPoint.x += this._dragOffset.x;
    localPoint.y += this._dragOffset.y;
    this._holderTransform.anchoredPosition = localPoint;
  }
}
