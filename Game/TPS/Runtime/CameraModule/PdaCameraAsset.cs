// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraModule.PdaCameraAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.CameraModule;

[CreateAssetMenu(fileName = "PdaCameraAsset", menuName = "Setting/PdaCameraAsset")]
public class PdaCameraAsset : SerializedScriptableObject
{
  public int pdaOpenPoseIndex;
  public int pdaIdlePoseIndex = 1;
  public int pdaClosePoseIndex = 2;
  public PointType pointType = PointType.head;
  public Vector3 pointOffset = Vector3.zero;
  public List<CameraMoveData> startPdaList = new List<CameraMoveData>()
  {
    new CameraMoveData()
  };
  public CameraMoveData exitPdaData;
}
