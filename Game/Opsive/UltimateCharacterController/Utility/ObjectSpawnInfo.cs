// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.ObjectSpawnInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Traits;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility;

[Serializable]
public class ObjectSpawnInfo
{
  [Tooltip("The object that can be spawned.")]
  [SerializeField]
  private GameObject m_Object;
  [Tooltip("The probability that the object can be spawned.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  private float m_Probability = 1f;
  [Tooltip("Should a random spin be applied to the object after it has been spawned?")]
  [SerializeField]
  private bool m_RandomSpin;

  public GameObject Object => this.m_Object;

  public float Probability => this.m_Probability;

  public bool RandomSpin => this.m_RandomSpin;

  public GameObject Instantiate(Vector3 position, Vector3 normal, Vector3 gravityDirection)
  {
    if ((UnityEngine.Object) this.m_Object == (UnityEngine.Object) null)
      return (GameObject) null;
    if ((double) UnityEngine.Random.value >= (double) this.m_Probability)
      return (GameObject) null;
    Quaternion quaternion = Quaternion.LookRotation(normal);
    if (this.m_RandomSpin)
      quaternion *= Quaternion.AngleAxis((float) UnityEngine.Random.Range(0, 360), normal);
    GameObject gameObject = ObjectPoolBase.Instantiate(this.m_Object, position, quaternion);
    DirectionalConstantForce cachedComponent = GameObjectExtensions.GetCachedComponent<DirectionalConstantForce>(gameObject);
    if (!((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null))
      return gameObject;
    cachedComponent.Direction = gravityDirection;
    return gameObject;
  }
}
