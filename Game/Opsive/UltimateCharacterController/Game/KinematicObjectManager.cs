// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Game.KinematicObjectManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Utility;
using System;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;



#nullable disable
namespace Opsive.UltimateCharacterController.Game;

public class KinematicObjectManager : MonoBehaviour
{
  private static KinematicObjectManager s_Instance;
  private static bool s_Initialized;
  [Tooltip("The number of starting characters. For best performance this value should be the maximum number of characters that can be active within the scene.")]
  [SerializeField]
  protected int m_StartCharacterCount = 1;
  [Tooltip("The number of starting cameras. For best performance this value should be the maximum number of cameras that can be active within the scene.")]
  [SerializeField]
  protected int m_StartCameraCount = 1;
  [FormerlySerializedAs("m_StartDeterministicObjectCount")]
  [Tooltip("The number of starting kinematic objects. For best performance this value should be the maximum number of kinematic objects that can be active within the scene.")]
  [SerializeField]
  protected int m_StartKinematicObjectCount;
  [Tooltip("Should the Auto Sync Transforms be enabled? See this page for more info: https://docs.unity3d.com/ScriptReference/Physics-autoSyncTransforms.html.")]
  [SerializeField]
  protected bool m_AutoSyncTransforms;
  private KinematicObjectManager.KinematicCharacter[] m_Characters;
  private KinematicObjectManager.KinematicCamera[] m_Cameras;
  private KinematicObjectManager.KinematicObject[] m_KinematicObjects;
  private int m_CharacterCount;
  private int m_CameraCount;
  private int m_KinematicObjectCount;
  private float m_FixedTime;
  private bool m_FixedUpdate;

  private static KinematicObjectManager Instance
  {
    get
    {
      if (!KinematicObjectManager.s_Initialized)
      {
        KinematicObjectManager.s_Instance = new GameObject("Kinematic Object Manager").AddComponent<KinematicObjectManager>();
        KinematicObjectManager.s_Initialized = true;
      }
      return KinematicObjectManager.s_Instance;
    }
  }

  public int StartCharacterCount => this.m_StartCharacterCount;

  public int StartCameraCount => this.m_StartCameraCount;

  public int StartKinematicObjectCount => this.m_StartKinematicObjectCount;

  private void OnEnable()
  {
    if (!((UnityEngine.Object) KinematicObjectManager.s_Instance == (UnityEngine.Object) null))
      return;
    KinematicObjectManager.s_Instance = this;
    KinematicObjectManager.s_Initialized = true;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
    UltimateCharacterLocomotion[] objectsOfType1 = UnityEngine.Object.FindObjectsOfType<UltimateCharacterLocomotion>();
    for (int index = 0; index < objectsOfType1.Length; ++index)
    {
      if (objectsOfType1[index].KinematicObjectIndex != -1)
        objectsOfType1[index].KinematicObjectIndex = KinematicObjectManager.RegisterCharacter(objectsOfType1[index]);
    }
    Opsive.UltimateCharacterController.Camera.CameraController[] objectsOfType2 = UnityEngine.Object.FindObjectsOfType<Opsive.UltimateCharacterController.Camera.CameraController>();
    for (int index = 0; index < objectsOfType2.Length; ++index)
    {
      if (objectsOfType2[index].KinematicObjectIndex != -1)
        objectsOfType2[index].KinematicObjectIndex = KinematicObjectManager.RegisterCamera(objectsOfType2[index]);
    }
  }

  private void Awake()
  {
    this.m_Characters = new KinematicObjectManager.KinematicCharacter[this.m_StartCharacterCount];
    this.m_Cameras = new KinematicObjectManager.KinematicCamera[this.m_StartCameraCount];
    this.m_KinematicObjects = new KinematicObjectManager.KinematicObject[this.m_StartKinematicObjectCount];
    Physics.autoSyncTransforms = this.m_AutoSyncTransforms;
  }

  public static int RegisterCharacter(UltimateCharacterLocomotion characterLocomotion)
  {
    return KinematicObjectManager.Instance.RegisterCharacterInternal(characterLocomotion);
  }

