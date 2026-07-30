// Decompiled with JetBrains decompiler
// Type: TrailsFX.TrailEffectProfile
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
namespace TrailsFX;

[CreateAssetMenu(menuName = "Trail FX Profile", fileName = "Trail FX Profile", order = 100)]
public class TrailEffectProfile : ScriptableObject
{
  public TrailEffectProfile profile;
  [Tooltip("If enabled, settings will be synced with profile.")]
  public bool active = true;
  public int ignoreFrames = 3;
  public float duration = 0.5f;
  public bool continuous;
  public bool smooth;
  public bool checkWorldPosition;
  public float minDistance = 0.1f;
  public PositionChangeRelative worldPositionRelativeOption;
  public Transform worldPositionRelativeTransform;
  public bool checkScreenPosition = true;
  public int minPixelDistance = 10;
  public int maxStepsPerFrame = 12;
  public bool checkTime;
  public float timeInterval = 1f;
  public bool checkCollisions;
  public bool orientToSurface = true;
  public bool ground;
  public float surfaceOffset = 0.05f;
  public LayerMask collisionLayerMask = -1;
  public bool drawBehind = true;
  public int subMeshMask = -1;
  public CullMode cullMode = CullMode.Back;
  public Gradient colorOverTime;
  public ColorSequence colorSequence;
  public Color color = Color.white;
  public float colorCycleDuration = 3f;
  public float pingPongSpeed = 1f;
  public Gradient colorStartPalette;
  public Camera cam;
  public TrailStyle effect;
  public Texture2D texture;
  public Vector3 scale = Vector3.one;
  public Vector3 scaleStartRandomMin = Vector3.one;
  public Vector3 scaleStartRandomMax = Vector3.one;
  public AnimationCurve scaleOverTime;
  public bool scaleUniform;
  public Vector3 localPositionRandomMin;
  public Vector3 localPositionRandomMax;
  public float laserBandWidth = 0.1f;
  public float laserIntensity = 20f;
  public float laserFlash = 0.2f;
  public Color trailTint = new Color(0.0f, 0.0f, 0.1f);
  public Transform lookTarget;
  public bool lookToCamera = true;
  [Range(0.0f, 1f)]
  public float textureCutOff = 0.5f;
  [Range(0.0f, 1f)]
  public float normalThreshold = 0.3f;
  public bool useLastAnimationState;
  public int maxBatches = 50;
  public int meshPoolSize = 256 /*0x0100*/;
  [Tooltip("Allowed animation states separated by commas")]
  public string animationStates;

  public void Load(TrailEffect effect)
  {
    effect.active = this.active;
    effect.ignoreFrames = this.ignoreFrames;
    effect.duration = this.duration;
    effect.continuous = this.continuous;
    effect.smooth = this.smooth;
    effect.checkWorldPosition = this.checkWorldPosition;
    effect.minDistance = this.minDistance;
    effect.worldPositionRelativeOption = this.worldPositionRelativeOption;
    effect.worldPositionRelativeTransform = this.worldPositionRelativeTransform;
    effect.checkScreenPosition = this.checkScreenPosition;
    effect.minPixelDistance = this.minPixelDistance;
    effect.maxStepsPerFrame = this.maxStepsPerFrame;
    effect.checkTime = this.checkTime;
    effect.timeInterval = this.timeInterval;
    effect.checkCollisions = this.checkCollisions;
    effect.orientToSurface = this.orientToSurface;
    effect.ground = this.ground;
    effect.surfaceOffset = this.surfaceOffset;
    effect.collisionLayerMask = this.collisionLayerMask;
    effect.cullMode = this.cullMode;
    effect.subMeshMask = this.subMeshMask;
    effect.drawBehind = this.drawBehind;
    effect.colorOverTime = this.colorOverTime;
    effect.color = this.color;
    effect.colorSequence = this.colorSequence;
    effect.colorCycleDuration = this.colorCycleDuration;
    effect.colorStartPalette = this.colorStartPalette;
    effect.trailTint = this.trailTint;
    effect.pingPongSpeed = this.pingPongSpeed;
    effect.effect = this.effect;
    effect.texture = this.texture;
    effect.scale = this.scale;
    effect.scaleStartRandomMin = this.scaleStartRandomMin;
    effect.scaleStartRandomMax = this.scaleStartRandomMax;
    effect.scaleOverTime = this.scaleOverTime;
    effect.scaleUniform = this.scaleUniform;
    effect.localPositionRandomMin = this.localPositionRandomMin;
    effect.localPositionRandomMax = this.localPositionRandomMax;
    effect.laserBandWidth = this.laserBandWidth;
    effect.laserIntensity = this.laserIntensity;
    effect.laserFlash = this.laserFlash;
    effect.lookTarget = this.lookTarget;
    effect.lookToCamera = this.lookToCamera;
    effect.textureCutOff = this.textureCutOff;
    effect.normalThreshold = this.normalThreshold;
    effect.useLastAnimationState = this.useLastAnimationState;
    effect.maxBatches = this.maxBatches;
    effect.meshPoolSize = this.meshPoolSize;
    effect.animationStates = this.animationStates;
    effect.UpdateMaterialProperties();
  }

