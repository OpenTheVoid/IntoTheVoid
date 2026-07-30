// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions.SpawnObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions;

[Serializable]
public class SpawnObject : CastAction, IMagicObjectAction
{
  [Tooltip("The object that should be spawned.")]
  [SerializeField]
  protected GameObject m_Object;
  [Tooltip("The positional offset that the object should be spawned.")]
  [SerializeField]
  protected Vector3 m_PositionOffset;
  [Tooltip("The rotational offset that the object should be spawned.")]
  [SerializeField]
  protected Vector3 m_RotationOffset;
  [Tooltip("Should the object be parented to the origin?")]
  [SerializeField]
  protected bool m_ParentToOrigin;
  private Transform m_Transform;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private GameObject m_SpawnedObject;

  public GameObject Object
  {
    get => this.m_Object;
    set => this.m_Object = value;
  }

  public Vector3 PositionOffset
  {
    get => this.m_PositionOffset;
    set => this.m_PositionOffset = value;
  }

  public Vector3 RotationOffset
  {
    get => this.m_RotationOffset;
    set => this.m_RotationOffset = value;
  }

  public bool ParentToOrigin
  {
    get => this.m_ParentToOrigin;
    set => this.m_ParentToOrigin = value;
  }

  public GameObject SpawnedGameObject
  {
    set => this.m_SpawnedObject = value;
  }

  public override void Initialize(GameObject character, MagicItem magicItem, int index)
  {
    base.Initialize(character, magicItem, index);
    this.m_Transform = character.transform;
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(character);
  }

  public override void Cast(Transform origin, Vector3 direction, Vector3 targetPosition)
  {
    if ((UnityEngine.Object) this.m_Object == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Error: An Object must be specified.", (UnityEngine.Object) this.m_MagicItem);
    }
    else
    {
      Vector3 vector3 = MathUtility.TransformPoint(origin.position, this.m_Transform.rotation, this.m_PositionOffset);
      if (targetPosition != vector3)
        direction = (targetPosition - vector3).normalized;
      this.m_SpawnedObject = ObjectPoolBase.Instantiate(this.m_Object, vector3, Quaternion.LookRotation(direction, this.m_CharacterLocomotion.Up) * Quaternion.Euler(this.m_RotationOffset), this.m_ParentToOrigin ? origin : (Transform) null);
    }
  }

  public override void Stop()
  {
    if ((UnityEngine.Object) this.m_SpawnedObject != (UnityEngine.Object) null)
    {
      ObjectPoolBase.Destroy(this.m_SpawnedObject);
      this.m_SpawnedObject = (GameObject) null;
    }
    base.Stop();
  }

  public override void OnChangePerspectives(Transform origin)
  {
    if ((UnityEngine.Object) this.m_SpawnedObject == (UnityEngine.Object) null || (UnityEngine.Object) this.m_SpawnedObject.transform.parent == (UnityEngine.Object) origin)
      return;
    Transform transform = this.m_SpawnedObject.transform;
    Quaternion localRotation = transform.localRotation;
    Vector3 localScale = transform.localScale;
    transform.parent = origin;
    transform.position = MathUtility.TransformPoint(origin.position, this.m_Transform.rotation, this.m_PositionOffset);
    transform.localRotation = localRotation;
    transform.localScale = localScale;
  }
}
