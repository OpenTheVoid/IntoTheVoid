// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.WebRequestFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.WebRequest;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class WebRequestFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (WebRequestFailureEventArgs).GetHashCode();

  public WebRequestFailureEventArgs()
  {
    this.SerialId = 0;
    this.WebRequestUri = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }

  public override int Id => WebRequestFailureEventArgs.EventId;

  public int SerialId { get; private set; }

  public string WebRequestUri { get; private set; }

  public string ErrorMessage { get; private set; }

  public object UserData { get; private set; }

  public static WebRequestFailureEventArgs Create(GameFramework.WebRequest.WebRequestFailureEventArgs e)
  {
    WWWFormInfo userData = (WWWFormInfo) e.UserData;
    WebRequestFailureEventArgs failureEventArgs = ReferencePool.Acquire<WebRequestFailureEventArgs>();
    failureEventArgs.SerialId = e.SerialId;
    failureEventArgs.WebRequestUri = e.WebRequestUri;
    failureEventArgs.ErrorMessage = e.ErrorMessage;
    failureEventArgs.UserData = userData.UserData;
    ReferencePool.Release((IReference) userData);
    return failureEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.WebRequestUri = (string) null;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }
}
