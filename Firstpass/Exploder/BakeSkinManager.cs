// Decompiled with JetBrains decompiler
// Type: Exploder.BakeSkinManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Exploder;

internal class BakeSkinManager
{
  private readonly GameObject parent;
  private readonly List<GameObject> bakedObjects = new List<GameObject>();

  public BakeSkinManager(Core core)
  {
    this.parent = new GameObject("BakeSkinParent");
    this.parent.gameObject.transform.parent = core.transform;
    this.parent.transform.position = Vector3.zero;
  }

  public GameObject CreateBakeObject(string name)
  {
    GameObject bakeObject = new GameObject(name);
    bakeObject.transform.parent = this.parent.transform;
    this.bakedObjects.Add(bakeObject);
    return bakeObject;
  }

  public void Clear()
  {
    for (int index = 0; index < this.bakedObjects.Count; ++index)
    {
      if ((bool) (Object) this.bakedObjects[index])
        Object.Destroy((Object) this.bakedObjects[index]);
    }
    this.bakedObjects.Clear();
  }
}
