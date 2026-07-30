// Decompiled with JetBrains decompiler
// Type: ScatterRoot
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class ScatterRoot : MonoBehaviour
{
  [HideInInspector]
  public List<ScatteredObject> scatteredObjects;

  private void Awake() => this.scatteredObjects.Clear();
}
