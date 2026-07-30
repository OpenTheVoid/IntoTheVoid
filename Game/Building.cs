// Decompiled with JetBrains decompiler
// Type: Building
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class Building : MonoBehaviour
{
  private bool tempPos_m4_p4;
  private bool tempPos_m3_p4;
  private bool tempPos_m2_p4;
  private bool tempPos_m1_p4;
  private bool tempPos_0_p4;
  private bool tempPos_p1_p4;
  private bool tempPos_p2_p4;
  private bool tempPos_p3_p4;
  private bool tempPos_p4_p4;
  private bool tempPos_m4_p3;
  private bool tempPos_m3_p3;
  private bool tempPos_m2_p3;
  private bool tempPos_m1_p3;
  private bool tempPos_0_p3;
  private bool tempPos_p1_p3;
  private bool tempPos_p2_p3;
  private bool tempPos_p3_p3;
  private bool tempPos_p4_p3;
  private bool tempPos_m4_p2;
  private bool tempPos_m3_p2;
  private bool tempPos_m2_p2;
  private bool tempPos_m1_p2;
  private bool tempPos_0_p2;
  private bool tempPos_p1_p2;
  private bool tempPos_p2_p2;
  private bool tempPos_p3_p2;
  private bool tempPos_p4_p2;
  private bool tempPos_m4_p1;
  private bool tempPos_m3_p1;
  private bool tempPos_m2_p1;
  private bool tempPos_m1_p1;
  private bool tempPos_0_p1;
  private bool tempPos_p1_p1;
  private bool tempPos_p2_p1;
  private bool tempPos_p3_p1;
  private bool tempPos_p4_p1;
  private bool tempPos_m4_0;
  private bool tempPos_m3_0;
  private bool tempPos_m2_0;
  private bool tempPos_m1_0;
  private bool tempPos_0_0;
  private bool tempPos_p1_0;
  private bool tempPos_p2_0;
  private bool tempPos_p3_0;
  private bool tempPos_p4_0;
  private bool tempPos_m4_m1;
  private bool tempPos_m3_m1;
  private bool tempPos_m2_m1;
  private bool tempPos_m1_m1;
  private bool tempPos_0_m1;
  private bool tempPos_p1_m1;
  private bool tempPos_p2_m1;
  private bool tempPos_p3_m1;
  private bool tempPos_p4_m1;
  private bool tempPos_m4_m2;
  private bool tempPos_m3_m2;
  private bool tempPos_m2_m2;
  private bool tempPos_m1_m2;
  private bool tempPos_0_m2;
  private bool tempPos_p1_m2;
  private bool tempPos_p2_m2;
  private bool tempPos_p3_m2;
  private bool tempPos_p4_m2;
  private bool tempPos_m4_m3;
  private bool tempPos_m3_m3;
  private bool tempPos_m2_m3;
  private bool tempPos_m1_m3;
  private bool tempPos_0_m3;
  private bool tempPos_p1_m3;
  private bool tempPos_p2_m3;
  private bool tempPos_p3_m3;
  private bool tempPos_p4_m3;
  private bool tempPos_m4_m4;
  private bool tempPos_m3_m4;
  private bool tempPos_m2_m4;
  private bool tempPos_m1_m4;
  private bool tempPos_0_m4;
  private bool tempPos_p1_m4;
  private bool tempPos_p2_m4;
  private bool tempPos_p3_m4;
  private bool tempPos_p4_m4;
  [SerializeField]
  private int prefabId;
  [SerializeField]
  private bool moveOnPoints;
  [Min(0.0f)]
  [SerializeField]
  private int buildTime;
  [SerializeField]
  private Building.ObjectSize objectSize;

  public Building.ObjectSize objSize
  {
    get => this.objectSize;
    set => this.objectSize = value;
  }

  public int PrefabId => this.prefabId;

  public bool MoveOnPoints => this.moveOnPoints;

  public int BuildTime => this.buildTime;

  public void SaveStartChecks()
  {
    this.tempPos_m4_p4 = this.objectSize.pos_m4_p4;
    this.tempPos_m3_p4 = this.objectSize.pos_m3_p4;
    this.tempPos_m2_p4 = this.objectSize.pos_m2_p4;
    this.tempPos_m1_p4 = this.objectSize.pos_m1_p4;
    this.tempPos_0_p4 = this.objectSize.pos_0_p4;
    this.tempPos_p1_p4 = this.objectSize.pos_p1_p4;
    this.tempPos_p2_p4 = this.objectSize.pos_p2_p4;
    this.tempPos_p3_p4 = this.objectSize.pos_p3_p4;
    this.tempPos_p4_p4 = this.objectSize.pos_p4_p4;
    this.tempPos_m4_p3 = this.objectSize.pos_m4_p3;
    this.tempPos_m3_p3 = this.objectSize.pos_m3_p3;
    this.tempPos_m2_p3 = this.objectSize.pos_m2_p3;
    this.tempPos_m1_p3 = this.objectSize.pos_m1_p3;
    this.tempPos_0_p3 = this.objectSize.pos_0_p3;
    this.tempPos_p1_p3 = this.objectSize.pos_p1_p3;
    this.tempPos_p2_p3 = this.objectSize.pos_p2_p3;
    this.tempPos_p3_p3 = this.objectSize.pos_p3_p3;
    this.tempPos_p4_p3 = this.objectSize.pos_p4_p3;
    this.tempPos_m4_p2 = this.objectSize.pos_m4_p2;
    this.tempPos_m3_p2 = this.objectSize.pos_m3_p2;
    this.tempPos_m2_p2 = this.objectSize.pos_m2_p2;
    this.tempPos_m1_p2 = this.objectSize.pos_m1_p2;
    this.tempPos_0_p2 = this.objectSize.pos_0_p2;
    this.tempPos_p1_p2 = this.objectSize.pos_p1_p2;
    this.tempPos_p2_p2 = this.objectSize.pos_p2_p2;
    this.tempPos_p3_p2 = this.objectSize.pos_p3_p2;
    this.tempPos_p4_p2 = this.objectSize.pos_p4_p2;
    this.tempPos_m4_p1 = this.objectSize.pos_m4_p1;
    this.tempPos_m3_p1 = this.objectSize.pos_m3_p1;
    this.tempPos_m2_p1 = this.objectSize.pos_m2_p1;
    this.tempPos_m1_p1 = this.objectSize.pos_m1_p1;
    this.tempPos_0_p1 = this.objectSize.pos_0_p1;
    this.tempPos_p1_p1 = this.objectSize.pos_p1_p1;
    this.tempPos_p2_p1 = this.objectSize.pos_p2_p1;
    this.tempPos_p3_p1 = this.objectSize.pos_p3_p1;
    this.tempPos_p4_p1 = this.objectSize.pos_p4_p1;
    this.tempPos_m4_0 = this.objectSize.pos_m4_0;
    this.tempPos_m3_0 = this.objectSize.pos_m3_0;
    this.tempPos_m2_0 = this.objectSize.pos_m2_0;
    this.tempPos_m1_0 = this.objectSize.pos_m1_0;
    this.tempPos_0_0 = this.objectSize.pos_0_0;
    this.tempPos_p1_0 = this.objectSize.pos_p1_0;
    this.tempPos_p2_0 = this.objectSize.pos_p2_0;
    this.tempPos_p3_0 = this.objectSize.pos_p3_0;
    this.tempPos_p4_0 = this.objectSize.pos_p4_0;
    this.tempPos_m4_m1 = this.objectSize.pos_m4_m1;
    this.tempPos_m3_m1 = this.objectSize.pos_m3_m1;
    this.tempPos_m2_m1 = this.objectSize.pos_m2_m1;
    this.tempPos_m1_m1 = this.objectSize.pos_m1_m1;
    this.tempPos_0_m1 = this.objectSize.pos_0_m1;
    this.tempPos_p1_m1 = this.objectSize.pos_p1_m1;
    this.tempPos_p2_m1 = this.objectSize.pos_p2_m1;
    this.tempPos_p3_m1 = this.objectSize.pos_p3_m1;
    this.tempPos_p4_m1 = this.objectSize.pos_p4_m1;
    this.tempPos_m4_m2 = this.objectSize.pos_m4_m2;
    this.tempPos_m3_m2 = this.objectSize.pos_m3_m2;
    this.tempPos_m2_m2 = this.objectSize.pos_m2_m2;
    this.tempPos_m1_m2 = this.objectSize.pos_m1_m2;
    this.tempPos_0_m2 = this.objectSize.pos_0_m2;
    this.tempPos_p1_m2 = this.objectSize.pos_p1_m2;
    this.tempPos_p2_m2 = this.objectSize.pos_p2_m2;
    this.tempPos_p3_m2 = this.objectSize.pos_p3_m2;
    this.tempPos_p4_m2 = this.objectSize.pos_p4_m2;
    this.tempPos_m4_m3 = this.objectSize.pos_m4_m3;
    this.tempPos_m3_m3 = this.objectSize.pos_m3_m3;
    this.tempPos_m2_m3 = this.objectSize.pos_m2_m3;
    this.tempPos_m1_m3 = this.objectSize.pos_m1_m3;
    this.tempPos_0_m3 = this.objectSize.pos_0_m3;
    this.tempPos_p1_m3 = this.objectSize.pos_p1_m3;
    this.tempPos_p2_m3 = this.objectSize.pos_p2_m3;
    this.tempPos_p3_m3 = this.objectSize.pos_p3_m3;
    this.tempPos_p4_m3 = this.objectSize.pos_p4_m3;
    this.tempPos_m4_m4 = this.objectSize.pos_m4_m4;
    this.tempPos_m3_m4 = this.objectSize.pos_m3_m4;
    this.tempPos_m2_m4 = this.objectSize.pos_m2_m4;
    this.tempPos_m1_m4 = this.objectSize.pos_m1_m4;
    this.tempPos_0_m4 = this.objectSize.pos_0_m4;
    this.tempPos_p1_m4 = this.objectSize.pos_p1_m4;
    this.tempPos_p2_m4 = this.objectSize.pos_p2_m4;
    this.tempPos_p3_m4 = this.objectSize.pos_p3_m4;
    this.tempPos_p4_m4 = this.objectSize.pos_p4_m4;
  }

  public void ResetStartChecks()
  {
    this.objectSize.pos_m4_p4 = this.tempPos_m4_p4;
    this.objectSize.pos_m3_p4 = this.tempPos_m3_p4;
    this.objectSize.pos_m2_p4 = this.tempPos_m2_p4;
    this.objectSize.pos_m1_p4 = this.tempPos_m1_p4;
    this.objectSize.pos_0_p4 = this.tempPos_0_p4;
    this.objectSize.pos_p1_p4 = this.tempPos_p1_p4;
    this.objectSize.pos_p2_p4 = this.tempPos_p2_p4;
    this.objectSize.pos_p3_p4 = this.tempPos_p3_p4;
    this.objectSize.pos_p4_p4 = this.tempPos_p4_p4;
    this.objectSize.pos_m4_p3 = this.tempPos_m4_p3;
    this.objectSize.pos_m3_p3 = this.tempPos_m3_p3;
    this.objectSize.pos_m2_p3 = this.tempPos_m2_p3;
    this.objectSize.pos_m1_p3 = this.tempPos_m1_p3;
    this.objectSize.pos_0_p3 = this.tempPos_0_p3;
    this.objectSize.pos_p1_p3 = this.tempPos_p1_p3;
    this.objectSize.pos_p2_p3 = this.tempPos_p2_p3;
    this.objectSize.pos_p3_p3 = this.tempPos_p3_p3;
    this.objectSize.pos_p4_p3 = this.tempPos_p4_p3;
    this.objectSize.pos_m4_p2 = this.tempPos_m4_p2;
    this.objectSize.pos_m3_p2 = this.tempPos_m3_p2;
    this.objectSize.pos_m2_p2 = this.tempPos_m2_p2;
    this.objectSize.pos_m1_p2 = this.tempPos_m1_p2;
    this.objectSize.pos_0_p2 = this.tempPos_0_p2;
    this.objectSize.pos_p1_p2 = this.tempPos_p1_p2;
    this.objectSize.pos_p2_p2 = this.tempPos_p2_p2;
    this.objectSize.pos_p3_p2 = this.tempPos_p3_p2;
    this.objectSize.pos_p4_p2 = this.tempPos_p4_p2;
    this.objectSize.pos_m4_p1 = this.tempPos_m4_p1;
    this.objectSize.pos_m3_p1 = this.tempPos_m3_p1;
    this.objectSize.pos_m2_p1 = this.tempPos_m2_p1;
    this.objectSize.pos_m1_p1 = this.tempPos_m1_p1;
    this.objectSize.pos_0_p1 = this.tempPos_0_p1;
    this.objectSize.pos_p1_p1 = this.tempPos_p1_p1;
    this.objectSize.pos_p2_p1 = this.tempPos_p2_p1;
    this.objectSize.pos_p3_p1 = this.tempPos_p3_p1;
    this.objectSize.pos_p4_p1 = this.tempPos_p4_p1;
    this.objectSize.pos_m4_0 = this.tempPos_m4_0;
    this.objectSize.pos_m3_0 = this.tempPos_m3_0;
    this.objectSize.pos_m2_0 = this.tempPos_m2_0;
    this.objectSize.pos_m1_0 = this.tempPos_m1_0;
    this.objectSize.pos_0_0 = this.tempPos_0_0;
    this.objectSize.pos_p1_0 = this.tempPos_p1_0;
    this.objectSize.pos_p2_0 = this.tempPos_p2_0;
    this.objectSize.pos_p3_0 = this.tempPos_p3_0;
    this.objectSize.pos_p4_0 = this.tempPos_p4_0;
    this.objectSize.pos_m4_m1 = this.tempPos_m4_m1;
    this.objectSize.pos_m3_m1 = this.tempPos_m3_m1;
    this.objectSize.pos_m2_m1 = this.tempPos_m2_m1;
    this.objectSize.pos_m1_m1 = this.tempPos_m1_m1;
    this.objectSize.pos_0_m1 = this.tempPos_0_m1;
    this.objectSize.pos_p1_m1 = this.tempPos_p1_m1;
    this.objectSize.pos_p2_m1 = this.tempPos_p2_m1;
    this.objectSize.pos_p3_m1 = this.tempPos_p3_m1;
    this.objectSize.pos_p4_m1 = this.tempPos_p4_m1;
    this.objectSize.pos_m4_m2 = this.tempPos_m4_m2;
    this.objectSize.pos_m3_m2 = this.tempPos_m3_m2;
    this.objectSize.pos_m2_m2 = this.tempPos_m2_m2;
    this.objectSize.pos_m1_m2 = this.tempPos_m1_m2;
    this.objectSize.pos_0_m2 = this.tempPos_0_m2;
    this.objectSize.pos_p1_m2 = this.tempPos_p1_m2;
    this.objectSize.pos_p2_m2 = this.tempPos_p2_m2;
    this.objectSize.pos_p3_m2 = this.tempPos_p3_m2;
    this.objectSize.pos_p4_m2 = this.tempPos_p4_m2;
    this.objectSize.pos_m4_m3 = this.tempPos_m4_m3;
    this.objectSize.pos_m3_m3 = this.tempPos_m3_m3;
    this.objectSize.pos_m2_m3 = this.tempPos_m2_m3;
    this.objectSize.pos_m1_m3 = this.tempPos_m1_m3;
    this.objectSize.pos_0_m3 = this.tempPos_0_m3;
    this.objectSize.pos_p1_m3 = this.tempPos_p1_m3;
    this.objectSize.pos_p2_m3 = this.tempPos_p2_m3;
    this.objectSize.pos_p3_m3 = this.tempPos_p3_m3;
    this.objectSize.pos_p4_m3 = this.tempPos_p4_m3;
    this.objectSize.pos_m4_m4 = this.tempPos_m4_m4;
    this.objectSize.pos_m3_m4 = this.tempPos_m3_m4;
    this.objectSize.pos_m2_m4 = this.tempPos_m2_m4;
    this.objectSize.pos_m1_m4 = this.tempPos_m1_m4;
    this.objectSize.pos_0_m4 = this.tempPos_0_m4;
    this.objectSize.pos_p1_m4 = this.tempPos_p1_m4;
    this.objectSize.pos_p2_m4 = this.tempPos_p2_m4;
    this.objectSize.pos_p3_m4 = this.tempPos_p3_m4;
    this.objectSize.pos_p4_m4 = this.tempPos_p4_m4;
  }

  [Serializable]
  public class ObjectSize
  {
    [SerializeField]
    public bool pos_m4_p4;
    [SerializeField]
    public bool pos_m3_p4;
    [SerializeField]
    public bool pos_m2_p4;
    [SerializeField]
    public bool pos_m1_p4;
    [SerializeField]
    public bool pos_0_p4;
    [SerializeField]
    public bool pos_p1_p4;
    [SerializeField]
    public bool pos_p2_p4;
    [SerializeField]
    public bool pos_p3_p4;
    [SerializeField]
    public bool pos_p4_p4;
    [SerializeField]
    public bool pos_m4_p3;
    [SerializeField]
    public bool pos_m3_p3;
    [SerializeField]
    public bool pos_m2_p3;
    [SerializeField]
    public bool pos_m1_p3;
    [SerializeField]
    public bool pos_0_p3;
    [SerializeField]
    public bool pos_p1_p3;
    [SerializeField]
    public bool pos_p2_p3;
    [SerializeField]
    public bool pos_p3_p3;
    [SerializeField]
    public bool pos_p4_p3;
    [SerializeField]
    public bool pos_m4_p2;
    [SerializeField]
    public bool pos_m3_p2;
    [SerializeField]
    public bool pos_m2_p2;
    [SerializeField]
    public bool pos_m1_p2;
    [SerializeField]
    public bool pos_0_p2;
    [SerializeField]
    public bool pos_p1_p2;
    [SerializeField]
    public bool pos_p2_p2;
    [SerializeField]
    public bool pos_p3_p2;
    [SerializeField]
    public bool pos_p4_p2;
    [SerializeField]
    public bool pos_m4_p1;
    [SerializeField]
    public bool pos_m3_p1;
    [SerializeField]
    public bool pos_m2_p1;
    [SerializeField]
    public bool pos_m1_p1;
    [SerializeField]
    public bool pos_0_p1;
    [SerializeField]
    public bool pos_p1_p1;
    [SerializeField]
    public bool pos_p2_p1;
    [SerializeField]
    public bool pos_p3_p1;
    [SerializeField]
    public bool pos_p4_p1;
    [SerializeField]
    public bool pos_m4_0;
    [SerializeField]
    public bool pos_m3_0;
    [SerializeField]
    public bool pos_m2_0;
    [SerializeField]
    public bool pos_m1_0;
    [SerializeField]
    public bool pos_0_0 = true;
    [SerializeField]
    public bool pos_p1_0;
    [SerializeField]
    public bool pos_p2_0;
    [SerializeField]
    public bool pos_p3_0;
    [SerializeField]
    public bool pos_p4_0;
    [SerializeField]
    public bool pos_m4_m1;
    [SerializeField]
    public bool pos_m3_m1;
    [SerializeField]
    public bool pos_m2_m1;
    [SerializeField]
    public bool pos_m1_m1;
    [SerializeField]
    public bool pos_0_m1;
    [SerializeField]
    public bool pos_p1_m1;
    [SerializeField]
    public bool pos_p2_m1;
    [SerializeField]
    public bool pos_p3_m1;
    [SerializeField]
    public bool pos_p4_m1;
    [SerializeField]
    public bool pos_m4_m2;
    [SerializeField]
    public bool pos_m3_m2;
    [SerializeField]
    public bool pos_m2_m2;
    [SerializeField]
    public bool pos_m1_m2;
    [SerializeField]
    public bool pos_0_m2;
    [SerializeField]
    public bool pos_p1_m2;
    [SerializeField]
    public bool pos_p2_m2;
    [SerializeField]
    public bool pos_p3_m2;
    [SerializeField]
    public bool pos_p4_m2;
    [SerializeField]
    public bool pos_m4_m3;
    [SerializeField]
    public bool pos_m3_m3;
    [SerializeField]
    public bool pos_m2_m3;
    [SerializeField]
    public bool pos_m1_m3;
    [SerializeField]
    public bool pos_0_m3;
    [SerializeField]
    public bool pos_p1_m3;
    [SerializeField]
    public bool pos_p2_m3;
    [SerializeField]
    public bool pos_p3_m3;
    [SerializeField]
    public bool pos_p4_m3;
    [SerializeField]
    public bool pos_m4_m4;
    [SerializeField]
    public bool pos_m3_m4;
    [SerializeField]
    public bool pos_m2_m4;
    [SerializeField]
    public bool pos_m1_m4;
    [SerializeField]
    public bool pos_0_m4;
    [SerializeField]
    public bool pos_p1_m4;
    [SerializeField]
    public bool pos_p2_m4;
    [SerializeField]
    public bool pos_p3_m4;
    [SerializeField]
    public bool pos_p4_m4;

    public int GetNum() => this.GetType().GetFields().Length;

    public static Building.ObjectSize Default()
    {
      return new Building.ObjectSize()
      {
        pos_m1_p1 = true,
        pos_0_p1 = true,
        pos_p1_p1 = true,
        pos_m1_0 = true,
        pos_0_0 = true,
        pos_p1_0 = true,
        pos_m1_m1 = true,
        pos_0_m1 = true,
        pos_p1_m1 = true
      };
    }
  }
}