  private int RegisterCharacterInternal(UltimateCharacterLocomotion characterLocomotion)
  {
    if (this.m_CharacterCount == this.m_Characters.Length)
    {
      Array.Resize<KinematicObjectManager.KinematicCharacter>(ref this.m_Characters, this.m_Characters.Length + 1);
      Debug.LogWarning((object) ("Characters array resized. For best performance increase the size of the Start Character Count variable " + $"within the Kinematic Object Manager to a value of at least {this.m_CharacterCount + 1}."));
    }
    this.m_Characters[this.m_CharacterCount] = GenericObjectPool.Get<KinematicObjectManager.KinematicCharacter>();
    this.m_Characters[this.m_CharacterCount].Initialize(characterLocomotion);
    ++this.m_CharacterCount;
    return this.m_CharacterCount - 1;
  }

  public static int RegisterCamera(Opsive.UltimateCharacterController.Camera.CameraController cameraController)
  {
    return KinematicObjectManager.Instance.RegisterCameraInternal(cameraController);
  }

  private int RegisterCameraInternal(Opsive.UltimateCharacterController.Camera.CameraController cameraController)
  {
    if (this.m_CameraCount == this.m_Cameras.Length)
    {
      Array.Resize<KinematicObjectManager.KinematicCamera>(ref this.m_Cameras, this.m_Cameras.Length + 1);
      Debug.LogWarning((object) ("Cameras array resized. For best performance increase the size of the Start Camera Count variable " + $"within the Kinematic Object Manager to a value of at least {this.m_CameraCount + 1}."));
    }
    this.m_Cameras[this.m_CameraCount] = GenericObjectPool.Get<KinematicObjectManager.KinematicCamera>();
    this.m_Cameras[this.m_CameraCount].Initialize(cameraController);
    ++this.m_CameraCount;
    return this.m_CameraCount - 1;
  }

  public static int RegisterKinematicObject(IKinematicObject kinematicObject)
  {
    return KinematicObjectManager.Instance.RegisterKinematicObjectInternal(kinematicObject);
  }

  private int RegisterKinematicObjectInternal(IKinematicObject kinematicObject)
  {
    if (this.m_KinematicObjectCount == this.m_KinematicObjects.Length)
    {
      Array.Resize<KinematicObjectManager.KinematicObject>(ref this.m_KinematicObjects, this.m_KinematicObjects.Length + 1);
      Debug.LogWarning((object) ("Kinematic objects array resized. For best performance increase the size of the Start Kinematic Object Count variable " + $"within the Kinematic Object Manager to a value of at least {this.m_KinematicObjectCount + 1}."));
    }
    this.m_KinematicObjects[this.m_KinematicObjectCount] = GenericObjectPool.Get<KinematicObjectManager.KinematicObject>();
    this.m_KinematicObjects[this.m_KinematicObjectCount].Initialize(kinematicObject);
    ++this.m_KinematicObjectCount;
    return this.m_KinematicObjectCount - 1;
  }

  public static void SetCharacterDeltaYawRotation(int characterIndex, float yawRotation)
  {
    KinematicObjectManager.Instance.SetCharacterDeltaYawRotationInternal(characterIndex, yawRotation);
  }

  private void SetCharacterDeltaYawRotationInternal(int characterIndex, float yawRotation)
  {
    this.m_Characters[characterIndex].DeltaYawRotation = yawRotation;
  }

  public static void SetCharacterMovementInput(
    int characterIndex,
    float horizontalMovement,
    float forwardMovement)
  {
    KinematicObjectManager.Instance.SetCharacterMovementInputInternal(characterIndex, horizontalMovement, forwardMovement);
  }

  private void SetCharacterMovementInputInternal(
    int characterIndex,
    float horizontalMovement,
    float forwardMovement)
  {
    if (this.m_Characters == null || characterIndex >= this.m_Characters.Length || characterIndex < 0)
      return;
    KinematicObjectManager.KinematicCharacter character = this.m_Characters[characterIndex];
    if (character == null)
      return;
    character.HorizontalMovement = horizontalMovement;
    character.ForwardMovement = forwardMovement;
  }

  public static void SetCharacterPosition(int characterIndex, Vector3 position)
  {
    if (position.IsNaN())
      return;
    KinematicObjectManager.Instance.SetCharacterPositionInternal(characterIndex, position);
  }

