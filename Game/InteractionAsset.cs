// Decompiled with JetBrains decompiler
// Type: InteractionAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using UnityEngine;

#nullable disable
[Serializable]
public class InteractionAsset : SerializedScriptableObject
{
  public int id;
  public int boomEffectID = 61230542;
  public TPSData.PointType boomEffectPointType = TPSData.PointType.chest;
  public Vector3 offsetPos = Vector3.zero;
  public bool scaleFollowObj;
  public Vector3 effectScale = Vector3.one;
  public MaterialValueType[] deadMaterialValueType;
  public bool bDestoryImmediate;
  public float destortTimer = 2000f;
  public bool configAI;
  public float parabolaHeight = 1.5f;
  public float gravity = -9.8f;
  public float CollapseTime = 1f;
  public float Reset = 0.5f;
}
