// Decompiled with JetBrains decompiler
// Type: NodeBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public abstract class NodeBase
{
  public BeUnit beUnit;
  public EffectData linkEffect;
  public List<EffectData> nodeEffects;
  public LineRendererGroup lineRenderGroup;
  public TPSData.PointType pointType;

  public abstract Vector3 GetPos();

  public abstract GameObject GetPointObj();
}