  private void SetCharacterPositionInternal(int characterIndex, Vector3 position)
  {
    if (this.m_Characters == null || characterIndex >= this.m_Characters.Length || characterIndex < 0)
      return;
    this.m_Characters[characterIndex].SetPosition(position);
    if (this.m_AutoSyncTransforms)
      return;
    Physics.SyncTransforms();
  }

  public static void SetCharacterRotation(int characterIndex, Quaternion rotation)
  {
    KinematicObjectManager.Instance.SetCharacterRotationInternal(characterIndex, rotation);
  }

  private void SetCharacterRotationInternal(int characterIndex, Quaternion rotation)
  {
    if (this.m_Characters == null || characterIndex >= this.m_Characters.Length || characterIndex < 0)
      return;
    this.m_Characters[characterIndex].SetRotation(rotation);
    if (this.m_AutoSyncTransforms)
      return;
    Physics.SyncTransforms();
  }

  public static void SetCameraLookVector(int cameraIndex, Vector2 lookVector)
  {
    KinematicObjectManager.Instance.SetCameraLookVectorInternal(cameraIndex, lookVector);
  }

  private void SetCameraLookVectorInternal(int cameraIndex, Vector2 lookVector)
  {
    if (this.m_Cameras == null || cameraIndex >= this.m_Cameras.Length || cameraIndex < 0)
      return;
    this.m_Cameras[cameraIndex].LookVector = lookVector;
  }

  public static void SetCameraPosition(int cameraIndex, Vector3 position)
  {
    KinematicObjectManager.Instance.SetCameraPositionInternal(cameraIndex, position);
  }

  private void SetCameraPositionInternal(int cameraIndex, Vector3 position)
  {
    if (this.m_Cameras == null || cameraIndex >= this.m_Cameras.Length || cameraIndex < 0)
      return;
    this.m_Cameras[cameraIndex].SetPosition(position);
  }

  public static void SetCameraRotation(int cameraIndex, Quaternion rotation)
  {
    KinematicObjectManager.Instance.SetCameraRotationInternal(cameraIndex, rotation);
  }

  private void SetCameraRotationInternal(int cameraIndex, Quaternion rotation)
  {
    if (this.m_Cameras == null || cameraIndex >= this.m_Cameras.Length || cameraIndex < 0)
      return;
    this.m_Cameras[cameraIndex].SetRotation(rotation);
  }

  public static void SetKinematicObjectPosition(int kinematicObjectIndex, Vector3 position)
  {
    KinematicObjectManager.Instance.SetKinematicObjectPositionInternal(kinematicObjectIndex, position);
  }

  private void SetKinematicObjectPositionInternal(int kinematicObjectIndex, Vector3 position)
  {
    if (this.m_KinematicObjects == null || kinematicObjectIndex >= this.m_KinematicObjects.Length || kinematicObjectIndex < 0)
      return;
    this.m_KinematicObjects[kinematicObjectIndex].SetPosition(position);
    if (this.m_AutoSyncTransforms)
      return;
    Physics.SyncTransforms();
  }

  public static void SetKinematicObjectRotation(int kinematicObjectIndex, Quaternion rotation)
  {
    KinematicObjectManager.Instance.SetKinematicObjectRotationInternal(kinematicObjectIndex, rotation);
  }

  private void SetKinematicObjectRotationInternal(int kinematicObjectIndex, Quaternion rotation)
  {
    if (this.m_KinematicObjects == null || kinematicObjectIndex >= this.m_KinematicObjects.Length || kinematicObjectIndex < 0)
      return;
    this.m_KinematicObjects[kinematicObjectIndex].SetRotation(rotation);
    if (this.m_AutoSyncTransforms)
      return;
    Physics.SyncTransforms();
  }

