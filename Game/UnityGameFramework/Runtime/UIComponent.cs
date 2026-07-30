// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.UIComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.ObjectPool;
using GameFramework.Resource;
using GameFramework.UI;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/UI")]
public sealed class UIComponent : GameFrameworkComponent
{
  private const int DefaultPriority = 0;
  private IUIManager m_UIManager;
  private EventComponent m_EventComponent;
  private readonly List<IUIForm> m_InternalUIFormResults = new List<IUIForm>();
  [SerializeField]
  private bool m_EnableOpenUIFormSuccessEvent = true;
  [SerializeField]
  private bool m_EnableOpenUIFormFailureEvent = true;
  [SerializeField]
  private bool m_EnableOpenUIFormUpdateEvent;
  [SerializeField]
  private bool m_EnableOpenUIFormDependencyAssetEvent;
  [SerializeField]
  private bool m_EnableCloseUIFormCompleteEvent = true;
  [SerializeField]
  private float m_InstanceAutoReleaseInterval = 60f;
  [SerializeField]
  private int m_InstanceCapacity = 16 /*0x10*/;
  [SerializeField]
  private float m_InstanceExpireTime = 60f;
  [SerializeField]
  private int m_InstancePriority;
  [SerializeField]
  private Transform m_InstanceRoot;
  [SerializeField]
  private string m_UIFormHelperTypeName = "UnityGameFramework.Runtime.DefaultUIFormHelper";
  [SerializeField]
  private UIFormHelperBase m_CustomUIFormHelper;
  [SerializeField]
  private string m_UIGroupHelperTypeName = "UnityGameFramework.Runtime.DefaultUIGroupHelper";
  [SerializeField]
  private UIGroupHelperBase m_CustomUIGroupHelper;
  [SerializeField]
  private UIComponent.UIGroup[] m_UIGroups;

  public int UIGroupCount => this.m_UIManager.UIGroupCount;

  public float InstanceAutoReleaseInterval
  {
    get => this.m_UIManager.InstanceAutoReleaseInterval;
    set
    {
      this.m_UIManager.InstanceAutoReleaseInterval = this.m_InstanceAutoReleaseInterval = value;
    }
  }

  public int InstanceCapacity
  {
    get => this.m_UIManager.InstanceCapacity;
    set => this.m_UIManager.InstanceCapacity = this.m_InstanceCapacity = value;
  }

  public float InstanceExpireTime
  {
    get => this.m_UIManager.InstanceExpireTime;
    set => this.m_UIManager.InstanceExpireTime = this.m_InstanceExpireTime = value;
  }

  public int InstancePriority
  {
    get => this.m_UIManager.InstancePriority;
    set => this.m_UIManager.InstancePriority = this.m_InstancePriority = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_UIManager = GameFrameworkEntry.GetModule<IUIManager>();
    if (this.m_UIManager == null)
    {
      Log.Fatal("UI manager is invalid.");
    }
    else
    {
      if (this.m_EnableOpenUIFormSuccessEvent)
        this.m_UIManager.OpenUIFormSuccess += new EventHandler<GameFramework.UI.OpenUIFormSuccessEventArgs>(this.OnOpenUIFormSuccess);
      this.m_UIManager.OpenUIFormFailure += new EventHandler<GameFramework.UI.OpenUIFormFailureEventArgs>(this.OnOpenUIFormFailure);
      if (this.m_EnableOpenUIFormUpdateEvent)
        this.m_UIManager.OpenUIFormUpdate += new EventHandler<GameFramework.UI.OpenUIFormUpdateEventArgs>(this.OnOpenUIFormUpdate);
      if (this.m_EnableOpenUIFormDependencyAssetEvent)
        this.m_UIManager.OpenUIFormDependencyAsset += new EventHandler<GameFramework.UI.OpenUIFormDependencyAssetEventArgs>(this.OnOpenUIFormDependencyAsset);
      if (!this.m_EnableCloseUIFormCompleteEvent)
        return;
      this.m_UIManager.CloseUIFormComplete += new EventHandler<GameFramework.UI.CloseUIFormCompleteEventArgs>(this.OnCloseUIFormComplete);
    }
  }

