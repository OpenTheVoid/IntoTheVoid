// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.OpenUIFormSuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.UI;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class OpenUIFormSuccessEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (OpenUIFormSuccessEventArgs).GetHashCode();

  public OpenUIFormSuccessEventArgs()
  {
    this.UIForm = (UIForm) null;
    this.Duration = 0.0f;
    this.UserData = (object) null;
  }

  public override int Id => OpenUIFormSuccessEventArgs.EventId;

  public UIForm UIForm { get; private set; }

  public float Duration { get; private set; }

  public object UserData { get; private set; }

  public static OpenUIFormSuccessEventArgs Create(GameFramework.UI.OpenUIFormSuccessEventArgs e)
  {
    OpenUIFormSuccessEventArgs successEventArgs = ReferencePool.Acquire<OpenUIFormSuccessEventArgs>();
    successEventArgs.UIForm = (UIForm) e.UIForm;
    successEventArgs.Duration = e.Duration;
    successEventArgs.UserData = e.UserData;
    return successEventArgs;
  }

  public override void Clear()
  {
    this.UIForm = (UIForm) null;
    this.Duration = 0.0f;
    this.UserData = (object) null;
  }
}