  private void Update()
  {
    float num = (Time.time - this.m_FixedTime) / Time.deltaTime;
    if (float.IsNaN(num))
      num = 0.0f;
    for (int index = 0; index < this.m_KinematicObjectCount; ++index)
    {
      if (this.m_KinematicObjects[index].IKinematicObject.UpdateLocation == KinematicObjectManager.UpdateLocation.Update)
      {
        this.m_KinematicObjects[index].Move(false);
        this.m_KinematicObjects[index].AssignFixedLocation();
      }
      else
        this.m_KinematicObjects[index].SmoothMove(num);
    }
    if (this.m_KinematicObjectCount > 0 && !this.m_AutoSyncTransforms)
      Physics.SyncTransforms();
    for (int index = 0; index < this.m_CameraCount; ++index)
    {
      if (this.m_Cameras[index].CharacterLocomotion.UpdateLocation != KinematicObjectManager.UpdateLocation.Update && (double) this.m_Cameras[index].CharacterLocomotion.TimeScale > 0.0)
        this.m_Cameras[index].SmoothMove(num);
    }
    for (int index = 0; index < this.m_CharacterCount; ++index)
    {
      if (this.m_Characters[index].CharacterLocomotion.UpdateLocation == KinematicObjectManager.UpdateLocation.Update)
      {
        this.m_Characters[index].Move(false);
        this.m_Characters[index].AssignFixedLocation(false);
        this.m_Characters[index].AssignFixedLocation(true);
      }
      else
      {
        if ((UnityEngine.Object) this.m_Characters[index].CharacterIK != (UnityEngine.Object) null && this.m_Characters[index].CharacterIK.enabled)
          this.m_Characters[index].CharacterIK.Move(false);
        if (this.m_FixedUpdate)
          this.m_Characters[index].AssignFixedLocation(true);
        this.m_Characters[index].SmoothMove(num);
      }
    }
    this.m_FixedUpdate = false;
  }

  private void FixedUpdate()
  {
    for (int index = 0; index < this.m_KinematicObjectCount; ++index)
    {
      if (this.m_KinematicObjects[index].IKinematicObject.UpdateLocation != KinematicObjectManager.UpdateLocation.Update)
        this.m_KinematicObjects[index].Move(true);
    }
    for (int index = 0; index < this.m_CharacterCount; ++index)
    {
      if (this.m_Characters[index].CharacterLocomotion.UpdateLocation != KinematicObjectManager.UpdateLocation.Update)
      {
        if ((UnityEngine.Object) this.m_Characters[index].CharacterIK != (UnityEngine.Object) null && this.m_Characters[index].CharacterIK.enabled)
          this.m_Characters[index].CharacterIK.Move(true);
        this.m_Characters[index].Move(false);
        if (this.m_FixedUpdate)
          this.m_Characters[index].AssignFixedLocation(true);
      }
    }
    this.m_FixedTime = Time.time;
    this.m_FixedUpdate = true;
  }

  private void LateUpdate()
  {
    for (int index = 0; index < this.m_CharacterCount; ++index)
    {
      if ((UnityEngine.Object) this.m_Characters[index].CharacterIK != (UnityEngine.Object) null && this.m_Characters[index].CharacterIK.enabled)
        this.m_Characters[index].CharacterIK.Move(false);
    }
  }

  public static void CharacterMove(int characterIndex)
  {
    KinematicObjectManager.Instance.CharacterMoveInternal(characterIndex);
  }

  public void CharacterMoveInternal(int characterIndex)
  {
    if (characterIndex < 0)
      return;
    if (!this.m_AutoSyncTransforms)
      Physics.SyncTransforms();
    this.m_Characters[characterIndex].Move(true);
  }

  public static void BeginCharacterMovement(int characterIndex, bool isRefuseTime = false)
  {
    KinematicObjectManager.Instance.BeginCharacterMovementInternal(characterIndex, isRefuseTime);
  }

  private void BeginCharacterMovementInternal(int characterIndex, bool isRefuseTime = false)
  {
    if (characterIndex < 0)
      return;
    if (!this.m_AutoSyncTransforms)
      Physics.SyncTransforms();
    if (this.m_Characters[characterIndex].CharacterLocomotion.UpdateLocation == KinematicObjectManager.UpdateLocation.FixedUpdate)
      this.m_Characters[characterIndex].RestoreFixedLocation();
    int kinematicObjectIndex;
    if (!((UnityEngine.Object) this.m_Characters[characterIndex].AttachedCamera != (UnityEngine.Object) null) || (kinematicObjectIndex = this.m_Characters[characterIndex].AttachedCamera.KinematicObjectIndex) < 0)
      return;
    this.m_Cameras[kinematicObjectIndex].Rotate(isRefuseTime);
  }

  public static void EndCharacterMovement(int characterIndex, bool isRefuseTime = false)
  {
    KinematicObjectManager.Instance.EndCharacterMovementInternal(characterIndex, isRefuseTime);
  }

