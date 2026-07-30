// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.CloseUIFormCompleteEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.UI;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class CloseUIFormCompleteEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (CloseUIFormCompleteEventArgs).GetHashCode();

  public CloseUIFormCompleteEventArgs()
  {
    this.SerialId = 0;
    this.UIFormAssetName = (string) null;
    this.UIGroup = (IUIGroup) null;
    this.UserData = (object) null;
  }

  public override int Id => CloseUIFormCompleteEventArgs.EventId;

  public int SerialId { get; private set; }

  public string UIFormAssetName { get; private set; }

  public IUIGroup UIGroup { get; private set; }

  public object UserData { get; private set; }

  public static CloseUIFormCompleteEventArgs Create(GameFramework.UI.CloseUIFormCompleteEventArgs e)
  {
    CloseUIFormCompleteEventArgs completeEventArgs = ReferencePool.Acquire<CloseUIFormCompleteEventArgs>();
    completeEventArgs.SerialId = e.SerialId;
    completeEventArgs.UIFormAssetName = e.UIFormAssetName;
    completeEventArgs.UIGroup = e.UIGroup;
    completeEventArgs.UserData = e.UserData;
    return completeEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.UIFormAssetName = (string) null;
    this.UIGroup = (IUIGroup) null;
    this.UserData = (object) null;
  }
}
