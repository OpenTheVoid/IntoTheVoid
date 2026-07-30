// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Formation.Formation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Formation;

[AddComponentMenu("TPS/Formation")]
public class Formation : MonoBehaviour
{
  [SerializeField]
  public Point[] points = new Point[0];
  private int mID;

  public int ID => this.mID;

  public void ReloadFormation(PointFormationData formation)
  {
    if (formation == null)
      return;
    for (var index = 0; index < formation.points.Length; index++)
    {
      Point point = formation.points[index];
      ref Point local = ref point;
    }
    this.mID = formation.id;
  }
}
