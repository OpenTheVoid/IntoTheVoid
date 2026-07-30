// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.OpenLuaWindowSuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.UI;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class OpenLuaWindowSuccessEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (OpenLuaWindowSuccessEventArgs).GetHashCode();

  public OpenLuaWindowSuccessEventArgs()
  {
    this.Window = (GameObject) null;
    this.UserData = (object) null;
  }

  public override int Id => OpenLuaWindowSuccessEventArgs.EventId;

  public GameObject Window { get; private set; }

  public object UserData { get; private set; }

  public static OpenLuaWindowSuccessEventArgs Create(GameFramework.UI.OpenLuaWindowSuccessEventArgs e)
  {
    OpenLuaWindowSuccessEventArgs successEventArgs = ReferencePool.Acquire<OpenLuaWindowSuccessEventArgs>();
    successEventArgs.Window = e.Window;
    successEventArgs.UserData = e.UserData;
    return successEventArgs;
  }

  public override void Clear()
  {
    this.Window = (GameObject) null;
    this.UserData = (object) null;
  }
}
