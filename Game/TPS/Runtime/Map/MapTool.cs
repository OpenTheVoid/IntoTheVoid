// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.MapTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public static class MapTool
{
  private static readonly Quaternion[] Rotations = new Quaternion[4]
  {
    Quaternion.identity,
    Quaternion.Euler(0.0f, 90f, 0.0f),
    Quaternion.Euler(0.0f, 180f, 0.0f),
    Quaternion.Euler(0.0f, 270f, 0.0f)
  };
  private static readonly Vector3[] Vectors = new Vector3[4]
  {
    new Vector3(0.0f, 0.0f, 1f),
    new Vector3(1f, 0.0f, 0.0f),
    new Vector3(0.0f, 0.0f, -1f),
    new Vector3(-1f, 0.0f, 0.0f)
  };
  private static readonly string[] DoorName = new string[4]
  {
    "DoorUp",
    "DoorRight",
    "DoorDown",
    "DoorLeft"
  };

  public static string UIDoorName(MapTool.MapDirectionEnum directionEnum)
  {
    return MapTool.DoorName[(int) directionEnum];
  }

  public static Vector3 ToIntVector3(MapTool.MapDirectionEnum directionEnum)
  {
    return MapTool.Vectors[(int) directionEnum];
  }

  public static Quaternion ToRotation(MapTool.MapDirectionEnum directionEnum)
  {
    return MapTool.Rotations[(int) directionEnum];
  }

  public static MapTool.MapDirectionEnum CalRotationVector(
    MapTool.MapDirectionEnum doorVec,
    float angleY)
  {
    if ((double) angleY - 270.0 + 1.0 > 0.0)
      doorVec = (MapTool.MapDirectionEnum) ((int) (doorVec + 3) % 4);
    else if ((double) angleY - 180.0 + 1.0 > 0.0)
      doorVec = (MapTool.MapDirectionEnum) ((int) (doorVec + 2) % 4);
    else if ((double) angleY - 90.0 + 1.0 > 0.0)
      doorVec = (MapTool.MapDirectionEnum) ((int) (doorVec + 1) % 4);
    return doorVec;
  }

  public static void RandomShuffle<T>(this List<T> sources)
  {
    for (int index1 = 0; index1 < sources.Count; ++index1)
    {
      int index2 = Random.Range(0, sources.Count - 1);
      if (index2 != index1)
      {
        T source = sources[index1];
        sources[index1] = sources[index2];
        sources[index2] = source;
      }
    }
  }

  public static int[] GetRandomArray(int number, int minNum, int maxNum)
  {
    int[] randomArray = new int[number];
    for (int index1 = 0; index1 < number; ++index1)
    {
      int num1 = Random.Range(minNum, maxNum + 1);
      int num2 = 0;
      for (int index2 = 0; index2 < index1; ++index2)
      {
        if (randomArray[index2] == num1)
          ++num2;
      }
      if (num2 == 0)
        randomArray[index1] = num1;
      else
        --index1;
    }
    return randomArray;
  }

  public enum MapDirectionEnum
  {
    North,
    East,
    South,
    West,
  }
}
