// Decompiled with JetBrains decompiler
// Type: SearchTMPInputField
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

#nullable disable
[AddComponentMenu("UI/Search TMP InputField (Subclass)")]
[RequireComponent(typeof (TMP_InputField))]
[LuaCallCSharp(GenFlag.No)]
public class SearchTMPInputField : MonoBehaviour, LuaUIComponent
{
  [SerializeField]
  private Button searchButton;
  [Header("触发设置")]
  [SerializeField]
  private bool triggerOnEndEdit = true;
  [SerializeField]
  private bool triggerOnValueChangedWithDebounce;
  [SerializeField]
  [Min(0.0f)]
  private float debounceSeconds = 0.25f;
  [Header("标准化设置")]
  [SerializeField]
  private bool trimWhitespace = true;
  [SerializeField]
  private bool caseSensitive;
  [Header("事件")]
  [SerializeField]
  public Action<string> onSearchRequested;
  private string lastQueryNormalized = string.Empty;
  private float lastChangeTime;
  private bool debounceScheduled;
  private CoroutineHandle handle;
  private bool isInit;
  private TMP_InputField inputField;

  public string text
  {
    get => this.inputField.text;
    set
    {
      this.inputField.text = value;
      this.lastQueryNormalized = value;
    }
  }

  private void Awake() => this.inputField = this.gameObject.GetComponent<TMP_InputField>();

  public void InitListener(Action<string> callBack)
  {
    if (!(bool) (UnityEngine.Object) this.inputField)
      this.inputField = this.gameObject.GetComponent<TMP_InputField>();
    if (this.isInit)
      return;
    if ((bool) (UnityEngine.Object) this.inputField)
    {
      this.inputField.onValueChanged.AddListener(new UnityAction<string>(this.HandleValueChanged));
      if (this.triggerOnEndEdit)
        this.inputField.onEndEdit.AddListener(new UnityAction<string>(this.HandleEndEdit));
    }
    if ((UnityEngine.Object) this.searchButton != (UnityEngine.Object) null)
      this.searchButton.onClick.AddListener(new UnityAction(this.HandleButtonClick));
    this.onSearchRequested += callBack;
    this.lastQueryNormalized = string.Empty;
    this.lastChangeTime = 0.0f;
    this.isInit = true;
  }

  public void RemoveListener()
  {
    if (!this.isInit)
      return;
    this.CancelTimingHandle();
    this.debounceScheduled = false;
    if ((bool) (UnityEngine.Object) this.inputField)
    {
      this.inputField.onValueChanged.RemoveListener(new UnityAction<string>(this.HandleValueChanged));
      if (this.triggerOnEndEdit)
        this.inputField.onEndEdit.RemoveListener(new UnityAction<string>(this.HandleEndEdit));
    }
    if ((UnityEngine.Object) this.searchButton != (UnityEngine.Object) null)
      this.searchButton.onClick.RemoveListener(new UnityAction(this.HandleButtonClick));
    this.onSearchRequested = (Action<string>) null;
    this.lastQueryNormalized = string.Empty;
    this.lastChangeTime = 0.0f;
    this.isInit = false;
  }

  private void HandleButtonClick()
  {
    if (!InputUIEventProxy.IsUIActive)
      return;
    this.RequestSearch(false);
  }

  private void HandleEndEdit(string _)
  {
    if (!InputUIEventProxy.IsUIActive || this.inputField.wasCanceled || !Input.GetKeyDown(KeyCode.Return) && !Input.GetKeyDown(KeyCode.KeypadEnter))
      return;
    this.RequestSearch(false);
  }

  private void HandleValueChanged(string _)
  {
    this.ClearLastQuery();
    if (!InputUIEventProxy.IsUIActive || !this.triggerOnValueChangedWithDebounce)
      return;
    if ((double) this.debounceSeconds <= 0.0)
    {
      this.RequestSearch(false);
    }
    else
    {
      this.lastChangeTime = Time.unscaledTime;
      if (this.debounceScheduled)
        return;
      this.CancelTimingHandle();
      this.debounceScheduled = true;
      this.handle = Timing.CallDelayed(this.debounceSeconds, new Action(this.ProcessDebounce), this.gameObject);
    }
  }

  private void CancelTimingHandle()
  {
    if (!this.handle.IsValid)
      return;
    Timing.KillCoroutines(this.handle);
  }

  private void ProcessDebounce()
  {
    float num = Time.unscaledTime - this.lastChangeTime;
    if ((double) num >= (double) this.debounceSeconds)
    {
      this.debounceScheduled = false;
      this.RequestSearch(false);
    }
    else
    {
      this.CancelTimingHandle();
      this.handle = Timing.CallDelayed(this.debounceSeconds - num, new Action(this.ProcessDebounce), this.gameObject);
    }
  }

  public void RequestSearch(bool force)
  {
    string str = this.NormalizeQuery(this.inputField.text);
    if (!force && str == this.lastQueryNormalized)
      return;
    this.lastQueryNormalized = str;
    Action<string> onSearchRequested = this.onSearchRequested;
    if (onSearchRequested == null)
      return;
    onSearchRequested(str);
  }

  public void ClearLastQuery() => this.lastQueryNormalized = string.Empty;

  public void SetTextAndSearch(string value, bool force = false)
  {
    this.inputField.text = value;
    this.RequestSearch(force);
  }

  public string LastQuery => this.lastQueryNormalized;

  private string NormalizeQuery(string s)
  {
    if (s == null)
      return string.Empty;
    string str = this.trimWhitespace ? s.Trim() : s;
    if (!this.caseSensitive)
      str = str.ToLowerInvariant();
    return str;
  }

  protected void OnDisable()
  {
    this.CancelTimingHandle();
    this.debounceScheduled = false;
  }
}
