// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.PlaySoundFailureEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Sound;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class PlaySoundFailureEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (PlaySoundFailureEventArgs).GetHashCode();

  public PlaySoundFailureEventArgs()
  {
    this.SerialId = 0;
    this.SoundAssetName = (string) null;
    this.SoundGroupName = (string) null;
    this.PlaySoundParams = (PlaySoundParams) null;
    this.BindingEntity = (Entity) null;
    this.ErrorCode = (PlaySoundErrorCode) 0;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }

  public override int Id => PlaySoundFailureEventArgs.EventId;

  public int SerialId { get; private set; }

  public string SoundAssetName { get; private set; }

  public string SoundGroupName { get; private set; }

  public PlaySoundParams PlaySoundParams { get; private set; }

  public Entity BindingEntity { get; private set; }

  public PlaySoundErrorCode ErrorCode { get; private set; }

  public string ErrorMessage { get; private set; }

  public object UserData { get; private set; }

  public static PlaySoundFailureEventArgs Create(GameFramework.Sound.PlaySoundFailureEventArgs e)
  {
    PlaySoundInfo userData = (PlaySoundInfo) e.UserData;
    PlaySoundFailureEventArgs failureEventArgs = ReferencePool.Acquire<PlaySoundFailureEventArgs>();
    failureEventArgs.SerialId = e.SerialId;
    failureEventArgs.SoundAssetName = e.SoundAssetName;
    failureEventArgs.SoundGroupName = e.SoundGroupName;
    failureEventArgs.PlaySoundParams = e.PlaySoundParams;
    failureEventArgs.BindingEntity = userData.BindingEntity;
    failureEventArgs.ErrorCode = e.ErrorCode;
    failureEventArgs.ErrorMessage = e.ErrorMessage;
    failureEventArgs.UserData = userData.UserData;
    ReferencePool.Release((IReference) userData);
    return failureEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.SoundAssetName = (string) null;
    this.SoundGroupName = (string) null;
    this.PlaySoundParams = (PlaySoundParams) null;
    this.BindingEntity = (Entity) null;
    this.ErrorCode = (PlaySoundErrorCode) 0;
    this.ErrorMessage = (string) null;
    this.UserData = (object) null;
  }
}