  private void Start()
  {
    BaseComponent component = GameEntry.GetComponent<BaseComponent>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Log.Fatal("Base component is invalid.");
    }
    else
    {
      this.m_EventComponent = GameEntry.GetComponent<EventComponent>();
      if ((UnityEngine.Object) this.m_EventComponent == (UnityEngine.Object) null)
      {
        Log.Fatal("Event component is invalid.");
      }
      else
      {
        if (component.EditorResourceMode)
          this.m_UIManager.SetResourceManager(component.EditorResourceHelper);
        else
          this.m_UIManager.SetResourceManager(GameFrameworkEntry.GetModule<IResourceManager>());
        this.m_UIManager.SetObjectPoolManager(GameFrameworkEntry.GetModule<IObjectPoolManager>());
        this.m_UIManager.InstanceAutoReleaseInterval = this.m_InstanceAutoReleaseInterval;
        this.m_UIManager.InstanceCapacity = this.m_InstanceCapacity;
        this.m_UIManager.InstanceExpireTime = this.m_InstanceExpireTime;
        this.m_UIManager.InstancePriority = this.m_InstancePriority;
        UIFormHelperBase helper = Helper.CreateHelper<UIFormHelperBase>(this.m_UIFormHelperTypeName, this.m_CustomUIFormHelper);
        if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
        {
          Log.Error("Can not create UI form helper.");
        }
        else
        {
          helper.name = "UI Form Helper";
          Transform transform = helper.transform;
          transform.SetParent(this.transform);
          transform.localScale = Vector3.one;
          this.m_UIManager.SetUIFormHelper((IUIFormHelper) helper);
          if ((UnityEngine.Object) this.m_InstanceRoot == (UnityEngine.Object) null)
          {
            this.m_InstanceRoot = new GameObject("UI Form Instances").transform;
            this.m_InstanceRoot.SetParent(this.gameObject.transform);
            this.m_InstanceRoot.localScale = Vector3.one;
          }
          this.m_InstanceRoot.gameObject.layer = LayerMask.NameToLayer("UI");
          for (int index = 0; index < this.m_UIGroups.Length; ++index)
            this.AddUIGroup(this.m_UIGroups[index].Name, this.m_UIGroups[index].Depth);
        }
      }
    }
  }

  public bool HasUIGroup(string uiGroupName) => this.m_UIManager.HasUIGroup(uiGroupName);

  public IUIGroup GetUIGroup(string uiGroupName) => this.m_UIManager.GetUIGroup(uiGroupName);

  public IUIGroup[] GetAllUIGroups() => this.m_UIManager.GetAllUIGroups();

  public void GetAllUIGroups(List<IUIGroup> results) => this.m_UIManager.GetAllUIGroups(results);

  public bool AddUIGroup(string uiGroupName) => this.AddUIGroup(uiGroupName, 0);

  public bool AddUIGroup(string uiGroupName, int depth)
  {
    if (this.m_UIManager.HasUIGroup(uiGroupName))
      return false;
    UIGroupHelperBase helper = Helper.CreateHelper<UIGroupHelperBase>(this.m_UIGroupHelperTypeName, this.m_CustomUIGroupHelper, this.UIGroupCount);
    if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
    {
      Log.Error("Can not create UI group helper.");
      return false;
    }
    helper.name = GameFramework.Utility.Text.Format<string>("UI Group - {0}", uiGroupName);
    helper.gameObject.layer = LayerMask.NameToLayer("UI");
    Transform transform = helper.transform;
    transform.SetParent(this.m_InstanceRoot);
    transform.localScale = Vector3.one;
    return this.m_UIManager.AddUIGroup(uiGroupName, depth, (IUIGroupHelper) helper);
  }

  public bool HasUIForm(int serialId) => this.m_UIManager.HasUIForm(serialId);

  public bool HasUIForm(string uiFormAssetName) => this.m_UIManager.HasUIForm(uiFormAssetName);

  public UIForm GetUIForm(int serialId) => (UIForm) this.m_UIManager.GetUIForm(serialId);

  public UIForm GetUIForm(string uiFormAssetName)
  {
    return (UIForm) this.m_UIManager.GetUIForm(uiFormAssetName);
  }

  public UIForm[] GetUIForms(string uiFormAssetName)
  {
    IUIForm[] uiForms1 = this.m_UIManager.GetUIForms(uiFormAssetName);
    UIForm[] uiForms2 = new UIForm[uiForms1.Length];
    for (int index = 0; index < uiForms1.Length; ++index)
      uiForms2[index] = (UIForm) uiForms1[index];
    return uiForms2;
  }

  public void GetUIForms(string uiFormAssetName, List<UIForm> results)
  {
    if (results == null)
    {
      Log.Error("Results is invalid.");
    }
    else
    {
      results.Clear();
      this.m_UIManager.GetUIForms(uiFormAssetName, this.m_InternalUIFormResults);
      foreach (IUIForm internalUiFormResult in this.m_InternalUIFormResults)
        results.Add((UIForm) internalUiFormResult);
    }
  }

  public UIForm[] GetAllLoadedUIForms()
  {
    IUIForm[] allLoadedUiForms1 = this.m_UIManager.GetAllLoadedUIForms();
    UIForm[] allLoadedUiForms2 = new UIForm[allLoadedUiForms1.Length];
    for (int index = 0; index < allLoadedUiForms1.Length; ++index)
      allLoadedUiForms2[index] = (UIForm) allLoadedUiForms1[index];
    return allLoadedUiForms2;
  }

  public void GetAllLoadedUIForms(List<UIForm> results)
  {
    if (results == null)
    {
      Log.Error("Results is invalid.");
    }
    else
    {
      results.Clear();
      this.m_UIManager.GetAllLoadedUIForms(this.m_InternalUIFormResults);
      foreach (IUIForm internalUiFormResult in this.m_InternalUIFormResults)
        results.Add((UIForm) internalUiFormResult);
    }
  }

  public int[] GetAllLoadingUIFormSerialIds() => this.m_UIManager.GetAllLoadingUIFormSerialIds();

  public void GetAllLoadingUIFormSerialIds(List<int> results)
  {
    this.m_UIManager.GetAllLoadingUIFormSerialIds(results);
  }

  public bool IsLoadingUIForm(int serialId) => this.m_UIManager.IsLoadingUIForm(serialId);

  public bool IsLoadingUIForm(string uiFormAssetName)
  {
    return this.m_UIManager.IsLoadingUIForm(uiFormAssetName);
  }

  public bool IsValidUIForm(UIForm uiForm) => this.m_UIManager.IsValidUIForm((IUIForm) uiForm);

  public int OpenUIForm(string uiFormAssetName, string uiGroupName)
  {
    return this.OpenUIForm(uiFormAssetName, uiGroupName, 0, false, (object) null);
  }

  public int OpenUIForm(string uiFormAssetName, string uiGroupName, int priority)
  {
    return this.OpenUIForm(uiFormAssetName, uiGroupName, priority, false, (object) null);
  }

  public int OpenUIForm(string uiFormAssetName, string uiGroupName, bool pauseCoveredUIForm)
  {
    return this.OpenUIForm(uiFormAssetName, uiGroupName, 0, pauseCoveredUIForm, (object) null);
  }

  public int OpenUIForm(string uiFormAssetName, string uiGroupName, object userData)
  {
    return this.OpenUIForm(uiFormAssetName, uiGroupName, 0, false, userData);
  }

  public int OpenUIForm(
    string uiFormAssetName,
    string uiGroupName,
    int priority,
    bool pauseCoveredUIForm)
  {
    return this.OpenUIForm(uiFormAssetName, uiGroupName, priority, pauseCoveredUIForm, (object) null);
  }

  public int OpenUIForm(string uiFormAssetName, string uiGroupName, int priority, object userData)
  {
    return this.OpenUIForm(uiFormAssetName, uiGroupName, priority, false, userData);
  }

  public int OpenUIForm(
    string uiFormAssetName,
    string uiGroupName,
    bool pauseCoveredUIForm,
    object userData)
  {
    return this.OpenUIForm(uiFormAssetName, uiGroupName, 0, pauseCoveredUIForm, userData);
  }

  public int OpenUIForm(
    string uiFormAssetName,
    string uiGroupName,
    int priority,
    bool pauseCoveredUIForm,
    object userData)
  {
    return this.m_UIManager.OpenUIForm(uiFormAssetName, uiGroupName, priority, pauseCoveredUIForm, userData);
  }

  public void CloseUIForm(int serialId) => this.m_UIManager.CloseUIForm(serialId);

  public void CloseUIForm(int serialId, object userData)
  {
    this.m_UIManager.CloseUIForm(serialId, userData);
  }

  public void CloseUIForm(UIForm uiForm) => this.m_UIManager.CloseUIForm((IUIForm) uiForm);

  public void CloseUIForm(UIForm uiForm, object userData)
  {
    this.m_UIManager.CloseUIForm((IUIForm) uiForm, userData);
  }

  public void CloseAllLoadedUIForms() => this.m_UIManager.CloseAllLoadedUIForms();

  public void CloseAllLoadedUIForms(object userData)
  {
    this.m_UIManager.CloseAllLoadedUIForms(userData);
  }

  public void CloseAllLoadingUIForms() => this.m_UIManager.CloseAllLoadingUIForms();

  public void RefocusUIForm(UIForm uiForm) => this.m_UIManager.RefocusUIForm((IUIForm) uiForm);

  public void RefocusUIForm(UIForm uiForm, object userData)
  {
    this.m_UIManager.RefocusUIForm((IUIForm) uiForm, userData);
  }

  public void SetUIFormInstanceLocked(UIForm uiForm, bool locked)
  {
    if ((UnityEngine.Object) uiForm == (UnityEngine.Object) null)
      return;
    this.m_UIManager.SetUIFormInstanceLocked((object) uiForm.gameObject, locked);
  }

  public void SetUIFormInstancePriority(UIForm uiForm, int priority)
  {
    if ((UnityEngine.Object) uiForm == (UnityEngine.Object) null)
      return;
    this.m_UIManager.SetUIFormInstancePriority((object) uiForm.gameObject, priority);
  }

  private void OnOpenUIFormSuccess(object sender, GameFramework.UI.OpenUIFormSuccessEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) OpenUIFormSuccessEventArgs.Create(e));
  }

  public void OnOpenLuaWindowSuccess(object sender, GameFramework.UI.OpenLuaWindowSuccessEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) OpenLuaWindowSuccessEventArgs.Create(e));
  }

  private void OnOpenUIFormFailure(object sender, GameFramework.UI.OpenUIFormFailureEventArgs e)
  {
    if (!this.m_EnableOpenUIFormFailureEvent)
      return;
    this.m_EventComponent.Fire((object) this, (GameEventArgs) OpenUIFormFailureEventArgs.Create(e));
  }

  private void OnOpenUIFormUpdate(object sender, GameFramework.UI.OpenUIFormUpdateEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) OpenUIFormUpdateEventArgs.Create(e));
  }

  private void OnOpenUIFormDependencyAsset(object sender, GameFramework.UI.OpenUIFormDependencyAssetEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) OpenUIFormDependencyAssetEventArgs.Create(e));
  }

  private void OnCloseUIFormComplete(object sender, GameFramework.UI.CloseUIFormCompleteEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) CloseUIFormCompleteEventArgs.Create(e));
  }

  [Serializable]
  private sealed class UIGroup
  {
    [SerializeField]
    private string m_Name;
    [SerializeField]
    private int m_Depth;

    public string Name => this.m_Name;

    public int Depth => this.m_Depth;
  }
}
