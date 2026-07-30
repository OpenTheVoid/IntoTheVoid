// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.WebRequestAgentHelperBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.WebRequest;
using System;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class WebRequestAgentHelperBase : MonoBehaviour, IWebRequestAgentHelper
{
  public abstract event EventHandler<WebRequestAgentHelperCompleteEventArgs> WebRequestAgentHelperComplete;

  public abstract event EventHandler<WebRequestAgentHelperErrorEventArgs> WebRequestAgentHelperError;

  public abstract void Request(string webRequestUri, object userData);

  public abstract void Request(string webRequestUri, byte[] postData, object userData);

  public abstract void Reset();
}
