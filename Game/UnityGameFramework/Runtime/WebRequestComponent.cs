// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.WebRequestComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.WebRequest;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Web Request")]
public sealed class WebRequestComponent : GameFrameworkComponent
{
  private const int DefaultPriority = 0;
  private IWebRequestManager m_WebRequestManager;
  private EventComponent m_EventComponent;
  [SerializeField]
  private Transform m_InstanceRoot;
  [SerializeField]
  private string m_WebRequestAgentHelperTypeName = "UnityGameFramework.Runtime.UnityWebRequestAgentHelper";
  [SerializeField]
  private WebRequestAgentHelperBase m_CustomWebRequestAgentHelper;
  [SerializeField]
  private int m_WebRequestAgentHelperCount = 1;
  [SerializeField]
  private float m_Timeout = 30f;

  public int TotalAgentCount => this.m_WebRequestManager.TotalAgentCount;

  public int FreeAgentCount => this.m_WebRequestManager.FreeAgentCount;

  public int WorkingAgentCount => this.m_WebRequestManager.WorkingAgentCount;

  public int WaitingTaskCount => this.m_WebRequestManager.WaitingTaskCount;

  public float Timeout
  {
    get => this.m_WebRequestManager.Timeout;
    set => this.m_WebRequestManager.Timeout = this.m_Timeout = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_WebRequestManager = GameFrameworkEntry.GetModule<IWebRequestManager>();
    if (this.m_WebRequestManager == null)
    {
      Log.Fatal("Web request manager is invalid.");
    }
    else
    {
      this.m_WebRequestManager.Timeout           =  this.m_Timeout;
      this.m_WebRequestManager.WebRequestStart   += new EventHandler<GameFramework.WebRequest.WebRequestStartEventArgs>(this.OnWebRequestStart);
      this.m_WebRequestManager.WebRequestSuccess += new EventHandler<GameFramework.WebRequest.WebRequestSuccessEventArgs>(this.OnWebRequestSuccess);
      this.m_WebRequestManager.WebRequestFailure += new EventHandler<GameFramework.WebRequest.WebRequestFailureEventArgs>(this.OnWebRequestFailure);
    }
  }

  private void Start()
  {
    this.m_EventComponent = GameEntry.GetComponent<EventComponent>();
    if ((UnityEngine.Object) this.m_EventComponent == (UnityEngine.Object) null)
    {
      Log.Fatal("Event component is invalid.");
    }
    else
    {
      if ((UnityEngine.Object) this.m_InstanceRoot == (UnityEngine.Object) null)
      {
        this.m_InstanceRoot = new GameObject("Web Request Agent Instances").transform;
        this.m_InstanceRoot.SetParent(this.gameObject.transform);
        this.m_InstanceRoot.localScale = Vector3.one;
      }
      for (int index = 0; index < this.m_WebRequestAgentHelperCount; ++index)
        this.AddWebRequestAgentHelper(index);
    }
  }

  public TaskInfo GetWebRequestInfo(int serialId)
  {
    return this.m_WebRequestManager.GetWebRequestInfo(serialId);
  }

  public TaskInfo[] GetWebRequestInfos(string tag)
  {
    return this.m_WebRequestManager.GetWebRequestInfos(tag);
  }

  public void GetAllWebRequestInfos(string tag, List<TaskInfo> results)
  {
    this.m_WebRequestManager.GetAllWebRequestInfos(tag, results);
  }

  public TaskInfo[] GetAllWebRequestInfos() => this.m_WebRequestManager.GetAllWebRequestInfos();

  public void GetAllWebRequestInfos(List<TaskInfo> results)
  {
    this.m_WebRequestManager.GetAllWebRequestInfos(results);
  }

