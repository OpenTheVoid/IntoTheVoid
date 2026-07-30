// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.LocalLookSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class LocalLookSource : MonoBehaviour, ILookSource
{
  [Tooltip("The distance that the character should look ahead.")]
  [SerializeField]
  protected float m_LookDirectionDistance = 100f;
  [Tooltip("The location of the look source. The character's head is a good value.")]
  [SerializeField]
  protected Transform m_LookTransform;
  [Tooltip("The object that the character should look at.")]
  [SerializeField]
  protected Transform m_Target;
  private GameObject m_GameObject;
  private Transform m_Transform;
  private bool m_Started;

  public GameObject GameObject => this.m_GameObject;

  public Transform Transform => this.m_Transform;

  public float LookDirectionDistance => this.m_LookDirectionDistance;

  public float Pitch => 0.0f;

  public Transform Target
  {
    get => this.m_Target;
    set => this.m_Target = value;
  }

  private void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    if (!((Object) this.m_LookTransform == (Object) null))
      return;
    Animator component = this.GetComponent<Animator>();
    if ((Object) component != (Object) null)
      this.m_LookTransform = component.GetBoneTransform(HumanBodyBones.Head);
    if (!((Object) this.m_LookTransform == (Object) null))
      return;
    this.m_LookTransform = this.m_Transform;
  }

  private void OnEnable()
  {
    if (!this.m_Started)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", (ILookSource) this);
  }

  private void Start()
  {
    this.m_Started = true;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", (ILookSource) this);
  }

  private void OnDisable()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", (ILookSource) null);
  }

  public Vector3 LookDirection(bool characterLookDirection)
  {
    return (Object) this.m_Target != (Object) null ? (this.m_Target.position - this.m_LookTransform.position).normalized : this.m_Transform.forward;
  }

  public Vector3 LookDirection(
    Vector3 lookPosition,
    bool characterLookDirection,
    int layerMask,
    bool useRecoil)
  {
    return (Object) this.m_Target != (Object) null ? (this.m_Target.position - lookPosition).normalized : this.m_Transform.forward;
  }

  public Vector3 LookPosition() => this.m_LookTransform.position;
}
