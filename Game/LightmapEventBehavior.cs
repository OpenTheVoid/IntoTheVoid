// Decompiled with JetBrains decompiler
// Type: LightmapEventBehavior
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class LightmapEventBehavior : PlayableBehaviour
{
  public PrefabLightmapData PrefabLightmapData;
  public bool IsActive;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if ((Object) this.PrefabLightmapData == (Object) null)
      return;
    if (this.IsActive)
      this.PrefabLightmapData.ReActive();
    else
      this.ResetLightMap();
  }

  public override void OnGraphStop(Playable playable) => this.ResetLightMap();

  private void ResetLightMap() => Singleton<MapManager>.GetInstance().activeRoom?.ResetLightMap();
}
