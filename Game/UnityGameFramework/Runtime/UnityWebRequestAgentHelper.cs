// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.UnityWebRequestAgentHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.WebRequest;
using System;
using UnityEngine.Networking;

#nullable disable
namespace UnityGameFramework.Runtime;

public class UnityWebRequestAgentHelper : WebRequestAgentHelperBase, IDisposable
{
  private UnityWebRequest m_UnityWebRequest;
  private bool m_Disposed;
  private EventHandler<WebRequestAgentHelperCompleteEventArgs> m_WebRequestAgentHelperCompleteEventHandler;
  private EventHandler<WebRequestAgentHelperErrorEventArgs> m_WebRequestAgentHelperErrorEventHandler;

  public override event EventHandler<WebRequestAgentHelperCompleteEventArgs> WebRequestAgentHelperComplete
  {
    add => this.m_WebRequestAgentHelperCompleteEventHandler += value;
    remove => this.m_WebRequestAgentHelperCompleteEventHandler -= value;
  }

  public override event EventHandler<WebRequestAgentHelperErrorEventArgs> WebRequestAgentHelperError
  {
    add => this.m_WebRequestAgentHelperErrorEventHandler += value;
    remove => this.m_WebRequestAgentHelperErrorEventHandler -= value;
  }

  public override void Request(string webRequestUri, object userData)
  {
    if (this.m_WebRequestAgentHelperCompleteEventHandler == null || this.m_WebRequestAgentHelperErrorEventHandler == null)
    {
      Log.Fatal("Web request agent helper handler is invalid.");
    }
    else
    {
      WWWFormInfo wwwFormInfo = (WWWFormInfo) userData;
      this.m_UnityWebRequest = wwwFormInfo.WWWForm != null ? UnityWebRequest.Post(webRequestUri, wwwFormInfo.WWWForm) : UnityWebRequest.Get(webRequestUri);
      this.m_UnityWebRequest.SendWebRequest();
    }
  }

  public override void Request(string webRequestUri, byte[] postData, object userData)
  {
    if (this.m_WebRequestAgentHelperCompleteEventHandler == null || this.m_WebRequestAgentHelperErrorEventHandler == null)
    {
      Log.Fatal("Web request agent helper handler is invalid.");
    }
    else
    {
      this.m_UnityWebRequest = UnityWebRequest.Post(webRequestUri, Utility.Converter.GetString(postData));
      this.m_UnityWebRequest.SendWebRequest();
    }
  }

  public override void Reset()
  {
    if (this.m_UnityWebRequest == null)
      return;
    this.m_UnityWebRequest.Dispose();
    this.m_UnityWebRequest = (UnityWebRequest) null;
  }

  public void Dispose()
  {
    this.Dispose(true);
    GC.SuppressFinalize((object) this);
  }

  protected virtual void Dispose(bool disposing)
  {
    if (this.m_Disposed)
      return;
    if (disposing && this.m_UnityWebRequest != null)
    {
      this.m_UnityWebRequest.Dispose();
      this.m_UnityWebRequest = (UnityWebRequest) null;
    }
    this.m_Disposed = true;
  }

  private void Update()
  {
    if (this.m_UnityWebRequest == null || !this.m_UnityWebRequest.isDone)
      return;
    if (this.m_UnityWebRequest.result != UnityWebRequest.Result.Success)
    {
      WebRequestAgentHelperErrorEventArgs e = WebRequestAgentHelperErrorEventArgs.Create(this.m_UnityWebRequest.error);
      this.m_WebRequestAgentHelperErrorEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
    else
    {
      if (!this.m_UnityWebRequest.downloadHandler.isDone)
        return;
      WebRequestAgentHelperCompleteEventArgs e = WebRequestAgentHelperCompleteEventArgs.Create(this.m_UnityWebRequest.downloadHandler.data);
      this.m_WebRequestAgentHelperCompleteEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
  }
}
