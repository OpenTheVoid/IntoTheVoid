// Decompiled with JetBrains decompiler
// Type: Pathfinding.Examples.AnimationLinkTraverser
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Pathfinding.Examples;

[HelpURL("https://arongranberg.com/astar/documentation/stable/animationlinktraverser.html")]
public class AnimationLinkTraverser : VersionedMonoBehaviour
{
  public Animation anim;
  private RichAI ai;

  private void OnEnable()
  {
    this.ai = ((Component) this).GetComponent<RichAI>();
    if (!((UnityEngine.Object) this.ai != (UnityEngine.Object) null))
      return;
    this.ai.onTraverseOffMeshLink += new Func<RichSpecial, IEnumerator>(this.TraverseOffMeshLink);
  }

  private void OnDisable()
  {
    if (!((UnityEngine.Object) this.ai != (UnityEngine.Object) null))
      return;
    this.ai.onTraverseOffMeshLink -= new Func<RichSpecial, IEnumerator>(this.TraverseOffMeshLink);
  }

  protected virtual IEnumerator TraverseOffMeshLink(RichSpecial rs)
  {
    AnimationLinkTraverser animationLinkTraverser = this;
    AnimationLink link = (rs.nodeLink).gameObject.GetComponent<AnimationLink>();
    if ((UnityEngine.Object) link == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Unhandled RichSpecial");
    }
    else
    {
      while (true)
      {
        Quaternion rotation = ((AIBase) animationLinkTraverser.ai).rotation;
        Quaternion quaternion1 = animationLinkTraverser.ai.SimulateRotationTowards(rs.first.rotation * Vector3.forward, animationLinkTraverser.ai.rotationSpeed * Time.deltaTime);
        Quaternion quaternion2 = quaternion1;
        if (!(rotation == quaternion2))
        {
          animationLinkTraverser.ai.FinalizeMovement(animationLinkTraverser.ai.position, quaternion1);
          yield return (object) null;
        }
        else
          break;
      }
      ((Component) animationLinkTraverser).transform.parent.position = ((Component) animationLinkTraverser).transform.position;
      ((Component) animationLinkTraverser).transform.parent.rotation = ((Component) animationLinkTraverser).transform.rotation;
      ((Component) animationLinkTraverser).transform.localPosition = Vector3.zero;
      ((Component) animationLinkTraverser).transform.localRotation = Quaternion.identity;
      if (rs.reverse && link.reverseAnim)
      {
        animationLinkTraverser.anim[link.clip].speed = -link.animSpeed;
        animationLinkTraverser.anim[link.clip].normalizedTime = 1f;
        animationLinkTraverser.anim.Play(link.clip);
        animationLinkTraverser.anim.Sample();
      }
      else
      {
        animationLinkTraverser.anim[link.clip].speed = link.animSpeed;
        animationLinkTraverser.anim.Rewind(link.clip);
        animationLinkTraverser.anim.Play(link.clip);
      }
      ((Component) animationLinkTraverser).transform.parent.position -= ((Component) animationLinkTraverser).transform.position - ((Component) animationLinkTraverser).transform.parent.position;
      yield return (object) new WaitForSeconds(Mathf.Abs(animationLinkTraverser.anim[link.clip].length / link.animSpeed));
    }
  }
}
