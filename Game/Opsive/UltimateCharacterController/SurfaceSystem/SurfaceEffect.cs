// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.SurfaceSystem.SurfaceEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.SurfaceSystem;

public class SurfaceEffect : ScriptableObject
{
  [Tooltip("Objects that should be spawned during a collision.")]
  [SerializeField]
  protected ObjectSpawnInfo[] m_SpawnedObjects;
  [Tooltip("An array of decals that can be spawned. A single decal will be randomlly chosen when the SurfaceEffect should spawn.")]
  [SerializeField]
  protected GameObject[] m_Decals;
  [Tooltip("The minimum scale of the decal.")]
  [SerializeField]
  protected float m_MinDecalScale = 1f;
  [Tooltip("The maximum scale of the decal.")]
  [SerializeField]
  protected float m_MaxDecalScale = 1f;
  [Tooltip("How close to the edge the decal is allowed to spawn. A value of 0 requires the full quad is required to sit on the background surface.")]
  [Range(0.0f, 0.5f)]
  [SerializeField]
  protected float m_AllowedDecalEdgeOverlap = 0.25f;
  [Tooltip("The AudioClips that can be triggered from a collision.")]
  [SerializeField]
  protected AudioClip[] m_AudioClips;
  [Tooltip("The minimum volume of the AudioClip.")]
  [SerializeField]
  protected float m_MinAudioVolume = 1f;
  [Tooltip("The maximum volume of the AudioClip.")]
  [SerializeField]
  protected float m_MaxAudioVolume = 1f;
  [Tooltip("The minimum pitch of the AudioClip.")]
  [SerializeField]
  protected float m_MinAudioPitch = 1f;
  [Tooltip("The maximum pitch of the AudioClip.")]
  [SerializeField]
  protected float m_MaxAudioPitch = 1f;
  [Tooltip("Should a maximum of one clip be played per frame? This prevents too many sounds from playing at once.")]
  [SerializeField]
  protected bool m_OneClipPerFrame;
  [Tooltip("Should the AudioClip be randomly selected? If false the clips will be played sequentially.")]
  [SerializeField]
  protected bool m_RandomClipSelection = true;
  [Tooltip("The name of the state that should be activated upon impact.")]
  [SerializeField]
  protected string m_StateName;
  [Tooltip("The number of seconds until the specified state is disabled. A value of -1 will require the state to be disabled manually.")]
  [SerializeField]
  protected float m_StateDisableTimer = 10f;
  private GameObject m_LastSpawnedDecal;
  private AudioClip m_LastPlayedAudioClip;
  private int m_LastPlayedAudioClipFrame;
  private int m_AudioClipIndex;

  public ObjectSpawnInfo[] SpawnedObjects
  {
    get => this.m_SpawnedObjects;
    set => this.m_SpawnedObjects = value;
  }

  public GameObject[] Decals
  {
    get => this.m_Decals;
    set => this.m_Decals = value;
  }

  public float MinDecalScale
  {
    get => this.m_MinDecalScale;
    set => this.m_MinDecalScale = value;
  }

  public float MaxDecalScale
  {
    get => this.m_MaxDecalScale;
    set => this.m_MaxDecalScale = value;
  }

  public float AllowedDecalEdgeOverlap
  {
    get => this.m_AllowedDecalEdgeOverlap;
    set => this.m_AllowedDecalEdgeOverlap = value;
  }

  public AudioClip[] AudioClips
  {
    get => this.m_AudioClips;
    set => this.m_AudioClips = value;
  }

  public float MinAudioVolume
  {
    get => this.m_MinAudioVolume;
    set => this.m_MinAudioVolume = value;
  }

  public float MaxAudioVolume
  {
    get => this.m_MaxAudioVolume;
    set => this.m_MaxAudioVolume = value;
  }

  public float MinAudioPitch
  {
    get => this.m_MinAudioPitch;
    set => this.m_MinAudioPitch = value;
  }

  public float MaxAudioPitch
  {
    get => this.m_MaxAudioPitch;
    set => this.m_MaxAudioPitch = value;
  }

  public bool OneClipPerFrame
  {
    get => this.m_OneClipPerFrame;
    set => this.m_OneClipPerFrame = value;
  }

  public bool RandomClipSelection
  {
    get => this.m_RandomClipSelection;
    set => this.m_RandomClipSelection = value;
  }

  public string StateName
  {
    get => this.m_StateName;
    set => this.m_StateName = value;
  }

