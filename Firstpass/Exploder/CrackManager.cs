// Decompiled with JetBrains decompiler
// Type: Exploder.CrackManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Exploder;

internal class CrackManager
{
  private readonly Dictionary<GameObject, CrackedObject> crackedObjects;

  public CrackManager(Core core)
  {
    this.crackedObjects = new Dictionary<GameObject, CrackedObject>();
  }

  public CrackedObject Create(GameObject originalObject, ExploderParams parameters)
  {
    CrackedObject crackedObject = new CrackedObject(originalObject, parameters);
    this.crackedObjects[originalObject] = crackedObject;
    return crackedObject;
  }

  public long Explode(GameObject gameObject)
  {
    if (this.crackedObjects.ContainsKey(gameObject))
    {
      long num = 0;
      CrackedObject crackedObject;
      if (this.crackedObjects.TryGetValue(gameObject, out crackedObject))
      {
        num = crackedObject.Explode();
        this.crackedObjects.Remove(gameObject);
      }
      return num;
    }
    Debug.LogErrorFormat("GameObject {0} not cracked, Call CrackObject first!", new object[1]
    {
      (object) gameObject.name
    });
    return 0;
  }

  public long ExplodePartial(
    GameObject gameObject,
    Vector3 shotDir,
    Vector3 hitPosition,
    float bulletSize)
  {
    if (this.crackedObjects.ContainsKey(gameObject))
    {
      long num = 0;
      CrackedObject crackedObject;
      if (this.crackedObjects.TryGetValue(gameObject, out crackedObject))
        num = crackedObject.ExplodePartial(gameObject, shotDir, hitPosition, bulletSize);
      return num;
    }
    Debug.LogErrorFormat("GameObject {0} not cracked, Call CrackObject first!", new object[1]
    {
      (object) gameObject.name
    });
    return 0;
  }

  public long ExplodeAll()
  {
    long num = 0;
    foreach (CrackedObject crackedObject in this.crackedObjects.Values)
      num += crackedObject.Explode();
    this.crackedObjects.Clear();
    return num;
  }

  public bool IsCracked(GameObject gameObject) => this.crackedObjects.ContainsKey(gameObject);
}
