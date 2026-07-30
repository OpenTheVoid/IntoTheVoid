// Decompiled with JetBrains decompiler
// Type: FrustumCulling
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using FrustumCullingSpace;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[DisallowMultipleComponent]
public class FrustumCulling : MonoBehaviour
{
  public bool autoCatchCamera = true;
  public Camera mainCam;
  [Range(0.0f, 1f)]
  public float activationDirection = 0.7f;
  [Range(0.0f, 10f)]
  public int runEveryFrames = 5;
  public bool cullInScene = true;
  public bool disableRootObject;
  public bool distanceCulling;
  public float distanceToCull;
  public bool prioritizeDistanceCulling;
  public bool distanceCullingOnly;
  public static FrustumCulling instance;
  private List<FrustumCullingObject> objectsList = new List<FrustumCullingObject>();
  private int frames;

  private void Awake()
  {
    if (this.autoCatchCamera)
      this.mainCam = Camera.main;
    if ((bool) (Object) FrustumCulling.instance)
      return;
    FrustumCulling.instance = this;
  }

  private void Update()
  {
    if (this.frames < this.runEveryFrames)
    {
      ++this.frames;
    }
    else
    {
      this.frames = 0;
      if (this.autoCatchCamera && (Object) this.mainCam == (Object) null)
      {
        this.mainCam = Camera.main;
        if ((Object) this.mainCam == (Object) null)
        {
          MonoBehaviour.print((object) "No camera found.");
          return;
        }
        MonoBehaviour.print((object) "Caught camera during runtime.");
      }
      if ((Object) this.mainCam == (Object) null)
        MonoBehaviour.print((object) "No camera set or found.");
      else if (this.distanceCulling && this.distanceCullingOnly)
        this.DistanceCulling();
      else
        this.CameraCulling();
    }
  }

  private void CameraCulling()
  {
    if ((Object) this.mainCam == (Object) null)
      return;
    for (int index1 = 0; index1 < this.objectsList.Count; ++index1)
    {
      FrustumCullingObject objects = this.objectsList[index1];
      if (!((Object) objects == (Object) null))
      {
        bool flag;
        if (this.distanceCulling)
        {
          flag = (double) Vector3.Distance(objects.transform.position, this.mainCam.transform.position) <= (double) this.distanceToCull;
          if (this.prioritizeDistanceCulling && !flag)
          {
            objects.DisableObject(this.disableRootObject);
            continue;
          }
        }
        else
          flag = true;
        if (Application.isEditor && this.cullInScene || !((Object) objects.renderer != (Object) null) || !objects.renderer.isVisible)
        {
          Transform[] edges = objects.GetEdges();
          for (int index2 = 0; index2 < 4; ++index2)
          {
            if (!((Object) edges[index2] == (Object) null))
            {
              if ((double) this.mainCam.WorldToViewportPoint(edges[index2].position).normalized.z >= (double) this.activationDirection & flag)
              {
                objects.EnableObject(this.disableRootObject);
                break;
              }
              objects.DisableObject(this.disableRootObject);
            }
          }
        }
      }
    }
  }

  private void DistanceCulling()
  {
    for (int index = 0; index < this.objectsList.Count; ++index)
    {
      FrustumCullingObject objects = this.objectsList[index];
      if ((double) Vector3.Distance(objects.transform.position, this.mainCam.transform.position) > (double) this.distanceToCull)
        objects.DisableObject(this.disableRootObject);
      else
        objects.EnableObject(this.disableRootObject);
    }
  }

  public void Add(GameObject go)
  {
    FrustumCullingObject component = go.GetComponent<FrustumCullingObject>();
    if (!(bool) (Object) component)
    {
      MonoBehaviour.print((object) $"Gameobject: {go.name} doesn't have FrustumCullingObject script.");
    }
    else
    {
      if (this.objectsList.Contains(component))
        return;
      this.objectsList.Add(component);
    }
  }

  public void Remove(GameObject go)
  {
    FrustumCullingObject component = go.GetComponent<FrustumCullingObject>();
    if ((Object) component == (Object) null)
    {
      MonoBehaviour.print((object) $"The passed object {go.name} doesn't have a FrustumCullingObject component attached thus nothing can be removed from the Frustum Culling system.");
    }
    else
    {
      if (!this.objectsList.Contains(component))
        return;
      this.objectsList.Remove(component);
    }
  }
}