  public float StateDisableTimer
  {
    get => this.m_StateDisableTimer;
    set => this.m_StateDisableTimer = value;
  }

  public void Spawn(
    RaycastHit hit,
    Vector3 gravityDirection,
    float timeScale,
    GameObject originator,
    bool spawnDecals)
  {
    this.SpawnObjects(hit, gravityDirection);
    this.PlayAudioClip(hit, timeScale, (GameObject) null);
    this.SetState(hit);
    if (!spawnDecals)
      return;
    this.SpawnDecal(hit);
  }

  private void SpawnObjects(RaycastHit hit, Vector3 gravityDirection)
  {
    for (int index = 0; index < this.m_SpawnedObjects.Length; ++index)
    {
      if (this.m_SpawnedObjects[index] != null)
        this.m_SpawnedObjects[index].Instantiate(hit.point, hit.normal, gravityDirection);
    }
  }

  private void SpawnDecal(RaycastHit hit)
  {
    GameObject decal = this.GetDecal();
    this.m_LastSpawnedDecal = decal;
    DecalManager.Spawn(decal, hit, Random.Range(this.m_MinDecalScale, this.m_MaxDecalScale), this.m_AllowedDecalEdgeOverlap);
  }

  private GameObject GetDecal()
  {
    if (this.m_Decals.Length == 0)
      return (GameObject) null;
    GameObject decal = this.m_Decals[Random.Range(0, this.m_Decals.Length)];
    if ((Object) decal == (Object) null)
      return (GameObject) null;
    while (this.m_Decals.Length > 1 && (Object) decal == (Object) this.m_LastSpawnedDecal)
    {
      decal = this.m_Decals[Random.Range(0, this.m_Decals.Length)];
      if ((Object) decal == (Object) null)
        return (GameObject) null;
    }
    return decal;
  }

  public void SpawnFootprint(
    RaycastHit hit,
    Vector3 gravityDirection,
    float timeScale,
    GameObject originator,
    bool spawnDecals,
    Vector3 footprintDirection,
    bool flipFootprint)
  {
    this.SpawnObjects(hit, gravityDirection);
    this.PlayAudioClip(hit, timeScale, originator);
    this.SetState(hit);
    if (!spawnDecals)
      return;
    DecalManager.SpawnFootprint(this.GetDecal(), hit, Random.Range(this.m_MinDecalScale, this.m_MaxDecalScale), this.m_AllowedDecalEdgeOverlap, footprintDirection, flipFootprint);
  }

  private void PlayAudioClip(RaycastHit hit, float timeScale, GameObject originator)
  {
    if (this.m_AudioClips == null || this.m_AudioClips.Length == 0 || this.m_OneClipPerFrame && this.m_LastPlayedAudioClipFrame == Time.frameCount)
      return;
    AudioClip audioClip;
    if (this.m_RandomClipSelection)
    {
      audioClip = this.m_AudioClips[Random.Range(0, this.m_AudioClips.Length)];
    }
    else
    {
      audioClip = this.m_AudioClips[this.m_AudioClipIndex];
      this.m_AudioClipIndex = (this.m_AudioClipIndex + 1) % this.m_AudioClips.Length;
    }
    while (this.m_AudioClips.Length > 1 && (Object) audioClip == (Object) this.m_LastPlayedAudioClip)
    {
      audioClip = this.m_AudioClips[Random.Range(0, this.m_AudioClips.Length)];
      if ((Object) audioClip == (Object) null)
        return;
    }
    float pitch = Random.Range(this.m_MinAudioPitch, this.m_MaxAudioPitch) * Time.timeScale * timeScale;
    if ((Object) originator != (Object) null)
    {
      AudioManager.Play(originator, audioClip, pitch);
    }
    else
    {
      float volume = Random.Range(this.m_MinAudioVolume, this.m_MaxAudioVolume);
      AudioManager.PlayAtPosition(audioClip, hit.point, volume, pitch);
    }
    this.m_LastPlayedAudioClip = audioClip;
    this.m_LastPlayedAudioClipFrame = Time.frameCount;
  }

  private void SetState(RaycastHit hit)
  {
    if (string.IsNullOrEmpty(this.m_StateName))
      return;
    GameObject gameObject = hit.transform.gameObject;
    StateManager.SetState(gameObject, this.m_StateName, true);
    if ((double) this.m_StateDisableTimer == -1.0)
      return;
    StateManager.DeactivateStateTimer(gameObject, this.m_StateName, this.m_StateDisableTimer);
  }
}
