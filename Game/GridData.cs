// Decompiled with JetBrains decompiler
// Type: GridData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
[Serializable]
public class GridData
{
  public List<string> GridId = new List<string>();
  public List<string> objectName = new List<string>();
  public List<int> prefabID = new List<int>();
  public List<string> instanceID = new List<string>();
  public List<float> xPositions = new List<float>();
  public List<float> yPositions = new List<float>();
  public List<float> zPositions = new List<float>();
  public List<float> xOffsetPositions = new List<float>();
  public List<float> yOffsetPositions = new List<float>();
  public List<float> zOffsetPositions = new List<float>();
  public List<float> xOriginalOffsetPos = new List<float>();
  public List<float> yOriginalOffsetPos = new List<float>();
  public List<float> zOriginalOffsetPos = new List<float>();
  public List<float> rotationY = new List<float>();
  public List<int> amountOfCheckPositions = new List<int>();
  public List<float> xcheckPositions = new List<float>();
  public List<float> ycheckPositions = new List<float>();
  public List<float> zcheckPositions = new List<float>();
  public List<bool> selectChecks = new List<bool>();
  public List<bool> moveOnPoints = new List<bool>();
  public List<int> buildTime = new List<int>();
  public List<int> buildTimeRemaining = new List<int>();
  public List<int> upgradeLevel = new List<int>();

  public GridData(GridSquare gridSquare)
  {
    foreach (Transform transform in gridSquare.transform.Find("GridObjContainer"))
    {
      GridObject.Data data = transform.GetComponent<GridObject>().data;
      this.objectName.Add(data.ObjName);
      this.prefabID.Add(data.PrefabId);
      this.instanceID.Add(data.InstanceId);
      this.xPositions.Add(data.Position.x);
      this.yPositions.Add(data.Position.y);
      this.zPositions.Add(data.Position.z);
      this.xOffsetPositions.Add(data.Offset.x);
      this.yOffsetPositions.Add(data.Offset.y);
      this.zOffsetPositions.Add(data.Offset.z);
      this.xOriginalOffsetPos.Add(data.OriginalOffset.x);
      this.yOriginalOffsetPos.Add(data.OriginalOffset.y);
      this.zOriginalOffsetPos.Add(data.OriginalOffset.z);
      this.rotationY.Add(data.Rotation);
      foreach (Vector3 checkPosition in data.CheckPositions)
      {
        this.xcheckPositions.Add(checkPosition.x);
        this.ycheckPositions.Add(checkPosition.y);
        this.zcheckPositions.Add(checkPosition.z);
      }
      this.amountOfCheckPositions.Add(data.CheckPositions.Count);
      foreach (FieldInfo field in data.ObjSize.GetType().GetFields())
        this.selectChecks.Add((bool) field.GetValue((object) data.ObjSize));
      this.moveOnPoints.Add(data.MoveOnPoints);
      this.buildTime.Add(data.BuildTime);
      this.upgradeLevel.Add(data.UpgradeLevel);
      Timer componentInChildren = transform.transform.GetComponentInChildren<Timer>();
      if ((bool) (UnityEngine.Object) componentInChildren)
      {
        if (componentInChildren.countMethod == null)
          this.buildTimeRemaining.Add((int) componentInChildren.timeRemaining);
        else
          this.buildTimeRemaining.Add((int) componentInChildren.ReturnTotalSeconds() - (int) componentInChildren.timeRemaining);
      }
      else
        this.buildTimeRemaining.Add(0);
    }
  }
}
