// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraModule.CameraMoveData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.CameraModule;

public class CameraMoveData
{
  public List<Vector3> pathPoints = new List<Vector3>()
  {
    new Vector3(-0.2f, 0.0f, 3f),
    new Vector3(-0.2f, -0.5f, 0.5f)
  };
  public float moveTime = 1f;
  public Ease easeType = Ease.InCubic;
}
