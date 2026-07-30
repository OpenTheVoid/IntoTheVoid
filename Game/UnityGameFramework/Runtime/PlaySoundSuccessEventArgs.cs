// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.PlaySoundSuccessEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Sound;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class PlaySoundSuccessEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (PlaySoundSuccessEventArgs).GetHashCode();

  public PlaySoundSuccessEventArgs()
  {
    this.SerialId = 0;
    this.SoundAssetName = (string) null;
    this.SoundAgent = (ISoundAgent) null;
    this.Duration = 0.0f;
    this.BindingEntity = (Entity) null;
    this.UserData = (object) null;
  }

  public override int Id => PlaySoundSuccessEventArgs.EventId;

  public int SerialId { get; private set; }

  public string SoundAssetName { get; private set; }

  public ISoundAgent SoundAgent { get; private set; }

  public float Duration { get; private set; }

  public Entity BindingEntity { get; private set; }

  public object UserData { get; private set; }

  public static PlaySoundSuccessEventArgs Create(GameFramework.Sound.PlaySoundSuccessEventArgs e)
  {
    PlaySoundInfo userData = (PlaySoundInfo) e.UserData;
    PlaySoundSuccessEventArgs successEventArgs = ReferencePool.Acquire<PlaySoundSuccessEventArgs>();
    successEventArgs.SerialId = e.SerialId;
    successEventArgs.SoundAssetName = e.SoundAssetName;
    successEventArgs.SoundAgent = e.SoundAgent;
    successEventArgs.Duration = e.Duration;
    successEventArgs.BindingEntity = userData.BindingEntity;
    successEventArgs.UserData = userData.UserData;
    ReferencePool.Release((IReference) userData);
    return successEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.SoundAssetName = (string) null;
    this.SoundAgent = (ISoundAgent) null;
    this.Duration = 0.0f;
    this.BindingEntity = (Entity) null;
    this.UserData = (object) null;
  }
}
