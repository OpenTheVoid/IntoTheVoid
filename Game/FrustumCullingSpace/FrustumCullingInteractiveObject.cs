// Decompiled with JetBrains decompiler
// Type: FrustumCullingSpace.FrustumCullingInteractiveObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace FrustumCullingSpace;

public class FrustumCullingInteractiveObject : FrustumCullingObject
{
  public InteractiveObject interactiveObject { get; private set; }

  private void Start()
  {
    this.interactiveObject = this.GetComponent<InteractiveObject>();
    if ((Object) this.interactiveObject == (Object) null)
      LogManager.LogError(this.gameObject.name + " 缺少 InteractiveObject 脚本");
    else if (this.edges.Length == 0)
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
      if (!((Object) FrustumCulling.instance != (Object) null))
        return;
      FrustumCulling.instance.Add(this.gameObject);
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

  public override void DisableObject(bool disableRoot = false)
  {
    if (this.turnedOff)
      return;
    this.turnedOff = true;
    if (disableRoot)
      this.transform.root.gameObject.SetActive(false);
    else
      this.interactiveObject.CullingSetVisible(false);
  }

  public override void EnableObject(bool disableRoot = false)
  {
    if (!this.turnedOff)
      return;
    this.turnedOff = false;
    if (disableRoot)
      this.transform.root.gameObject.SetActive(true);
    else
      this.interactiveObject.CullingSetVisible(true);
  }

  public new void BuildEdges()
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
}
