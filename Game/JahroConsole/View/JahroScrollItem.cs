// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.JahroScrollItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using JahroConsole.Logging;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class JahroScrollItem : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler,
  IPointerDownHandler,
  IPointerUpHandler,
  IPointerClickHandler
{
  private const float LONG_CLICK_TIME = 0.5f;
  private Color HoverMainAreaColor = new Color(1f, 1f, 1f, 0.03f);
  private Color HoverDetailsAreaColor = new Color(1f, 1f, 1f, 0.02f);
  [SerializeField]
  internal Text ConsoleCommandTextComponent;
  [SerializeField]
  internal Text ConsoleDetailsTextComponent;
  [SerializeField]
  private RectTransform ToggleAreaTrasform;
  [SerializeField]
  private GameObject ExpandToggle;
  [SerializeField]
  private GameObject ControlsRoot;
  [SerializeField]
  private GameObject MainAreaObject;
  [SerializeField]
  private GameObject DetailsAreaObject;
  [SerializeField]
  private Toggle SelectionToggle;
  private Image _mainAreaBackground;
  private Image _detailsAreaBackground;
  private bool _selectMode;
  private bool _longClicked;
  private bool _hovered;
  private bool selectable;
  private RectTransform CommandTextTransform;
  private RectTransform CommandDetailsTextTransform;
  private RectTransform MainAreaTransform;
  private RectTransform DetailsTextTransform;

  public event Action<JahroScrollItem, bool> OnExpand;

  public event Action<JahroScrollItem> OnCopy;

  public event Action<JahroScrollItem> OnShare;

  public event Action<JahroScrollItem> OnOptions;

  public JahroCommandEntity AssignedEntity { get; private set; }

  public JahroScrollView ParentScrollView { get; set; }

  public bool Expanded { get; private set; }

  private void Awake()
  {
    this.CommandTextTransform = this.ConsoleCommandTextComponent.GetComponent<RectTransform>();
    this.CommandDetailsTextTransform = this.ConsoleDetailsTextComponent.GetComponent<RectTransform>();
    this._mainAreaBackground = this.MainAreaObject.GetComponent<Image>();
    this._detailsAreaBackground = this.DetailsAreaObject.GetComponent<Image>();
    this.MainAreaTransform = this.MainAreaObject.GetComponent<RectTransform>();
    this.DetailsTextTransform = this.DetailsAreaObject.GetComponent<RectTransform>();
    this.DetailsAreaObject.SetActive(false);
    this.OnHoverMode(false);
    this.SelectMode(false);
  }

  public void SetUp(JahroCommandEntity entity, string filter, bool selectMode)
  {
    if (entity == null)
      return;
    this.AssignedEntity = entity;
    if (entity.LogType == EJahroLogType.JahroInfo)
    {
      this.selectable = false;
      this.ConsoleCommandTextComponent.text = entity.Message;
      this.ConsoleCommandTextComponent.resizeTextForBestFit = true;
      this.ConsoleCommandTextComponent.resizeTextMinSize = 8;
      this.ConsoleCommandTextComponent.resizeTextMaxSize = 12;
    }
    else
    {
      this.selectable = true;
      this.ConsoleCommandTextComponent.text = JahroLogsFormatter.FormatToConsoleMessage(entity, filter);
      this.ConsoleCommandTextComponent.resizeTextForBestFit = false;
      this.ConsoleDetailsTextComponent.text = JahroLogsFormatter.FormatToConsoleDetails(entity, filter);
    }
    this.MainAreaTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float) TextHeightCaluculator.Instance.GetMainTextHeight(this.ConsoleCommandTextComponent.text));
    this.DetailsTextTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float) TextHeightCaluculator.Instance.GetDetailsTextHeight(entity.StackTrace));
    this.ExpandToggle.SetActive(this.AssignedEntity.HasDetails);
    this.ExpandMode(this.AssignedEntity.Expanded);
    this._mainAreaBackground.color = this._hovered ? this.HoverMainAreaColor : Color.clear;
    this.SelectMode(selectMode);
    if (!this.AssignedEntity.Selected)
      return;
    this.ForceSetSelection();
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (this.ParentScrollView.MobileMode)
      return;
    this.OnHoverMode(true);
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (this.ParentScrollView.MobileMode)
      this.CancelInvoke("OnLongClick");
    else
      this.OnHoverMode(false);
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    if (!this.ParentScrollView.MobileMode)
      return;
    this._longClicked = false;
    this.Invoke("OnLongClick", 0.5f);
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    if (!this.ParentScrollView.MobileMode)
      return;
    this.CancelInvoke("OnLongClick");
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if (this._longClicked || !this.ParentScrollView.MobileMode)
      return;
    this.OnMainAreaClick();
  }

  public void OnLongClick()
  {
    if (!this.ParentScrollView.MobileMode || !this.selectable || this._selectMode)
      return;
    this._longClicked = true;
    if (!this.Expanded)
      this.OnMainAreaClick();
    Action<JahroScrollItem> onOptions = this.OnOptions;
    if (onOptions == null)
      return;
    onOptions(this);
  }

  public void OnMainAreaClick()
  {
    if (!this.ParentScrollView.MobileMode || !this.selectable || !this.AssignedEntity.HasDetails)
      return;
    this.ExpandMode(!this.Expanded);
    Action<JahroScrollItem, bool> onExpand = this.OnExpand;
    if (onExpand == null)
      return;
    onExpand(this, this.Expanded);
  }

  public void OnExpandToggleValueChanged(bool isOn)
  {
    this.ExpandMode(isOn);
    Action<JahroScrollItem, bool> onExpand = this.OnExpand;
    if (onExpand == null)
      return;
    onExpand(this, isOn);
  }

  public void OnCopyButtonClick()
  {
    Action<JahroScrollItem> onCopy = this.OnCopy;
    if (onCopy == null)
      return;
    onCopy(this);
  }

  public void OnShareButtonClick()
  {
    Action<JahroScrollItem> onShare = this.OnShare;
    if (onShare == null)
      return;
    onShare(this);
  }

  public void OnSelectionChanged(bool isOn)
  {
    if (this.AssignedEntity == null)
      return;
    this.AssignedEntity.Selected = isOn;
  }

  public void ExpandMode(bool enabled)
  {
    this.Expanded = enabled;
    if (this.AssignedEntity != null)
      this.AssignedEntity.Expanded = this.Expanded;
    this.MainAreaTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float) TextHeightCaluculator.Instance.GetMainTextHeight(this.ConsoleCommandTextComponent.text));
    this.DetailsTextTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float) TextHeightCaluculator.Instance.GetDetailsTextHeight(this.ConsoleDetailsTextComponent.text));
    this.DetailsTextTransform.anchoredPosition = Vector2.down * this.MainAreaTransform.rect.height;
    this._mainAreaBackground.color = enabled ? this.HoverMainAreaColor : Color.clear;
    this._detailsAreaBackground.color = enabled ? this.HoverDetailsAreaColor : Color.clear;
    this.DetailsAreaObject.SetActive(enabled);
    this.ExpandToggle.transform.GetChild(0).gameObject.CustomActive(!enabled);
    this.ExpandToggle.transform.GetChild(1).gameObject.CustomActive(enabled);
  }

  public void SelectMode(bool enabled)
  {
    if (!this.selectable)
      enabled = false;
    this.SelectionToggle.isOn = this.AssignedEntity != null && this.AssignedEntity.Selected;
    this._selectMode = enabled;
    this.ToggleAreaTrasform.gameObject.CustomActive(enabled);
    this.CommandTextTransform.offsetMin = this.CommandTextTransform.offsetMin with
    {
      x = enabled ? 37f : 0.0f
    };
    this.CommandDetailsTextTransform.offsetMin = Vector2.right * (enabled ? 37f : 5f);
  }

  public bool IsSelected() => this.AssignedEntity.Selected;

  public void ForceSetSelection()
  {
    if (!this.selectable)
      return;
    this.SelectionToggle.isOn = this.AssignedEntity.Selected;
  }

  private void OnHoverMode(bool enabled)
  {
    if (!this.selectable)
    {
      this.ControlsRoot.SetActive(false);
      this._mainAreaBackground.color = Color.clear;
    }
    else
    {
      this._hovered = enabled;
      this._mainAreaBackground.color = enabled ? this.HoverMainAreaColor : Color.clear;
      this._detailsAreaBackground.color = enabled ? this.HoverDetailsAreaColor : Color.clear;
      if (this._selectMode)
        return;
      this.ControlsRoot.SetActive(enabled);
    }
  }
}
