// Decompiled with JetBrains decompiler
// Type: BS_Driver
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class BS_Driver
{
  public string[] targetNames = new string[8]
  {
    "LUpperArm_UP_01",
    "LUpperArm_UP_02",
    "LElbow_Front_01",
    "LKnee_Bend_01",
    "RUpperArm_UP_01",
    "RUpperArm_UP_02",
    "RElbow_Front_01",
    "RKnee_Bend_01"
  };
  private bool _collected;

  [ContextMenu("Collect Once (Editor)")]
  public void CollectOnce(GameObject RootNode, List<SkinnedMeshRenderer> g_ops, List<int> w_map)
  {
    if (this._collected)
      return;
    g_ops.Clear();
    foreach (SkinnedMeshRenderer componentsInChild in RootNode.GetComponentsInChildren<SkinnedMeshRenderer>(true))
    {
      Mesh sharedMesh = componentsInChild.sharedMesh;
      if ((bool) (Object) sharedMesh)
      {
        int blendShapeCount = sharedMesh.blendShapeCount;
        int num1 = 0;
        for (int shapeIndex = 0; shapeIndex < blendShapeCount; ++shapeIndex)
        {
          string blendShapeName = sharedMesh.GetBlendShapeName(shapeIndex);
          int num2 = -1;
          switch (blendShapeName)
          {
            case "LElbow_Front_01":
              num2 = 6;
              break;
            case "LKnee_Bend_01":
              num2 = 7;
              break;
            case "LUpperArm_UP_01":
              num2 = 5;
              break;
            case "LUpperArm_UP_02":
              num2 = 4;
              break;
            case "RElbow_Front_01":
              num2 = 2;
              break;
            case "RKnee_Bend_01":
              num2 = 3;
              break;
            case "RUpperArm_UP_01":
              num2 = 1;
              break;
            case "RUpperArm_UP_02":
              num2 = 0;
              break;
          }
          if (num2 != -1)
          {
            ++num1;
            w_map.Add(num2);
          }
        }
        this._collected = true;
        if (blendShapeCount > 0 && blendShapeCount == num1)
          g_ops.Add(componentsInChild);
        string str = "";
        foreach (int w in w_map)
          str += w.ToString();
      }
    }
  }
}
