// Decompiled with JetBrains decompiler
// Type: PixelCrushers.UIPanel
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class UIPanel : MonoBehaviour
{
  [Tooltip("When enabling the panel, select this if input device is Joystick or Keyboard.")]
  public GameObject firstSelected;
  [Tooltip("If non-zero, seconds between checks to ensure that one of the panel's Selectables is focused when this panel is active and on top.")]
  public float focusCheckFrequency = 0.2f;
  [Tooltip("If non-zero, refresh list of Selectables at this frequency when this panel is active and on top. Use if Selectables are added dynamically.")]
  public float refreshSelectablesFrequency;
  [Tooltip("Reselect previous selectable when disabling this panel.")]
  public bool selectPreviousOnDisable = true;
  [Tooltip("When opening, set this animator trigger.")]
  public string showAnimationTrigger = "Show";
  [Tooltip("When closing, set this animator trigger.")]
  public string hideAnimationTrigger = "Hide";
  [Tooltip("Normally the panel considers itself open at start if the GameObject starts active (GameObjectState). To explicitly specify whether the panel should start open or closed, select Open or Closed from the dropdown.")]
  public UIPanel.StartState startState;
  [Tooltip("Deactivate panel GameObject when panel is closed.")]
  [SerializeField]
  protected bool m_deactivateOnHidden = true;
  public UnityEvent onOpen = new UnityEvent();
  public UnityEvent onClose = new UnityEvent();
  public UnityEvent onBackButtonDown = new UnityEvent();
  protected GameObject m_previousSelected;
  protected GameObject m_lastSelected;
  protected List<GameObject> selectables = new List<GameObject>();
  private float m_timeNextCheck;
  private float m_timeNextRefresh;
  public static bool monitorSelection = true;
  protected static List<UIPanel> panelStack = new List<UIPanel>();
  private UIPanel.PanelState m_panelState;
  private UIAnimatorMonitor m_animatorMonitor;

  public bool deactivateOnHidden
  {
    get => this.m_deactivateOnHidden;
    set => this.m_deactivateOnHidden = value;
  }

  protected static UIPanel topPanel
  {
    get
    {
      return UIPanel.panelStack.Count <= 0 ? (UIPanel) null : UIPanel.panelStack[UIPanel.panelStack.Count - 1];
    }
  }

  public UIPanel.PanelState panelState
  {
    get => this.m_panelState;
    set => this.m_panelState = value;
  }

  public virtual bool waitForShowAnimation => false;

  public bool isOpen
  {
    get
    {
      if (this.panelState == UIPanel.PanelState.Opening || this.panelState == UIPanel.PanelState.Open)
        return true;
      return this.panelState == UIPanel.PanelState.Uninitialized && this.gameObject.activeInHierarchy;
    }
  }

  public UIAnimatorMonitor animatorMonitor
  {
    get
    {
      if (this.m_animatorMonitor == null)
        this.m_animatorMonitor = new UIAnimatorMonitor(this.gameObject);
      return this.m_animatorMonitor;
    }
  }

  protected virtual void Start()
  {
    if (this.panelState != UIPanel.PanelState.Uninitialized)
      return;
    switch (this.startState)
    {
      case UIPanel.StartState.Open:
        this.panelState = UIPanel.PanelState.Opening;
        this.gameObject.SetActive(true);
        this.RefreshSelectablesList();
        this.animatorMonitor.SetTrigger(this.showAnimationTrigger, new Action(this.OnVisible), false);
        break;
      case UIPanel.StartState.Closed:
        this.panelState = UIPanel.PanelState.Closed;
        this.gameObject.SetActive(false);
        break;
      default:
        if (this.gameObject.activeInHierarchy)
        {
          this.panelState = UIPanel.PanelState.Opening;
          this.RefreshSelectablesList();
          this.animatorMonitor.SetTrigger(this.showAnimationTrigger, new Action(this.OnVisible), false);
          break;
        }
        this.panelState = UIPanel.PanelState.Closed;
        break;
    }
  }

  public void RefreshSelectablesList()
  {
    this.selectables.Clear();
    foreach (Selectable componentsInChild in this.GetComponentsInChildren<Selectable>())
    {
      if (componentsInChild.IsActive() && componentsInChild.IsInteractable())
        this.selectables.Add(componentsInChild.gameObject);
    }
  }

  public void RefreshAfterOneFrame() => this.StartCoroutine(this.RefreshAfterOneFrameCoroutine());

  private IEnumerator RefreshAfterOneFrameCoroutine()
  {
    yield return (object) null;
    this.RefreshSelectablesList();
  }

  protected void PushToPanelStack()
  {
    if (UIPanel.panelStack.Contains(this))
      UIPanel.panelStack.Remove(this);
    UIPanel.panelStack.Add(this);
  }

  protected void PopFromPanelStack() => UIPanel.panelStack.Remove(this);

  protected virtual void OnEnable()
  {
    this.PushToPanelStack();
    this.RefreshAfterOneFrame();
  }

  protected virtual void OnDisable()
  {
    this.StopAllCoroutines();
    if (this.selectPreviousOnDisable && InputDeviceManager.autoFocus && (UnityEngine.Object) EventSystem.current != (UnityEngine.Object) null && (UnityEngine.Object) this.m_previousSelected != (UnityEngine.Object) null && !this.selectables.Contains(this.m_previousSelected))
      EventSystem.current.SetSelectedGameObject(this.m_previousSelected);
    this.PopFromPanelStack();
  }

  public virtual void Open()
  {
    if (this.panelState == UIPanel.PanelState.Open || this.panelState == UIPanel.PanelState.Opening)
      return;
    this.panelState = UIPanel.PanelState.Opening;
    this.gameObject.SetActive(true);
    this.onOpen.Invoke();
    this.animatorMonitor.SetTrigger(this.showAnimationTrigger, new Action(this.OnVisible), this.waitForShowAnimation);
    this.PushToPanelStack();
  }

  public virtual void Close()
  {
    this.PopFromPanelStack();
    this.CancelInvoke();
    if (this.panelState == UIPanel.PanelState.Closed || this.panelState == UIPanel.PanelState.Closing)
      return;
    this.panelState = UIPanel.PanelState.Closing;
    this.onClose.Invoke();
    this.animatorMonitor.SetTrigger(this.hideAnimationTrigger, new Action(this.OnHidden));
    if (!((UnityEngine.Object) EventSystem.current != (UnityEngine.Object) null) || !this.selectables.Contains(EventSystem.current.currentSelectedGameObject))
      return;
    EventSystem.current.SetSelectedGameObject((GameObject) null);
  }

  public virtual void SetOpen(bool value)
  {
    if (value)
      this.Open();
    else
      this.Close();
  }

  public virtual void Toggle()
  {
    if (this.isOpen)
      this.Close();
    else
      this.Open();
  }

  protected virtual void OnVisible()
  {
    this.panelState = UIPanel.PanelState.Open;
    this.RefreshSelectablesList();
    this.m_previousSelected = (UnityEngine.Object) EventSystem.current != (UnityEngine.Object) null ? EventSystem.current.currentSelectedGameObject : (GameObject) null;
    if (!InputDeviceManager.autoFocus || !((UnityEngine.Object) this.firstSelected != (UnityEngine.Object) null) || !((UnityEngine.Object) this.m_previousSelected != (UnityEngine.Object) null) || this.selectables.Contains(this.m_previousSelected))
      return;
    Selectable component = this.m_previousSelected.GetComponent<Selectable>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    component.OnDeselect((BaseEventData) null);
  }

  protected virtual void OnHidden()
  {
    this.panelState = UIPanel.PanelState.Closed;
    if (!this.deactivateOnHidden)
      return;
    this.gameObject.SetActive(false);
  }

  protected virtual void Update()
  {
    if (!this.isOpen || !((UnityEngine.Object) UIPanel.topPanel == (UnityEngine.Object) this))
      return;
    if (InputDeviceManager.isBackButtonDown)
    {
      this.onBackButtonDown.Invoke();
    }
    else
    {
      this.m_lastSelected = (UnityEngine.Object) EventSystem.current != (UnityEngine.Object) null ? EventSystem.current.currentSelectedGameObject : (GameObject) null;
      if ((double) Time.realtimeSinceStartup >= (double) this.m_timeNextCheck && (double) this.focusCheckFrequency > 0.0 && (UnityEngine.Object) UIPanel.topPanel == (UnityEngine.Object) this && InputDeviceManager.autoFocus)
      {
        this.m_timeNextCheck = Time.realtimeSinceStartup + this.focusCheckFrequency;
        this.CheckFocus();
      }
      if ((double) Time.realtimeSinceStartup < (double) this.m_timeNextRefresh || (double) this.refreshSelectablesFrequency <= 0.0 || !((UnityEngine.Object) UIPanel.topPanel == (UnityEngine.Object) this) || !InputDeviceManager.autoFocus)
        return;
      this.m_timeNextRefresh = Time.realtimeSinceStartup + this.refreshSelectablesFrequency;
      this.RefreshSelectablesList();
    }
  }

  public virtual void CheckFocus()
  {
    if (!UIPanel.monitorSelection || !InputDeviceManager.autoFocus || (UnityEngine.Object) EventSystem.current == (UnityEngine.Object) null || (UnityEngine.Object) UIPanel.topPanel != (UnityEngine.Object) this)
      return;
    GameObject selectedGameObject = EventSystem.current.currentSelectedGameObject;
    if (!((UnityEngine.Object) selectedGameObject == (UnityEngine.Object) null) && this.selectables.Contains(selectedGameObject))
      return;
    GameObject selected;
    if ((UnityEngine.Object) this.m_lastSelected != (UnityEngine.Object) null && this.selectables.Contains(selectedGameObject))
    {
      selected = this.m_lastSelected;
    }
    else
    {
      Selectable component = (UnityEngine.Object) this.firstSelected != (UnityEngine.Object) null ? this.firstSelected.GetComponent<Selectable>() : (Selectable) null;
      selected = (!((UnityEngine.Object) component != (UnityEngine.Object) null) || !component.IsActive() ? 0 : (component.IsInteractable() ? 1 : 0)) != 0 ? this.firstSelected : this.GetFirstInteractableButton();
    }
    if (!((UnityEngine.Object) selected != (UnityEngine.Object) null))
      return;
    EventSystem.current.SetSelectedGameObject(selected);
  }

  protected GameObject GetFirstInteractableButton()
  {
    foreach (Selectable componentsInChild in this.GetComponentsInChildren<Selectable>())
    {
      if (componentsInChild.interactable)
        return componentsInChild.gameObject;
    }
    return (GameObject) null;
  }

  public enum StartState
  {
    GameObjectState,
    Open,
    Closed,
  }

  public enum PanelState
  {
    Uninitialized,
    Opening,
    Open,
    Closing,
    Closed,
  }
}
