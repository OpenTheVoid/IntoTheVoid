// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.ILoadTransitionEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UniRx.Async;

#nullable disable
namespace TPS.RunTime.Map;

public interface ILoadTransitionEffect
{
  void Run(RoomSht roomSht, int val);

  UniTask WaitPlayEnd();

  UniTask WaitLoadEnd();

  void Dispose();
}