  public int AddWebRequest(string webRequestUri)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, (WWWForm) null, (string) null, 0, (object) null);
  }

  public int AddWebRequest(string webRequestUri, byte[] postData)
  {
    return this.AddWebRequest(webRequestUri, postData, (WWWForm) null, (string) null, 0, (object) null);
  }

  public int AddWebRequest(string webRequestUri, WWWForm wwwForm)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, wwwForm, (string) null, 0, (object) null);
  }

  public int AddWebRequest(string webRequestUri, string tag)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, (WWWForm) null, tag, 0, (object) null);
  }

  public int AddWebRequest(string webRequestUri, int priority)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, (WWWForm) null, (string) null, priority, (object) null);
  }

  public int AddWebRequest(string webRequestUri, object userData)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, (WWWForm) null, (string) null, 0, userData);
  }

  public int AddWebRequest(string webRequestUri, byte[] postData, string tag)
  {
    return this.AddWebRequest(webRequestUri, postData, (WWWForm) null, tag, 0, (object) null);
  }

  public int AddWebRequest(string webRequestUri, WWWForm wwwForm, string tag)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, wwwForm, tag, 0, (object) null);
  }

  public int AddWebRequest(string webRequestUri, byte[] postData, int priority)
  {
    return this.AddWebRequest(webRequestUri, postData, (WWWForm) null, (string) null, priority, (object) null);
  }

  public int AddWebRequest(string webRequestUri, WWWForm wwwForm, int priority)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, wwwForm, (string) null, priority, (object) null);
  }

  public int AddWebRequest(string webRequestUri, byte[] postData, object userData)
  {
    return this.AddWebRequest(webRequestUri, postData, (WWWForm) null, (string) null, 0, userData);
  }

  public int AddWebRequest(string webRequestUri, WWWForm wwwForm, object userData)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, wwwForm, (string) null, 0, userData);
  }

  public int AddWebRequest(string webRequestUri, string tag, int priority)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, (WWWForm) null, tag, priority, (object) null);
  }

  public int AddWebRequest(string webRequestUri, string tag, object userData)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, (WWWForm) null, tag, 0, userData);
  }

  public int AddWebRequest(string webRequestUri, int priority, object userData)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, (WWWForm) null, (string) null, priority, userData);
  }

  public int AddWebRequest(string webRequestUri, byte[] postData, string tag, int priority)
  {
    return this.AddWebRequest(webRequestUri, postData, (WWWForm) null, tag, priority, (object) null);
  }

  public int AddWebRequest(string webRequestUri, WWWForm wwwForm, string tag, int priority)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, wwwForm, tag, priority, (object) null);
  }

  public int AddWebRequest(string webRequestUri, byte[] postData, string tag, object userData)
  {
    return this.AddWebRequest(webRequestUri, postData, (WWWForm) null, tag, 0, userData);
  }

  public int AddWebRequest(string webRequestUri, WWWForm wwwForm, string tag, object userData)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, wwwForm, tag, 0, userData);
  }

  public int AddWebRequest(string webRequestUri, byte[] postData, int priority, object userData)
  {
    return this.AddWebRequest(webRequestUri, postData, (WWWForm) null, (string) null, priority, userData);
  }

  public int AddWebRequest(string webRequestUri, WWWForm wwwForm, int priority, object userData)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, wwwForm, (string) null, priority, userData);
  }

  public int AddWebRequest(string webRequestUri, string tag, int priority, object userData)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, (WWWForm) null, tag, priority, userData);
  }

  public int AddWebRequest(
    string webRequestUri,
    byte[] postData,
    string tag,
    int priority,
    object userData)
  {
    return this.AddWebRequest(webRequestUri, postData, (WWWForm) null, tag, priority, userData);
  }

  public int AddWebRequest(
    string webRequestUri,
    WWWForm wwwForm,
    string tag,
    int priority,
    object userData)
  {
    return this.AddWebRequest(webRequestUri, (byte[]) null, wwwForm, tag, priority, userData);
  }

  public bool RemoveWebRequest(int serialId) => this.m_WebRequestManager.RemoveWebRequest(serialId);

  public int RemoveWebRequests(string tag) => this.m_WebRequestManager.RemoveWebRequests(tag);

  public int RemoveAllWebRequests() => this.m_WebRequestManager.RemoveAllWebRequests();

  private void AddWebRequestAgentHelper(int index)
  {
    WebRequestAgentHelperBase helper = Helper.CreateHelper<WebRequestAgentHelperBase>(this.m_WebRequestAgentHelperTypeName, this.m_CustomWebRequestAgentHelper, index);
    if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
    {
      Log.Error("Can not create web request agent helper.");
    }
    else
    {
      helper.name = GameFramework.Utility.Text.Format<int>("Web Request Agent Helper - {0}", index);
      Transform transform = helper.transform;
      transform.SetParent(this.m_InstanceRoot);
      transform.localScale = Vector3.one;
      this.m_WebRequestManager.AddWebRequestAgentHelper((IWebRequestAgentHelper) helper);
    }
  }

  private int AddWebRequest(
    string webRequestUri,
    byte[] postData,
    WWWForm wwwForm,
    string tag,
    int priority,
    object userData)
  {
    return this.m_WebRequestManager.AddWebRequest(webRequestUri, postData, tag, priority, (object) WWWFormInfo.Create(wwwForm, userData));
  }

  private void OnWebRequestStart(object sender, GameFramework.WebRequest.WebRequestStartEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) WebRequestStartEventArgs.Create(e));
  }

  private void OnWebRequestSuccess(object sender, GameFramework.WebRequest.WebRequestSuccessEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) WebRequestSuccessEventArgs.Create(e));
  }

  private void OnWebRequestFailure(object sender, GameFramework.WebRequest.WebRequestFailureEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) WebRequestFailureEventArgs.Create(e));
  }
}
