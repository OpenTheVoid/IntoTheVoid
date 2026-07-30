// Decompiled with JetBrains decompiler
// Type: FrustumCullingSpace.FrustumCullingObject
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace FrustumCullingSpace;

public class FrustumCullingObject : MonoBehaviour
{
  public Transform[] edges = new Transform[4];
  [Tooltip("Shows the edges in scene view as yellow wire spheres.")]
  public bool showEdges = true;

  public Renderer renderer { get; private set; }

  public bool turnedOff { get; protected set; }

  private void Start()
  {
    this.renderer = this.GetComponent<Renderer>();
    if ((bool) (Object) this.renderer)
      FrustumCulling.instance.Add(this.gameObject);
    else
      Debug.LogWarning((object) $"No renderer found on gameobject: {this.gameObject.name}. You must put this script on an object with a renderer.");
    if (this.edges.Length == 0)
    {
      MonoBehaviour.print((object) $"No edges set on gameobject {this.gameObject.name}. You need to Build Edges from the FrustumCullingObject component.");
    }
    else
    {
      foreach (Object edge in this.edges)
      {
        if (edge == (Object) null)
          MonoBehaviour.print((object) $"There seems to be missing edges on the gameobject {this.gameObject.name}. Make sure to Build Edges from the FrustumCullingObject component.");
      }
    }
  }

  private void OnDrawGizmosSelected()
  {
    if (!this.showEdges)
      return;
    for (int index = 0; index < this.edges.Length; ++index)
    {
      if (!((Object) this.edges[index] == (Object) null))
      {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(this.edges[index].position, 0.1f);
      }
    }
  }

  public virtual void DisableObject(bool disableRoot = false)
  {
    if (this.turnedOff)
      return;
    this.turnedOff = true;
    if (disableRoot)
      this.transform.root.gameObject.SetActive(false);
    else
      this.gameObject.SetActive(false);
  }

  public virtual void EnableObject(bool disableRoot = false)
  {
    if (!this.turnedOff)
      return;
    this.turnedOff = false;
    if (disableRoot)
      this.transform.root.gameObject.SetActive(true);
    else
      this.gameObject.SetActive(true);
  }

  public void BuildEdges()
  {
    this.edges = new Transform[4];
    for (int index = 0; index < 4; ++index)
    {
      GameObject gameObject = new GameObject();
      gameObject.transform.parent = this.transform;
      Vector3 zero = Vector3.zero;
      Vector3 vector3 = Vector3.zero;
      if (index == 0)
      {
        vector3 = this.transform.position + -this.transform.up * (this.transform.localScale.y / 2f) * -1f;
        gameObject.name = "TopEdge";
      }
      if (index == 1)
      {
        vector3 = this.transform.position + this.transform.up * (this.transform.localScale.y / 2f) * -1f;
        gameObject.name = "BottomEdge";
      }
      if (index == 2)
      {
        vector3 = this.transform.position + -this.transform.right * (this.transform.localScale.x / 2f) * -1f;
        gameObject.name = "RightEdge";
      }
      if (index == 3)
      {
        vector3 = this.transform.position + this.transform.right * (this.transform.localScale.x / 2f) * -1f;
        gameObject.name = "LeftEdge";
      }
      gameObject.transform.position = vector3;
      this.edges[index] = gameObject.transform;
      if ((Object) gameObject.GetComponent<FrustumCullingEdge>() == (Object) null)
        gameObject.AddComponent<FrustumCullingEdge>();
    }
  }

  public Transform[] GetEdges() => this.edges;

  public bool CheckIfEdgesBuilt()
  {
    for (int index = 0; index < 4; ++index)
    {
      if ((Object) this.edges[index] != (Object) null)
        return true;
    }
    return false;
  }
}
