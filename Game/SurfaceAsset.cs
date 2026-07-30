// Decompiled with JetBrains decompiler
// Type: SurfaceAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
public class SurfaceAsset : SerializedScriptableObject
{
  public int id;
  [OdinSerialize]
  [NonSerialized]
  public Dictionary<MaterialType, List<SurfaceAsset.SurfaceData>> unitBeHitEffectDic;
  [OdinSerialize]
  [NonSerialized]
  public Dictionary<SurfaceType, List<SurfaceAsset.SurfaceData>> sceneBeHitEffectDic;
  [OdinSerialize]
  [NonSerialized]
  public Dictionary<SurfaceType, List<SurfaceAsset.SurfaceData>> sceneDecalDic;

  public SurfaceAsset()
  {
    this.unitBeHitEffectDic = new Dictionary<MaterialType, List<SurfaceAsset.SurfaceData>>();
    for (int key = 1; key < 14; ++key)
      this.unitBeHitEffectDic.Add((MaterialType) key, new List<SurfaceAsset.SurfaceData>());
    this.sceneBeHitEffectDic = new Dictionary<SurfaceType, List<SurfaceAsset.SurfaceData>>();
    for (int key = 1; key < 15; ++key)
      this.sceneBeHitEffectDic.Add((SurfaceType) key, new List<SurfaceAsset.SurfaceData>());
    this.sceneDecalDic = new Dictionary<SurfaceType, List<SurfaceAsset.SurfaceData>>();
    for (int key = 1; key < 15; ++key)
      this.sceneDecalDic.Add((SurfaceType) key, new List<SurfaceAsset.SurfaceData>());
  }

  public bool GetUnitEffect(MaterialType flag, ref List<SurfaceAsset.SurfaceData> effectData)
  {
    List<SurfaceAsset.SurfaceData> surfaceDataList;
    if (flag == MaterialType.Null || this.unitBeHitEffectDic == null || !this.unitBeHitEffectDic.TryGetValue(flag, out surfaceDataList))
      return false;
    effectData = surfaceDataList;
    return true;
  }

  public bool GetOtherEffect(SurfaceType flag, ref List<SurfaceAsset.SurfaceData> effectData)
  {
    List<SurfaceAsset.SurfaceData> surfaceDataList;
    if (flag == SurfaceType.Null || this.sceneBeHitEffectDic == null || !this.sceneBeHitEffectDic.TryGetValue(flag, out surfaceDataList))
      return false;
    effectData = surfaceDataList;
    return true;
  }

  public bool GetDecal(SurfaceType flag, ref List<SurfaceAsset.SurfaceData> decalData)
  {
    List<SurfaceAsset.SurfaceData> surfaceDataList;
    if (flag == SurfaceType.Null || this.sceneDecalDic == null || !this.sceneDecalDic.TryGetValue(flag, out surfaceDataList))
      return false;
    decalData = surfaceDataList;
    return true;
  }

  public class SurfaceData
  {
    public int ResID;
    public Vector3 Scale;
    public bool changeColor;
    public bool FadeOut;
    public float Lifetime;
    public float FadeoutTime;
  }
}
