// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.ISpawnerAppear
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public interface ISpawnerAppear
{
  BeObject GetAppearObject(int waveID, string configID);

  void ShowAppearObject(int waveID, string configID);

  int GetAppearTimeLineIndex(int waveID);

  Vector3 GetAppearTimeLineObjectTargetPos(int waveID);

  Quaternion GetTimeLineLinkEntityRot(int waveID);
}
