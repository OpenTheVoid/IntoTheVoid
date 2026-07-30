// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultSoundHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultSoundHelper : SoundHelperBase
{
  private ResourceComponent m_ResourceComponent;

  public override void ReleaseSoundAsset(object soundAsset)
  {
    this.m_ResourceComponent.UnloadAsset(soundAsset);
  }

  private void Start()
  {
    this.m_ResourceComponent = GameEntry.GetComponent<ResourceComponent>();
    if (!((Object) this.m_ResourceComponent == (Object) null))
      return;
    Log.Fatal("Resource component is invalid.");
  }
}
