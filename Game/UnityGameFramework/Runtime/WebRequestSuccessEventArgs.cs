// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.WebRequestSuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.WebRequest;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class WebRequestSuccessEventArgs : GameEventArgs
{
  private byte[] m_WebResponseBytes;
  public static readonly int EventId = typeof (WebRequestSuccessEventArgs).GetHashCode();

  public WebRequestSuccessEventArgs()
  {
    this.SerialId = 0;
    this.WebRequestUri = (string) null;
    this.m_WebResponseBytes = (byte[]) null;
    this.UserData = (object) null;
  }

  public override int Id => WebRequestSuccessEventArgs.EventId;

  public int SerialId { get; private set; }

  public string WebRequestUri { get; private set; }

  public object UserData { get; private set; }

  public byte[] GetWebResponseBytes() => this.m_WebResponseBytes;

  public static WebRequestSuccessEventArgs Create(GameFramework.WebRequest.WebRequestSuccessEventArgs e)
  {
    WWWFormInfo userData = (WWWFormInfo) e.UserData;
    WebRequestSuccessEventArgs successEventArgs = ReferencePool.Acquire<WebRequestSuccessEventArgs>();
    successEventArgs.SerialId = e.SerialId;
    successEventArgs.WebRequestUri = e.WebRequestUri;
    successEventArgs.m_WebResponseBytes = e.GetWebResponseBytes();
    successEventArgs.UserData = userData.UserData;
    ReferencePool.Release((IReference) userData);
    return successEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.WebRequestUri = (string) null;
    this.m_WebResponseBytes = (byte[]) null;
    this.UserData = (object) null;
  }
}
