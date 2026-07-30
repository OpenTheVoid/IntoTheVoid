// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.PlaySoundUpdateEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Sound;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class PlaySoundUpdateEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (PlaySoundUpdateEventArgs).GetHashCode();

  public PlaySoundUpdateEventArgs()
  {
    this.SerialId = 0;
    this.SoundAssetName = (string) null;
    this.SoundGroupName = (string) null;
    this.PlaySoundParams = (PlaySoundParams) null;
    this.Progress = 0.0f;
    this.BindingEntity = (Entity) null;
    this.UserData = (object) null;
  }

  public override int Id => PlaySoundUpdateEventArgs.EventId;

  public int SerialId { get; private set; }

  public string SoundAssetName { get; private set; }

  public string SoundGroupName { get; private set; }

  public PlaySoundParams PlaySoundParams { get; private set; }

  public float Progress { get; private set; }

  public Entity BindingEntity { get; private set; }

  public object UserData { get; private set; }

  public static PlaySoundUpdateEventArgs Create(GameFramework.Sound.PlaySoundUpdateEventArgs e)
  {
    PlaySoundInfo userData = (PlaySoundInfo) e.UserData;
    PlaySoundUpdateEventArgs soundUpdateEventArgs = ReferencePool.Acquire<PlaySoundUpdateEventArgs>();
    soundUpdateEventArgs.SerialId = e.SerialId;
    soundUpdateEventArgs.SoundAssetName = e.SoundAssetName;
    soundUpdateEventArgs.SoundGroupName = e.SoundGroupName;
    soundUpdateEventArgs.PlaySoundParams = e.PlaySoundParams;
    soundUpdateEventArgs.Progress = e.Progress;
    soundUpdateEventArgs.BindingEntity = userData.BindingEntity;
    soundUpdateEventArgs.UserData = userData.UserData;
    return soundUpdateEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.SoundAssetName = (string) null;
    this.SoundGroupName = (string) null;
    this.PlaySoundParams = (PlaySoundParams) null;
    this.Progress = 0.0f;
    this.BindingEntity = (Entity) null;
    this.UserData = (object) null;
  }
}
