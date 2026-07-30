// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.WebRequestStartEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.WebRequest;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class WebRequestStartEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (WebRequestStartEventArgs).GetHashCode();

  public WebRequestStartEventArgs()
  {
    this.SerialId = 0;
    this.WebRequestUri = (string) null;
    this.UserData = (object) null;
  }

  public override int Id => WebRequestStartEventArgs.EventId;

  public int SerialId { get; private set; }

  public string WebRequestUri { get; private set; }

  public object UserData { get; private set; }

  public static WebRequestStartEventArgs Create(GameFramework.WebRequest.WebRequestStartEventArgs e)
  {
    WWWFormInfo userData = (WWWFormInfo) e.UserData;
    WebRequestStartEventArgs requestStartEventArgs = ReferencePool.Acquire<WebRequestStartEventArgs>();
    requestStartEventArgs.SerialId = e.SerialId;
    requestStartEventArgs.WebRequestUri = e.WebRequestUri;
    requestStartEventArgs.UserData = userData.UserData;
    return requestStartEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.WebRequestUri = (string) null;
    this.UserData = (object) null;
  }
}
