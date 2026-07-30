// Decompiled with JetBrains decompiler
// Type: ProjectileMover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class ProjectileMover : MonoBehaviour
{
  public float speed = 15f;
  public float hitOffset;
  public bool UseFirePointRotation;
  public Vector3 rotationOffset = new Vector3(0.0f, 0.0f, 0.0f);
  public GameObject hit;
  public GameObject flash;
  private Rigidbody rb;
  public GameObject[] Detached;

  private void Start()
  {
    this.rb = this.GetComponent<Rigidbody>();
    if ((Object) this.flash != (Object) null)
    {
      GameObject gameObject1 = Object.Instantiate<GameObject>(this.flash, this.transform.position, Quaternion.identity);
      gameObject1.transform.forward = this.gameObject.transform.forward;
      ParticleSystem component1 = gameObject1.GetComponent<ParticleSystem>();
      if ((Object) component1 != (Object) null)
      {
        GameObject gameObject2 = gameObject1;
        ParticleSystem.MainModule main = component1.main;
        double duration = (double) (main).duration;
        Object.Destroy((Object) gameObject2, (float) duration);
      }
      else
      {
        ParticleSystem component2 = gameObject1.transform.GetChild(0).GetComponent<ParticleSystem>();
        GameObject gameObject3 = gameObject1;
        ParticleSystem.MainModule main = component2.main;
        double duration = (double) (main).duration;
        Object.Destroy((Object) gameObject3, (float) duration);
      }
    }
    Object.Destroy((Object) this.gameObject, 5f);
  }

  private void FixedUpdate()
  {
    if ((double) this.speed == 0.0)
      return;
    this.rb.velocity = this.transform.forward * this.speed;
  }

  private void OnCollisionEnter(Collision collision)
  {
    this.rb.constraints = RigidbodyConstraints.FreezeAll;
    this.speed = 0.0f;
    ContactPoint contact = collision.contacts[0];
    Quaternion rotation = Quaternion.FromToRotation(Vector3.up, contact.normal);
    Vector3 position = contact.point + contact.normal * this.hitOffset;
    if ((Object) this.hit != (Object) null)
    {
      GameObject gameObject1 = Object.Instantiate<GameObject>(this.hit, position, rotation);
      if (this.UseFirePointRotation)
        gameObject1.transform.rotation = this.gameObject.transform.rotation * Quaternion.Euler(0.0f, 180f, 0.0f);
      else if (this.rotationOffset != Vector3.zero)
        gameObject1.transform.rotation = Quaternion.Euler(this.rotationOffset);
      else
        gameObject1.transform.LookAt(contact.point + contact.normal);
      ParticleSystem component1 = gameObject1.GetComponent<ParticleSystem>();
      if ((Object) component1 != (Object) null)
      {
        GameObject gameObject2 = gameObject1;
        ParticleSystem.MainModule main = component1.main;
        double duration = (double) (main).duration;
        Object.Destroy((Object) gameObject2, (float) duration);
      }
      else
      {
        ParticleSystem component2 = gameObject1.transform.GetChild(0).GetComponent<ParticleSystem>();
        GameObject gameObject3 = gameObject1;
        ParticleSystem.MainModule main = component2.main;
        double duration = (double) (main).duration;
        Object.Destroy((Object) gameObject3, (float) duration);
      }
    }
    foreach (GameObject gameObject in this.Detached)
    {
      if ((Object) gameObject != (Object) null)
        gameObject.transform.parent = (Transform) null;
    }
    Object.Destroy((Object) this.gameObject);
  }
}
