// Decompiled with JetBrains decompiler
// Type: AlliedAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[Serializable]
public class AlliedAsset : SerializedScriptableObject
{
  public int id;
  public float scale = 1f;
  [NonSerialized]
  public string res;
  public EnemyAsset.DeadAnimationType deadAnimationType = EnemyAsset.DeadAnimationType.Fall;
  public float fallTime = 2000f;
  public float ResurgenceEndClipTime;
  public int boomEffectID = 61230542;
  public float boomLiftTime = 2000f;
  public float boomEffectScale = 1f;
  public TPSData.PointType boomEffectPointType = TPSData.PointType.chest;
  public bool bDestoryImmediate;
  public float destortTimer = 2000f;
  public MaterialValueType[] deadMaterialValueType;
  public MaterialValueType[] homingMaterialValueType;
  public RichAIData richAIData;
  public RVOCtrl RVOCtrlData;
  public string[] pointName;
  public float effectScale = 1f;
  public int bornEffect;
  public int showEffect;
  public int bornTime;
  public float bornScale = 1f;
  public float showScale = 1f;
  public int showTime;
  public int hpShowTime;
  public bool scaleWithEnemy;
  public Dictionary<TPSData.PointType, Vector3> PointerTypeEffectScale;
  public Dictionary<int, int> commonEntityDic;
  public Dictionary<int, int> entityDic;
  public Dictionary<int, int> resDic;
  public Dictionary<int, int> dbuffDic;
  public float intensity = 1.5f;
  public float dist = -0.5f;

  public void BatchSetMaxNeighbours() => this.RVOCtrlData.maxNeighbours = 4;
}
