// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.PlaySoundDependencyAssetEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Sound;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class PlaySoundDependencyAssetEventArgs : GameEventArgs
{
  public static readonly int EventId = typeof (PlaySoundDependencyAssetEventArgs).GetHashCode();

  public PlaySoundDependencyAssetEventArgs()
  {
    this.SerialId = 0;
    this.SoundAssetName = (string) null;
    this.SoundGroupName = (string) null;
    this.PlaySoundParams = (PlaySoundParams) null;
    this.DependencyAssetName = (string) null;
    this.LoadedCount = 0;
    this.TotalCount = 0;
    this.BindingEntity = (Entity) null;
    this.UserData = (object) null;
  }

  public override int Id => PlaySoundDependencyAssetEventArgs.EventId;

  public int SerialId { get; private set; }

  public string SoundAssetName { get; private set; }

  public string SoundGroupName { get; private set; }

  public PlaySoundParams PlaySoundParams { get; private set; }

  public string DependencyAssetName { get; private set; }

  public int LoadedCount { get; private set; }

  public int TotalCount { get; private set; }

  public Entity BindingEntity { get; private set; }

  public object UserData { get; private set; }

  public static PlaySoundDependencyAssetEventArgs Create(GameFramework.Sound.PlaySoundDependencyAssetEventArgs e)
  {
    PlaySoundInfo userData = (PlaySoundInfo) e.UserData;
    PlaySoundDependencyAssetEventArgs dependencyAssetEventArgs = ReferencePool.Acquire<PlaySoundDependencyAssetEventArgs>();
    dependencyAssetEventArgs.SerialId = e.SerialId;
    dependencyAssetEventArgs.SoundAssetName = e.SoundAssetName;
    dependencyAssetEventArgs.SoundGroupName = e.SoundGroupName;
    dependencyAssetEventArgs.PlaySoundParams = e.PlaySoundParams;
    dependencyAssetEventArgs.DependencyAssetName = e.DependencyAssetName;
    dependencyAssetEventArgs.LoadedCount = e.LoadedCount;
    dependencyAssetEventArgs.TotalCount = e.TotalCount;
    dependencyAssetEventArgs.BindingEntity = userData.BindingEntity;
    dependencyAssetEventArgs.UserData = userData.UserData;
    return dependencyAssetEventArgs;
  }

  public override void Clear()
  {
    this.SerialId = 0;
    this.SoundAssetName = (string) null;
    this.SoundGroupName = (string) null;
    this.PlaySoundParams = (PlaySoundParams) null;
    this.DependencyAssetName = (string) null;
    this.LoadedCount = 0;
    this.TotalCount = 0;
    this.BindingEntity = (Entity) null;
    this.UserData = (object) null;
  }
}
