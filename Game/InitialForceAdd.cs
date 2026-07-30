// Decompiled with JetBrains decompiler
// Type: InitialForceAdd
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class InitialForceAdd : MonoBehaviour
{
  [SerializeField]
  private Rigidbody targetRigidbody;
  [SerializeField]
  private Vector3 velocity;
  [SerializeField]
  private bool useLocalCoordinates;
  [SerializeField]
  private Vector3 angularVelocity;
  [SerializeField]
  private bool angularUseLocalCoordinates;
  [SerializeField]
  private Collider targetCollider;
  [SerializeField]
  private float colliderEnableDelay = 1f;

  private void Start()
  {
    if ((Object) this.targetRigidbody == (Object) null)
      this.targetRigidbody = this.GetComponent<Rigidbody>();
    if ((Object) this.targetRigidbody == (Object) null)
      return;
    if ((Object) this.targetCollider != (Object) null)
    {
      this.targetCollider.enabled = false;
      this.Invoke("EnableCollider", this.colliderEnableDelay);
    }
    this.targetRigidbody.velocity += this.useLocalCoordinates ? this.transform.TransformDirection(this.velocity) : this.velocity;
    if (!(this.angularVelocity != Vector3.zero))
      return;
    this.targetRigidbody.angularVelocity += this.angularUseLocalCoordinates ? this.transform.TransformDirection(this.angularVelocity) : this.angularVelocity;
  }

  private void EnableCollider()
  {
    if (!((Object) this.targetCollider != (Object) null))
      return;
    this.targetCollider.enabled = true;
  }
}
