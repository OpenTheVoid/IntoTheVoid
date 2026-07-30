// Decompiled with JetBrains decompiler
// Type: IDynamicGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public interface IDynamicGroup
{
  IEnumerable<Tuple<Vector3, GameObject, Vector3, BeUnit, Vector3>> EnumerateUnit(
    ComponentData data,
    Vector3 offsetPos,
    BeUnit unit,
    GameObject obj);

  IEnumerable<Tuple<BeUnit, GameObject>> ForeachEveryOne(int uid);
}
