// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BeginnerGuidance.GuidanceButtonNameMap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.BeginnerGuidance;

public class GuidanceButtonNameMap : SerializedMonoBehaviour
{
  public Dictionary<string, RectTransform> namePointDict;

  public bool TryGetObjByName(string pointName, out RectTransform transform)
  {
    transform = (RectTransform) null;
    return this.namePointDict != null && this.namePointDict.TryGetValue(pointName, out transform) && (Object) transform != (Object) null;
  }

  private void OnDestroy()
  {
    this.namePointDict?.Clear();
    this.namePointDict = (Dictionary<string, RectTransform>) null;
  }
}