  private void EndCharacterMovementInternal(int characterIndex, bool isRefuseTime = false)
  {
    if (characterIndex < 0)
      return;
    if (this.m_Characters[characterIndex].CharacterLocomotion.UpdateLocation == KinematicObjectManager.UpdateLocation.FixedUpdate)
      this.m_Characters[characterIndex].AssignFixedLocation();
    int kinematicObjectIndex;
    if (!((UnityEngine.Object) this.m_Characters[characterIndex].AttachedCamera != (UnityEngine.Object) null) || (kinematicObjectIndex = this.m_Characters[characterIndex].AttachedCamera.KinematicObjectIndex) < 0)
      return;
    this.m_Cameras[kinematicObjectIndex].Move(isRefuseTime);
  }

  public static void UnregisterCharacter(int characterIndex)
  {
    KinematicObjectManager.Instance.UnregisterCharacterInternal(characterIndex);
  }

  private void UnregisterCharacterInternal(int characterIndex)
  {
    if (characterIndex < 0)
      return;
    this.m_Characters[characterIndex].UnregisterCharacter();
    GenericObjectPool.Return<KinematicObjectManager.KinematicCharacter>(this.m_Characters[characterIndex]);
    for (int index = characterIndex + 1; index < this.m_CharacterCount; ++index)
    {
      this.m_Characters[index - 1] = this.m_Characters[index];
      this.m_Characters[index - 1].CharacterLocomotion.KinematicObjectIndex = index - 1;
    }
    --this.m_CharacterCount;
  }

  public static void UnregisterCamera(int cameraIndex)
  {
    KinematicObjectManager.Instance.UnregisterCameraInternal(cameraIndex);
  }

  private void UnregisterCameraInternal(int cameraIndex)
  {
    if (cameraIndex < 0)
      return;
    this.m_Cameras[cameraIndex].UnregisterCamera();
    GenericObjectPool.Return<KinematicObjectManager.KinematicCamera>(this.m_Cameras[cameraIndex]);
    for (int index = cameraIndex + 1; index < this.m_CameraCount; ++index)
    {
      this.m_Cameras[index - 1] = this.m_Cameras[index];
      this.m_Cameras[index - 1].CameraController.KinematicObjectIndex = index - 1;
    }
    --this.m_CameraCount;
  }

  public static void UnregisterKinematicObject(int kinematicObjectIndex)
  {
    KinematicObjectManager.Instance.UnregisterKinematicObjectInternal(kinematicObjectIndex);
  }

  private void UnregisterKinematicObjectInternal(int kinematicObjectIndex)
  {
    if (kinematicObjectIndex < 0)
      return;
    GenericObjectPool.Return<KinematicObjectManager.KinematicObject>(this.m_KinematicObjects[kinematicObjectIndex]);
    for (int index = kinematicObjectIndex + 1; index < this.m_KinematicObjectCount; ++index)
    {
      this.m_KinematicObjects[index - 1] = this.m_KinematicObjects[index];
      this.m_KinematicObjects[index - 1].IKinematicObject.KinematicObjectIndex = index - 1;
    }
    --this.m_KinematicObjectCount;
  }

  private void SceneUnloaded(Scene scene)
  {
    KinematicObjectManager.s_Initialized = false;
    KinematicObjectManager.s_Instance = (KinematicObjectManager) null;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
    UnityEngineUtility.ClearCache();
  }

