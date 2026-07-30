// Decompiled with JetBrains decompiler
// Type: IAxisOfRotUnitPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public interface IAxisOfRotUnitPoint
{
  BeObject BeObject { get; }

  Vector3 GetAxisOfRotPointPos(TPSData.PointType pointType, out int index, out GameObject obj);

  void RegisterAxisOfRotPointObj(TPSData.PointType pointType, int index, GameObject eff);

  void RemoveAxisOfRotPointObj(TPSData.PointType pointType, int index, GameObject eff);

  float GetAxisOfRotSpeed(TPSData.PointType pointType);

  float GetAxisOfRotRider(TPSData.PointType pointType);

  GameObject GetPointObj(TPSData.PointType pointType);

  void SetPointObj(TPSData.PointType pointType, GameObject obj);
}
