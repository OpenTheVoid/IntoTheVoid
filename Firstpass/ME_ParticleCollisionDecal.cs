// Decompiled with JetBrains decompiler
// Type: ME_ParticleCollisionDecal
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
[ExecuteInEditMode]
public class ME_ParticleCollisionDecal : MonoBehaviour
{
  public ParticleSystem DecalParticles;
  public bool IsBilboard;
  public bool InstantiateWhenZeroSpeed;
  public float MaxGroundAngleDeviation = 45f;
  public float MinDistanceBetweenDecals = 0.1f;
  public float MinDistanceBetweenSurface = 0.03f;
  private List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();
  private ParticleSystem.Particle[] particles;
  private ParticleSystem initiatorPS;
  private List<GameObject> collidedGameObjects = new List<GameObject>();

  private void OnEnable()
  {
    this.collisionEvents.Clear();
    this.collidedGameObjects.Clear();
    this.initiatorPS = this.GetComponent<ParticleSystem>();
    ParticleSystem.MainModule main = this.DecalParticles.main;
    this.particles = new ParticleSystem.Particle[(main).maxParticles];
    if (!this.InstantiateWhenZeroSpeed)
      return;
    this.InvokeRepeating("CollisionDetect", 0.0f, 0.1f);
  }

  private void OnDisable()
  {
    if (!this.InstantiateWhenZeroSpeed)
      return;
    this.CancelInvoke("CollisionDetect");
  }

  private void CollisionDetect()
  {
    int aliveParticles = 0;
    if (this.InstantiateWhenZeroSpeed)
      aliveParticles = this.DecalParticles.GetParticles(this.particles);
    foreach (GameObject collidedGameObject in this.collidedGameObjects)
      this.OnParticleCollisionManual(collidedGameObject, aliveParticles);
  }

  private void OnParticleCollisionManual(GameObject other, int aliveParticles = -1)
  {
    this.collisionEvents.Clear();
    int collisionEvents = ParticlePhysicsExtensions.GetCollisionEvents(this.initiatorPS, other, this.collisionEvents);
    for (int index1 = 0; index1 < collisionEvents; ++index1)
    {
      ParticleCollisionEvent collisionEvent = this.collisionEvents[index1];
      if ((double) Vector3.Angle((collisionEvent).normal, Vector3.up) <= (double) this.MaxGroundAngleDeviation)
      {
        if (this.InstantiateWhenZeroSpeed)
        {
          collisionEvent = this.collisionEvents[index1];
          if ((double) (collisionEvent).velocity.sqrMagnitude <= 0.10000000149011612)
          {
            bool flag = false;
            for (int index2 = 0; index2 < aliveParticles; ++index2)
            {
              collisionEvent = this.collisionEvents[index1];
              if ((double) Vector3.Distance((collisionEvent).intersection, (this.particles[index2]).position) < (double) this.MinDistanceBetweenDecals)
                flag = true;
            }
            if (flag)
              continue;
          }
          else
            continue;
        }
        ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams();
        ref ParticleSystem.EmitParams local = ref emitParams;
        collisionEvent = this.collisionEvents[index1];
        Vector3 intersection = (collisionEvent).intersection;
        collisionEvent = this.collisionEvents[index1];
        Vector3 vector3_1 = (collisionEvent).normal * this.MinDistanceBetweenSurface;
        Vector3 vector3_2 = intersection + vector3_1;
        (local).position = vector3_2;
        collisionEvent = this.collisionEvents[index1];
        Vector3 eulerAngles = Quaternion.LookRotation(-(collisionEvent).normal).eulerAngles with
        {
          z = (float) Random.Range(0, 360)
        };
        (emitParams).rotation3D = eulerAngles;
        this.DecalParticles.Emit(emitParams, 1);
      }
    }
  }

  private void OnParticleCollision(GameObject other)
  {
    if (this.InstantiateWhenZeroSpeed)
    {
      if (this.collidedGameObjects.Contains(other))
        return;
      this.collidedGameObjects.Add(other);
    }
    else
      this.OnParticleCollisionManual(other);
  }
}