  public void Save(TrailEffect effect)
  {
    this.active = effect.active;
    this.ignoreFrames = effect.ignoreFrames;
    this.duration = effect.duration;
    this.continuous = effect.continuous;
    this.smooth = effect.smooth;
    this.checkWorldPosition = effect.checkWorldPosition;
    this.minDistance = effect.minDistance;
    this.worldPositionRelativeOption = effect.worldPositionRelativeOption;
    this.worldPositionRelativeTransform = effect.worldPositionRelativeTransform;
    this.checkScreenPosition = effect.checkScreenPosition;
    this.minPixelDistance = effect.minPixelDistance;
    this.maxStepsPerFrame = effect.maxStepsPerFrame;
    this.checkTime = effect.checkTime;
    this.timeInterval = effect.timeInterval;
    this.checkCollisions = effect.checkCollisions;
    this.orientToSurface = effect.orientToSurface;
    this.ground = effect.ground;
    this.surfaceOffset = effect.surfaceOffset;
    this.collisionLayerMask = effect.collisionLayerMask;
    this.drawBehind = effect.drawBehind;
    this.cullMode = effect.cullMode;
    this.subMeshMask = effect.subMeshMask;
    this.colorOverTime = effect.colorOverTime;
    this.color = effect.color;
    this.colorSequence = effect.colorSequence;
    this.colorCycleDuration = effect.colorCycleDuration;
    this.colorStartPalette = effect.colorStartPalette;
    this.trailTint = effect.trailTint;
    this.pingPongSpeed = effect.pingPongSpeed;
    this.effect = effect.effect;
    this.texture = effect.texture;
    this.scale = effect.scale;
    this.scaleStartRandomMin = effect.scaleStartRandomMin;
    this.scaleStartRandomMax = effect.scaleStartRandomMax;
    this.scaleOverTime = effect.scaleOverTime;
    this.scaleUniform = effect.scaleUniform;
    this.localPositionRandomMin = effect.localPositionRandomMin;
    this.localPositionRandomMax = effect.localPositionRandomMax;
    this.laserBandWidth = effect.laserBandWidth;
    this.laserIntensity = effect.laserIntensity;
    this.laserFlash = effect.laserFlash;
    this.lookTarget = effect.lookTarget;
    this.lookToCamera = effect.lookToCamera;
    this.textureCutOff = effect.textureCutOff;
    this.normalThreshold = effect.normalThreshold;
    this.useLastAnimationState = effect.useLastAnimationState;
    this.maxBatches = effect.maxBatches;
    this.meshPoolSize = effect.meshPoolSize;
    this.animationStates = effect.animationStates;
  }
}
