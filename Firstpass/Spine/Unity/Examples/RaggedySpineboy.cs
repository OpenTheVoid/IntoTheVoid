// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.RaggedySpineboy
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Spine.Unity.Modules;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class RaggedySpineboy : MonoBehaviour
{
  public LayerMask groundMask;
  public float restoreDuration = 0.5f;
  public Vector2 launchVelocity = new Vector2(50f, 100f);
  private SkeletonRagdoll2D ragdoll;
  private Collider2D naturalCollider;

  private void Start()
  {
    this.ragdoll = this.GetComponent<SkeletonRagdoll2D>();
    this.naturalCollider = this.GetComponent<Collider2D>();
  }

  private void AddRigidbody()
  {
    this.gameObject.AddComponent<Rigidbody2D>().freezeRotation = true;
    this.naturalCollider.enabled = true;
  }

  private void RemoveRigidbody()
  {
    Object.Destroy((Object) this.GetComponent<Rigidbody2D>());
    this.naturalCollider.enabled = false;
  }

  private void OnMouseUp()
  {
    if (!this.naturalCollider.enabled)
      return;
    this.Launch();
  }

  private void Launch()
  {
    this.RemoveRigidbody();
    this.ragdoll.Apply();
    this.ragdoll.RootRigidbody.velocity = new Vector2(Random.Range(-this.launchVelocity.x, this.launchVelocity.x), this.launchVelocity.y);
    this.StartCoroutine(this.WaitUntilStopped());
  }

  private IEnumerator Restore()
  {
    Vector3 skeletonPosition = this.ragdoll.EstimatedSkeletonPosition;
    Vector3 position = (Vector3) this.ragdoll.RootRigidbody.position;
    Vector3 worldPosition = skeletonPosition;
    RaycastHit2D raycastHit2D = Physics2D.Raycast((Vector2) position, (Vector2) (skeletonPosition - position), Vector3.Distance(skeletonPosition, position), (int) this.groundMask);
    if ((Object) raycastHit2D.collider != (Object) null)
      worldPosition = (Vector3) raycastHit2D.point;
    this.ragdoll.RootRigidbody.isKinematic = true;
    this.ragdoll.SetSkeletonPosition(worldPosition);
    yield return (object) this.ragdoll.SmoothMix(0.0f, this.restoreDuration);
    this.ragdoll.Remove();
    this.AddRigidbody();
  }

  private IEnumerator WaitUntilStopped()
  {
    RaggedySpineboy raggedySpineboy = this;
    yield return (object) new WaitForSeconds(0.5f);
    float t = 0.0f;
    while ((double) t < 0.5)
    {
      t = (double) raggedySpineboy.ragdoll.RootRigidbody.velocity.magnitude > 0.090000003576278687 ? 0.0f : t + Time.deltaTime;
      yield return (object) null;
    }
    raggedySpineboy.StartCoroutine(raggedySpineboy.Restore());
  }
}
