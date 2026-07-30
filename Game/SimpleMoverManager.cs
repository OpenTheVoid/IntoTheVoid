// Decompiled with JetBrains decompiler
// Type: SimpleMoverManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class SimpleMoverManager : MonoBehaviour
{
  private MapInputProcessor mapInputProcessor;
  private SimpleMover mapMover;

  private void Awake()
  {
    this.mapInputProcessor = new MapInputProcessor(Singleton<CameraManager>.instance.MainCamera.gameObject, (IMapInput) new MapPCInput());
    this.mapInputProcessor.UseOriginMouseOffset = true;
    this.mapMover = new SimpleMover(this.gameObject, this.mapInputProcessor);
  }

  private void Update()
  {
    this.mapInputProcessor.TickScrollEvent();
    this.mapInputProcessor.TickBtnEvent();
    this.mapMover.Update(Time.deltaTime);
  }
}
