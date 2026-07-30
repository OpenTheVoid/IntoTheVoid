// Decompiled with JetBrains decompiler
// Type: AxisOfRotPointData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class AxisOfRotPointData : IAxisOfRotPoint
{
  private Dictionary<int, List<GameObject>> pointObjDic = new Dictionary<int, List<GameObject>>();
  private Dictionary<int, Vector3> pointPosDic = new Dictionary<int, Vector3>();
  private TPSData.PointType pointType;

  public AxisOfRotPointData(TPSData.PointType pointType, float rider)
  {
    if ((double) rider <= 0.0)
    {
      rider = 1f;
      LogManager.LogError($"rdier <=0 is wrong rider={rider} ");
    }
    this.pointType = pointType;
    this.pointObjDic = new Dictionary<int, List<GameObject>>();
    this.pointPosDic = new Dictionary<int, Vector3>();
    this.InitPointPos(rider);
  }

  private void InitPointPos(float rider)
  {
    Dictionary<int, float> buffPointDic = ModelConfig.buffPointDic;
    int count = buffPointDic.Count;
    for (int key = 1; key <= count; ++key)
    {
      double clampAngle = (double) Util.GetClampAngle(buffPointDic[key]);
      float x = Mathf.Sin((float) clampAngle) * rider;
      float z = Mathf.Cos((float) clampAngle) * rider;
      this.pointPosDic[key] = new Vector3(x, 0.0f, z);
    }
  }

  public void RegistrPointObj(int index, GameObject obj)
  {
    if (!(bool) (UnityEngine.Object) obj)
      return;
    if (!ModelConfig.buffPointDic.ContainsKey(index))
    {
      LogManager.LogError($"buffPointDic Dont Contain key={index}");
    }
    else
    {
      List<GameObject> gameObjectList;
      if (!this.pointObjDic.TryGetValue(index, out gameObjectList))
      {
        gameObjectList = new List<GameObject>();
        this.pointObjDic[index] = gameObjectList;
      }
      gameObjectList.Add(obj);
    }
  }

  public void RemovePointObj(int index, GameObject obj)
  {
    if ((UnityEngine.Object) obj == (UnityEngine.Object) null)
      return;
    List<GameObject> gameObjectList;
    if (!this.pointObjDic.TryGetValue(index, out gameObjectList))
    {
      LogManager.LogError($"Dont Find Index BuffPoint Effect index={index}");
    }
    else
    {
      foreach (GameObject gameObject in gameObjectList)
      {
        if (!((UnityEngine.Object) gameObject != (UnityEngine.Object) obj))
        {
          gameObjectList.Remove(gameObject);
          return;
        }
      }
      LogManager.LogError($"Dont Find Index BuffPoint Effect obj index={index}");
    }
  }

  public Vector3 GetPointPos(out int index)
  {
    Dictionary<int, int> dictionary = new Dictionary<int, int>();
    Dictionary<int, float> buffPointDic = ModelConfig.buffPointDic;
    int num = 100;
    int key1 = 1;
    for (int key2 = 1; key2 <= buffPointDic.Count; ++key2)
    {
      List<GameObject> gameObjectList;
      if (!this.pointObjDic.TryGetValue(key2, out gameObjectList))
      {
        key1 = key2;
        break;
      }
      int count = gameObjectList.FindAll((Predicate<GameObject>) (x => (UnityEngine.Object) x != (UnityEngine.Object) null)).Count;
      if (count < num)
      {
        key1 = key2;
        num = count;
      }
    }
    index = key1;
    return this.pointPosDic[key1];
  }
}