  private void OnDisable()
  {
    SceneManager.sceneUnloaded += new UnityAction<Scene>(this.SceneUnloaded);
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void DomainReset()
  {
    KinematicObjectManager.s_Initialized = false;
    KinematicObjectManager.s_Instance = (KinematicObjectManager) null;
  }

  public enum UpdateLocation
  {
    Update,
    FixedUpdate,
  }

  private class SmoothFixedLocation
  {
    private Transform m_Transform;
    private Vector3 m_FixedPosition;
    private Quaternion m_FixedRotation;
    private Vector3 m_SmoothPosition;
    private Quaternion m_SmoothRotation;

    public Transform Transform => this.m_Transform;

    public void Initialize(Transform transform)
    {
      this.m_Transform = transform;
      this.m_FixedPosition = this.m_SmoothPosition = this.m_Transform.position;
      this.m_FixedRotation = this.m_SmoothRotation = this.m_Transform.rotation;
    }

    public virtual void SmoothMove(float interpAmount)
    {
      this.m_Transform.SetPositionAndRotation(Vector3.Lerp(this.m_SmoothPosition, this.m_FixedPosition, interpAmount), Quaternion.Slerp(this.m_SmoothRotation, this.m_FixedRotation, interpAmount));
    }

    public virtual void RestoreFixedLocation()
    {
      this.m_SmoothPosition = this.m_FixedPosition;
      this.m_SmoothRotation = this.m_FixedRotation;
      this.m_Transform.SetPositionAndRotation(this.m_SmoothPosition, this.m_SmoothRotation);
    }

    public virtual void AssignFixedLocation()
    {
      this.m_FixedPosition = this.m_Transform.position;
      this.m_FixedRotation = this.m_Transform.rotation;
    }

    public virtual void SetPosition(Vector3 position)
    {
      this.m_Transform.position = this.m_FixedPosition = this.m_SmoothPosition = position;
    }

    public virtual void SetRotation(Quaternion rotation)
    {
      this.m_Transform.rotation = this.m_FixedRotation = this.m_SmoothRotation = rotation;
    }
  }

  private class KinematicCharacter : KinematicObjectManager.SmoothFixedLocation
  {
    private UltimateCharacterLocomotion m_CharacterLocomotion;
    private UltimateCharacterLocomotionHandler m_CharacterHandler;
    private CharacterIKBase m_CharacterIK;
    private KinematicObjectManager.SmoothFixedLocation[] m_SmoothedBones;
    private Opsive.UltimateCharacterController.Camera.CameraController m_AttachedCamera;
    private float m_HorizontalMovement;
    private float m_ForwardMovement;
    private float m_DeltaYawRotation;
    private ScheduledEventBase m_CompleteInitEvent;

    public UltimateCharacterLocomotion CharacterLocomotion => this.m_CharacterLocomotion;

    public Opsive.UltimateCharacterController.Camera.CameraController AttachedCamera
    {
      get => this.m_AttachedCamera;
    }

    public CharacterIKBase CharacterIK => this.m_CharacterIK;

    public float HorizontalMovement
    {
      set => this.m_HorizontalMovement = value;
    }

    public float ForwardMovement
    {
      set => this.m_ForwardMovement = value;
    }

    public float DeltaYawRotation
    {
      set => this.m_DeltaYawRotation = value;
    }

    public void Initialize(UltimateCharacterLocomotion characterLocomotion)
    {
      this.m_CharacterLocomotion = characterLocomotion;
      this.OnAttachLookSource(this.m_CharacterLocomotion.LookSource);
      Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_CharacterLocomotion.gameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_CharacterLocomotion.gameObject, "OnCharacterChangeUpdateLocation", new Action<bool>(this.OnChangeUpdateLocation));
      this.m_HorizontalMovement = this.m_ForwardMovement = this.m_DeltaYawRotation = 0.0f;
      this.Initialize(characterLocomotion.transform);
      this.m_CharacterHandler = this.m_CharacterLocomotion.GetComponent<UltimateCharacterLocomotionHandler>();
      this.m_CharacterIK = this.m_CharacterLocomotion.GetComponent<CharacterIKBase>();
      this.m_CompleteInitEvent = SchedulerBase.ScheduleFixed(Time.fixedDeltaTime / 2f, (Action) (() =>
      {
        if ((UnityEngine.Object) this.m_CharacterHandler == (UnityEngine.Object) null)
          this.m_CharacterHandler = this.m_CharacterLocomotion.GetComponent<UltimateCharacterLocomotionHandler>();
        if ((UnityEngine.Object) this.m_CharacterIK == (UnityEngine.Object) null)
          this.m_CharacterIK = this.m_CharacterLocomotion.GetComponent<CharacterIKBase>();
        this.m_CompleteInitEvent = (ScheduledEventBase) null;
        Transform[] smoothedBones = this.m_CharacterLocomotion.SmoothedBones;
        if (smoothedBones != null && smoothedBones.Length != 0)
        {
          int length = 0;
          for (int index = 0; index < smoothedBones.Length; ++index)
          {
            if ((UnityEngine.Object) smoothedBones[index] != (UnityEngine.Object) null)
              ++length;
          }
          if (length > 0)
          {
            this.m_SmoothedBones = new KinematicObjectManager.SmoothFixedLocation[length];
            int index1 = 0;
            for (int index2 = 0; index2 < smoothedBones.Length; ++index2)
            {
              if (!((UnityEngine.Object) smoothedBones[index2] == (UnityEngine.Object) null))
              {
                this.m_SmoothedBones[index1] = GenericObjectPool.Get<KinematicObjectManager.SmoothFixedLocation>();
                this.m_SmoothedBones[index1].Initialize(smoothedBones[index2]);
                ++index1;
              }
            }
          }
        }
        this.m_CompleteInitEvent = (ScheduledEventBase) null;
      }));
    }

    private void OnAttachLookSource(ILookSource lookSource)
    {
      if (lookSource != null)
        this.m_AttachedCamera = GameObjectExtensions.GetCachedComponent<Opsive.UltimateCharacterController.Camera.CameraController>(lookSource.GameObject);
      else
        this.m_AttachedCamera = (Opsive.UltimateCharacterController.Camera.CameraController) null;
    }

    private void OnChangeUpdateLocation(bool fixedUpdate)
    {
      this.SetPosition(this.Transform.position);
      this.SetRotation(this.Transform.rotation);
    }

    public override void SmoothMove(float interpAmount)
    {
      if ((double) this.CharacterLocomotion.TimeScale == 0.0 || this.m_CharacterLocomotion.ManualMove)
        return;
      base.SmoothMove(interpAmount);
      if (this.m_SmoothedBones == null)
        return;
      for (int index = 0; index < this.m_SmoothedBones.Length; ++index)
        this.m_SmoothedBones[index].SmoothMove(interpAmount);
    }

    public void Move(bool manualMove)
    {
      if (this.m_CharacterLocomotion.ManualMove != manualMove)
        return;
      if ((UnityEngine.Object) this.m_CharacterHandler != (UnityEngine.Object) null)
        this.m_DeltaYawRotation = this.m_CharacterHandler.GetDeltaYawRotation();
      this.m_CharacterLocomotion.Move(this.m_HorizontalMovement, this.m_ForwardMovement, this.m_DeltaYawRotation);
    }

    public override void RestoreFixedLocation()
    {
      base.RestoreFixedLocation();
      if (this.m_SmoothedBones == null)
        return;
      for (int index = 0; index < this.m_SmoothedBones.Length; ++index)
        this.m_SmoothedBones[index].RestoreFixedLocation();
    }

    public void AssignFixedLocation(bool assignSmoothedBones)
    {
      if ((double) this.CharacterLocomotion.TimeScale == 0.0)
        return;
      if (assignSmoothedBones)
      {
        if (this.m_SmoothedBones == null)
          return;
        for (int index = 0; index < this.m_SmoothedBones.Length; ++index)
          this.m_SmoothedBones[index].AssignFixedLocation();
      }
      else
        this.AssignFixedLocation();
    }

    public override void SetPosition(Vector3 position)
    {
      base.SetPosition(position);
      if (this.m_SmoothedBones == null)
        return;
      for (int index = 0; index < this.m_SmoothedBones.Length; ++index)
        this.m_SmoothedBones[index].SetPosition(this.m_SmoothedBones[index].Transform.position);
    }

    public override void SetRotation(Quaternion rotation)
    {
      base.SetRotation(rotation);
      if (this.m_SmoothedBones == null)
        return;
      for (int index = 0; index < this.m_SmoothedBones.Length; ++index)
        this.m_SmoothedBones[index].SetRotation(this.m_SmoothedBones[index].Transform.rotation);
    }

    public void UnregisterCharacter()
    {
      if (this.m_CompleteInitEvent != null)
      {
        SchedulerBase.Cancel(this.m_CompleteInitEvent);
        this.m_CompleteInitEvent = (ScheduledEventBase) null;
      }
      if (this.m_SmoothedBones != null)
      {
        for (int index = 0; index < this.m_SmoothedBones.Length; ++index)
          GenericObjectPool.Return<KinematicObjectManager.SmoothFixedLocation>(this.m_SmoothedBones[index]);
        this.m_SmoothedBones = (KinematicObjectManager.SmoothFixedLocation[]) null;
      }
      Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_CharacterLocomotion.gameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_CharacterLocomotion.gameObject, "OnCharacterChangeUpdateLocation", new Action<bool>(this.OnChangeUpdateLocation));
    }
  }

  private class KinematicObject : KinematicObjectManager.SmoothFixedLocation
  {
    private IKinematicObject m_KinematicObject;

    public IKinematicObject IKinematicObject => this.m_KinematicObject;

    public void Initialize(IKinematicObject kinematicObject)
    {
      this.m_KinematicObject = kinematicObject;
      this.Initialize(this.m_KinematicObject.transform);
    }

    public void Move(bool applyFixedLocation)
    {
      if (applyFixedLocation)
        this.RestoreFixedLocation();
      this.m_KinematicObject.Move();
      if (!applyFixedLocation)
        return;
      this.AssignFixedLocation();
    }
  }

  private class KinematicCamera : KinematicObjectManager.SmoothFixedLocation
  {
    private Opsive.UltimateCharacterController.Camera.CameraController m_CameraController;
    private UltimateCharacterLocomotion m_CharacterLocomotion;
    private Vector2 m_LookVector;

    public Opsive.UltimateCharacterController.Camera.CameraController CameraController
    {
      get => this.m_CameraController;
    }

    public UltimateCharacterLocomotion CharacterLocomotion => this.m_CharacterLocomotion;

    public Vector2 LookVector
    {
      set => this.m_LookVector = value;
    }

    public void Initialize(Opsive.UltimateCharacterController.Camera.CameraController cameraController)
    {
      this.Initialize(cameraController.transform);
      this.m_CameraController = cameraController;
      this.OnAttachCharacter(this.m_CameraController.Character);
      Opsive.Shared.Events.EventHandler.RegisterEvent<GameObject>((object) this.m_CameraController.gameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
    }

    private void OnAttachCharacter(GameObject character)
    {
      if ((UnityEngine.Object) character != (UnityEngine.Object) null)
        this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(character);
      else
        this.m_CharacterLocomotion = (UltimateCharacterLocomotion) null;
    }

    public void Rotate(bool isRefuseTime = false)
    {
      this.RestoreFixedLocation();
      float horizontalMovement;
      switch (Singleton<GameSettingManager>.GetInstance().GetControlSetting().AccelerateType)
      {
        case AccelerateType.SpeedAcc:
          horizontalMovement = this.SpeedAccelerate(this.m_LookVector.x);
          break;
        case AccelerateType.DistanceAcc:
          horizontalMovement = this.DistanceAccelerate(this.m_LookVector.x);
          break;
        case AccelerateType.Close:
          horizontalMovement = this.m_LookVector.x;
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
      this.m_CameraController.Rotate(horizontalMovement, this.m_LookVector.y, isRefuseTime);
      if ((double) this.m_LookVector.magnitude <= 0.0099999997764825821)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("DispatchUICloseButtonMask", SkillIndex.Skill_LookTrackpad);
    }

    private float SpeedAccelerate(float oriDeltaYawRotation)
    {
      AnimationCurve speedAccCurve = Singleton<GameSettingManager>.GetInstance().settingAsset.SpeedAccCurve;
      float num1 = (float) Singleton<GameSettingManager>.GetInstance().GetControlSetting().HorizontalAccAmplitude / 100f;
      double time = (double) Mathf.Abs(oriDeltaYawRotation);
      float num2 = speedAccCurve.Evaluate((float) time) * num1;
      oriDeltaYawRotation *= 1f + num2;
      return oriDeltaYawRotation;
    }

    private float DistanceAccelerate(float oriDeltaYawRotation)
    {
      AnimationCurve disAccCurve = Singleton<GameSettingManager>.GetInstance().settingAsset.DisAccCurve;
      float num1 = (float) Singleton<GameSettingManager>.GetInstance().GetControlSetting().HorizontalAccAmplitude / 100f;
      double time = (double) Mathf.Abs(Singleton<CameraManager>.instance.distanceAcc_dis);
      float num2 = disAccCurve.Evaluate((float) time) * num1;
      oriDeltaYawRotation *= 1f + num2;
      return oriDeltaYawRotation;
    }

    public void Move(bool isRefuseTime = false)
    {
      this.m_CameraController.Move(this.m_LookVector.x, this.m_LookVector.y, isRefuseTime);
      this.AssignFixedLocation();
    }

    public void UnregisterCamera()
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<GameObject>((object) this.m_CameraController.gameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
    }
  }
}
