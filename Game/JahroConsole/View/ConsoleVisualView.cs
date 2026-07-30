// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ConsoleVisualView
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using JahroConsole.Core.Registry;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;



#nullable disable
namespace JahroConsole.View;

internal class ConsoleVisualView : ConsoleBaseView
{
  public Transform ContentRoot;
  public GameObject GroupLayoutPrefab;
  public GameObject VisualCommandPrefab;
  public RectTransform ModalViewHolderTransform;
  public InputField SearchBar;
  public RectTransform Viewport;
  private ConsoleCommandHolder _commandsHolder;
  private VerticalLayoutGroup _contentLayoutGroup;
  private bool init;

  public ParamsModalView ParamsModalView { get; private set; }

  public void Start()
  {
    this._commandsHolder = ConsoleCommandsRegistry.Holder;
    this._contentLayoutGroup = this.ContentRoot.GetComponent<VerticalLayoutGroup>();
    this.ParamsModalView = this.ModalViewHolderTransform.GetComponentInChildren<ParamsModalView>(true);
    this.BuildGroups();
    this.RefreshSafeArea();
    this.SearchBar.onValueChanged.AddListener(new UnityAction<string>(this.OnSearchBarValueChanged));
  }

  public void OnSearchBarValueChanged(string value)
  {
    foreach (Component component in this.ContentRoot)
    {
      if ((UnityEngine.Object) component.GetComponent<ConsoleGroupLayout>() != (UnityEngine.Object) null)
        Opsive.Shared.Events.EventHandler.ExecuteEvent<string>("EditorSearchGM", value);
    }
  }

  public void CloseModalView()
  {
    if (!((UnityEngine.Object) this.ParamsModalView != (UnityEngine.Object) null))
      return;
    this.ParamsModalView.Close();
  }

  private void BuildGroups()
  {
    foreach (SimpleGroup group in this._commandsHolder.Groups)
      this.CreateGroup(group);
  }

  public void CommandClicked(ConsoleVisualCommand visualCommand)
  {
    this.ParamsModalView.Open(visualCommand, this.MainWindow, this.Viewport);
  }

  protected override void OnActivate()
  {
    if (this.init)
      return;
    this.init = true;
    ProjectSettings projectSettings = ConsoleStorageController.ReadOrCreateProjectSettings();
    List<MethodInfo> methodInfoList = new List<MethodInfo>();
    foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
    {
      if (projectSettings.ActiveAssemblies.Contains(assembly.GetName().Name))
      {
        IEnumerable<MethodInfo> collection1 = ((IEnumerable<System.Type>) assembly.GetTypes()).SelectMany<System.Type, MethodInfo>((Func<System.Type, IEnumerable<MethodInfo>>) (t => (IEnumerable<MethodInfo>) t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))).Where<MethodInfo>((Func<MethodInfo, bool>) (m => m.GetCustomAttributes(typeof (JahroCommandAttribute), false).Length != 0));
        methodInfoList.AddRange(collection1);
        IEnumerable<MethodInfo> collection2 = ((IEnumerable<System.Type>) assembly.GetTypes()).SelectMany<System.Type, MethodInfo>((Func<System.Type, IEnumerable<MethodInfo>>) (t => (IEnumerable<MethodInfo>) t.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod))).Where<MethodInfo>((Func<MethodInfo, bool>) (m => m.GetCustomAttributes(typeof (JahroCommandAttribute), false).Length != 0));
        methodInfoList.AddRange(collection2);
        IEnumerable<MethodInfo> collection3 = ((IEnumerable<System.Type>) assembly.GetTypes()).SelectMany<System.Type, MethodInfo>((Func<System.Type, IEnumerable<MethodInfo>>) (t => (IEnumerable<MethodInfo>) t.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic))).Where<MethodInfo>((Func<MethodInfo, bool>) (m => m.GetCustomAttributes(typeof (JahroCommandAttribute), false).Length != 0));
        methodInfoList.AddRange(collection3);
      }
    }
    ConsoleCommandHolder holder = ConsoleCommandsRegistry.Holder;
    foreach (MethodInfo methodInfo in methodInfoList)
    {
      JahroCommandAttribute attribute = ConsoleVisualView.GetAttribute(methodInfo);
      holder.AddCommandMethod(attribute, methodInfo);
    }
    ConsoleStorageController.LoadState();
    holder.Initialize(ConsoleStorageController.Instance.ConsoleStorage);
  }

  private static JahroCommandAttribute GetAttribute(MethodInfo info)
  {
    return info.GetCustomAttributes(typeof (JahroCommandAttribute), false)[0] as JahroCommandAttribute;
  }

  protected override void OnDeactivate() => this.CloseModalView();

  internal override void OnWindowRectChanged(Rect rect)
  {
    base.OnWindowRectChanged(rect);
    if (!((UnityEngine.Object) this.ParamsModalView != (UnityEngine.Object) null))
      return;
    this.ParamsModalView.Close();
  }

  protected override void OnSafeAreaChanged(Rect safeArea, float scaleFactor)
  {
    base.OnSafeAreaChanged(safeArea, scaleFactor);
    this.RefreshSafeArea();
  }

  private void RefreshSafeArea()
  {
    int left = (int) Mathf.Max(this.SafeArea.x / this.ScaleFactor, 0.0f);
    int right = (int) Mathf.Max(((float) Screen.width - (this.SafeArea.x + this.SafeArea.width)) / this.ScaleFactor, 0.0f);
    if (!((UnityEngine.Object) this._contentLayoutGroup != (UnityEngine.Object) null))
      return;
    this._contentLayoutGroup.padding = new RectOffset(left, right, 0, 0);
  }

  private ConsoleGroupLayout CreateGroup(SimpleGroup group)
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.GroupLayoutPrefab);
    RectTransform component1 = gameObject.GetComponent<RectTransform>();
    component1.SetParent(this.ContentRoot);
    component1.localScale = Vector3.one;
    ConsoleGroupLayout component2 = gameObject.GetComponent<ConsoleGroupLayout>();
    component2.Init(group, this.VisualCommandPrefab, this);
    return component2;
  }
}
