// Decompiled with JetBrains decompiler
// Type: TrailsFX.TrailEffect
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
namespace TrailsFX;

[ExecuteInEditMode]
[HelpURL("https://kronnect.com/support")]
[DefaultExecutionOrder(100)]
public class TrailEffect : MonoBehaviour
{
  public TrailEffectProfile profile;
  [Tooltip("If enabled, settings will be synced with profile.")]
  public bool profileSync;
  public Transform target;
  [SerializeField]
  private bool _active = true;
  public bool executeInEditMode;
  public int ignoreFrames;
  [Tooltip("The duration of this trail.")]
  public float duration = 0.5f;
  public bool continuous;
  [Tooltip("Use max steps to create a smooth trail if trigger condition is satisfied.")]
  public bool smooth;
  public bool checkWorldPosition;
  public float minDistance = 0.1f;
  public PositionChangeRelative worldPositionRelativeOption;
  public Transform worldPositionRelativeTransform;
  public bool checkScreenPosition = true;
  public int minPixelDistance = 10;
  public int stepsBufferSize = 1023 /*0x03FF*/;
  public int maxStepsPerFrame = 12;
  public bool checkTime;
  public float timeInterval = 1f;
  public bool checkCollisions;
  public bool orientToSurface = true;
  public bool ground;
  public float surfaceOffset = 0.05f;
  public LayerMask collisionLayerMask = -1;
  public bool drawBehind = true;
  public CullMode cullMode = CullMode.Back;
  public int subMeshMask = -1;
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
  [Tooltip("Add trails only during these animation states.")]
  public string animationStates;
  [Tooltip("The animator component. If not specified, first animator component found in children or parent will be used.")]
  public Animator animator;
  public Transform lookTarget;
  public bool lookToCamera = true;
  [Range(0.0f, 1f)]
  public float textureCutOff = 0.25f;
  [Range(0.0f, 1f)]
  public float normalThreshold = 0.3f;
  public bool useLastAnimationState;
  public int maxBatches = 50;
  public int meshPoolSize = 10;
  private const string SKW_ALPHACLIP = "TRAIL_ALPHACLIP";
  private const int MAX_BATCH_INSTANCES = 1023 /*0x03FF*/;
  private const int BAKED_GRADIENTS_LENGTH = 256 /*0x0100*/;
  private TrailEffect.SnapshotTransform[] trail;
  private TrailEffect.SnapshotIndex[] sortIndices;
  private int trailIndex;
  private Mesh[] meshPool;
  private int meshPoolIndex;
  private Material trailMask;
  private Material trailClearMask;
  private Material[] trailMaterial;
  private Renderer theRenderer;
  private Vector3 lastCornerMinPos;
  private Vector3 lastCornerMaxPos;
  private Vector3 lastPosition;
  private Vector3 lastRandomizedPosition;
  private Vector3 lastRelativePosition;
  private Quaternion lastRotation;
  private float lastIntervalTimeCheck;
  private MaterialPropertyBlock properties;
  private Matrix4x4[] matrices;
  private Vector4[] colors;
  private static int globalRenderQueue = 3100;
  private int renderQueue;
  private SkinnedMeshRenderer skinnedMeshRenderer;
  private bool isSkinned;
  private int bakeTime;
  private int batchNumber;
  private static Mesh quadMesh;
  private Dictionary<string, Material> effectMaterials;
  private bool orient;
  private Vector3 groundNormal;
  private int startFrameCount;
  private float smoothDuration;
  private bool isLimitedToAnimationStates;
  private int[] stateHashes;
  private bool supportsGPUInstancing;
  private MaterialPropertyBlock propertyBlock;
  private Color colorRandomAtStart;
  private Color[] bakedColorOverTime;
  private Color[] bakedColorStartPalette;
  private float[] bakedScaleOverTime;
  private bool wasInactive;

  public bool active
  {
    get => this._active;
    set
    {
      this._active = value;
      if (this._active)
        return;
      this.wasInactive = true;
    }
  }

  public void Preload() => this.OnEnable();

  private void OnEnable()
  {
    this.CheckEditorSettings();
    this.renderQueue = TrailEffect.globalRenderQueue;
    TrailEffect.globalRenderQueue += this.maxBatches + 2;
    if (TrailEffect.globalRenderQueue > 3500)
      TrailEffect.globalRenderQueue = 3100;
    if ((UnityEngine.Object) this.trailMask == (UnityEngine.Object) null)
    {
      this.trailMask = new Material(Resources.Load<Shader>("TrailsFX/TrailMask"));
      this.trailMask.hideFlags = HideFlags.DontSave;
    }
    this.trailMask.renderQueue = this.renderQueue;
    if ((UnityEngine.Object) this.trailClearMask == (UnityEngine.Object) null)
    {
      this.trailClearMask = UnityEngine.Object.Instantiate<Material>(Resources.Load<Material>("TrailsFX/TrailClearMask"));
      this.trailClearMask.hideFlags = HideFlags.DontSave;
    }
    if (this.properties == null)
      this.properties = new MaterialPropertyBlock();
    else
      this.properties.Clear();
    this.supportsGPUInstancing = false;
    if (!this.supportsGPUInstancing)
    {
      if (this.propertyBlock == null)
        this.propertyBlock = new MaterialPropertyBlock();
      else
        this.propertyBlock.Clear();
    }
    if (this.profileSync && (UnityEngine.Object) this.profile != (UnityEngine.Object) null)
      this.profile.Load(this);
    this.Clear();
  }

  private void DestroyMaterial(Material mat)
  {
    if (!((UnityEngine.Object) mat != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) mat);
  }

  private void OnDestroy()
  {
    this.DestroyMaterial(this.trailMask);
    this.DestroyMaterial(this.trailClearMask);
    if (this.trailMaterial != null)
    {
      for (int index = 0; index < this.trailMaterial.Length; ++index)
        this.DestroyMaterial(this.trailMaterial[index]);
    }
    if (this.effectMaterials != null)
    {
      foreach (KeyValuePair<string, Material> effectMaterial in this.effectMaterials)
        this.DestroyMaterial(effectMaterial.Value);
    }
    if (this.isSkinned && this.meshPool != null)
    {
      for (int index = 0; index < this.meshPool.Length; ++index)
      {
        if ((UnityEngine.Object) this.meshPool[index] != (UnityEngine.Object) null)
          UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.meshPool[index]);
      }
    }
    if (this.trail != null)
    {
      for (int index = 0; index < this.trail.Length; ++index)
      {
        this.trail[index].time = float.MinValue;
        this.trail[index].meshIndex = -1;
      }
      this.trail = (TrailEffect.SnapshotTransform[]) null;
    }
    this.matrices = (Matrix4x4[]) null;
    this.colors = (Vector4[]) null;
    this.sortIndices = (TrailEffect.SnapshotIndex[]) null;
    this.meshPool = (Mesh[]) null;
  }

  private void OnValidate() => this.CheckEditorSettings();

  private void Start()
  {
    this.startFrameCount = Time.frameCount;
    if (this.executeInEditMode || Application.isPlaying)
      this.UpdateMaterialProperties();
    this.colorRandomAtStart = this.bakedColorStartPalette[UnityEngine.Random.Range(0, 256 /*0x0100*/)];
  }

  private void OnDisable()
  {
  }

  private void LateUpdate()
  {
    if (!this.executeInEditMode && !Application.isPlaying || this.trail == null)
      return;
    if ((UnityEngine.Object) this.cam == (UnityEngine.Object) null)
    {
      this.cam = Camera.main;
      if ((UnityEngine.Object) this.cam == (UnityEngine.Object) null)
      {
        this.cam = UnityEngine.Object.FindObjectOfType<Camera>();
        if ((UnityEngine.Object) this.cam == (UnityEngine.Object) null)
          return;
      }
    }
    this.AddSnapshot();
    this.RenderTrail();
  }

  private void OnCollisionEnter(Collision collision)
  {
    if (!this.checkCollisions || !this.active || (1 << collision.gameObject.layer & (int) this.collisionLayerMask) == 0)
      return;
    ContactPoint contact = collision.GetContact(0);
    Vector3 pos = contact.point + contact.normal * this.surfaceOffset;
    Quaternion rotation;
    if (this.orientToSurface)
      rotation = Quaternion.LookRotation(-contact.normal);
    else if ((UnityEngine.Object) this.lookTarget != (UnityEngine.Object) null)
      rotation = Quaternion.LookRotation(pos - this.lookTarget.transform.position);
    else if (this.lookToCamera)
    {
      Camera camera = this.cam;
      if ((UnityEngine.Object) camera == (UnityEngine.Object) null)
        camera = Camera.main;
      rotation = !((UnityEngine.Object) camera != (UnityEngine.Object) null) ? this.target.rotation : Quaternion.LookRotation(pos - camera.transform.position);
    }
    else
      rotation = this.target.rotation;
    this.AddSnapshot(pos, rotation);
  }

  public void CheckEditorSettings()
  {
    if ((UnityEngine.Object) this.target == (UnityEngine.Object) null)
      this.target = this.transform;
    if (this.colorOverTime == null)
    {
      this.colorOverTime = new Gradient();
      GradientColorKey[] colorKeys = new GradientColorKey[2];
      colorKeys[0].color = Color.yellow;
      colorKeys[0].time = 0.0f;
      colorKeys[1].color = Color.yellow;
      colorKeys[1].time = 1f;
      GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];
      alphaKeys[0].alpha = 1f;
      alphaKeys[0].time = 0.0f;
      alphaKeys[1].alpha = 1f;
      alphaKeys[1].time = 10f;
      this.colorOverTime.SetKeys(colorKeys, alphaKeys);
    }
    if (this.scaleOverTime == null)
    {
      this.scaleOverTime = new AnimationCurve();
      Keyframe[] keyframeArray = new Keyframe[2];
      keyframeArray[0].value = 1f;
      keyframeArray[1].time = 0.0f;
      keyframeArray[1].value = 1f;
      keyframeArray[1].time = 1f;
      this.scaleOverTime.keys = keyframeArray;
    }
    if (this.colorStartPalette != null)
      return;
    this.colorStartPalette = new Gradient();
    GradientColorKey[] gradientColorKeyArray = new GradientColorKey[3];
    gradientColorKeyArray[0].color = Color.red;
    gradientColorKeyArray[0].time = 0.0f;
    gradientColorKeyArray[1].color = Color.green;
    gradientColorKeyArray[1].time = 0.5f;
    gradientColorKeyArray[2].color = Color.blue;
    gradientColorKeyArray[2].time = 1f;
    this.colorStartPalette.colorKeys = gradientColorKeyArray;
  }

  public void Clear()
  {
    this.UpdateMaterialProperties();
    if ((UnityEngine.Object) this.theRenderer != (UnityEngine.Object) null)
      this.StoreCurrentPositions();
    this.lastRandomizedPosition = this.GetRandomizedPosition();
    this.lastRotation = this.target.rotation;
    this.meshPoolIndex = 0;
    if (this.trail != null)
    {
      for (int index = 0; index < this.trail.Length; ++index)
        this.trail[index].time = float.MinValue;
    }
    this.trailIndex = -1;
    this.startFrameCount = Time.frameCount;
  }

  public void UpdateMaterialProperties()
  {
    this.CheckEditorSettings();
    if (this.bakedColorOverTime == null || this.bakedColorOverTime.Length == 0)
      this.bakedColorOverTime = new Color[256 /*0x0100*/];
    if (this.bakedScaleOverTime == null || this.bakedScaleOverTime.Length == 0)
      this.bakedScaleOverTime = new float[256 /*0x0100*/];
    if (this.bakedColorStartPalette == null || this.bakedColorStartPalette.Length == 0)
      this.bakedColorStartPalette = new Color[256 /*0x0100*/];
    for (int index = 0; index < 256 /*0x0100*/; ++index)
    {
      float time = (float) index / 256f;
      this.bakedColorOverTime[index] = this.colorOverTime.Evaluate(time);
      this.bakedScaleOverTime[index] = this.scaleOverTime.Evaluate(time);
      this.bakedColorStartPalette[index] = this.colorStartPalette.Evaluate(time);
    }
    this.groundNormal = Vector3.up;
    this.skinnedMeshRenderer = (SkinnedMeshRenderer) null;
    this.theRenderer = this.target.GetComponentInChildren<Renderer>();
    if ((UnityEngine.Object) this.theRenderer == (UnityEngine.Object) null)
    {
      this.trail = (TrailEffect.SnapshotTransform[]) null;
      if (!Application.isPlaying)
        return;
      this.enabled = false;
    }
    else
    {
      this.isLimitedToAnimationStates = false;
      if (!string.IsNullOrEmpty(this.animationStates))
      {
        if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null)
        {
          this.animator = this.target.GetComponentInChildren<Animator>();
          if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null)
            this.animator = this.target.GetComponentInParent<Animator>();
        }
        this.isLimitedToAnimationStates = (UnityEngine.Object) this.animator != (UnityEngine.Object) null;
        if (this.isLimitedToAnimationStates)
        {
          string[] strArray = this.animationStates.Split(new char[1]
          {
            ','
          }, StringSplitOptions.RemoveEmptyEntries);
          int length = strArray.Length;
          this.stateHashes = new int[length];
          for (int index = 0; index < length; ++index)
            this.stateHashes[index] = Animator.StringToHash(strArray[index].Trim());
        }
      }
      this.isSkinned = this.theRenderer is SkinnedMeshRenderer;
      if (this.isSkinned)
      {
        this.meshPoolSize = 25;
        this.skinnedMeshRenderer = (SkinnedMeshRenderer) this.theRenderer;
        int meshPoolSize = this.meshPoolSize;
        if (this.meshPool == null || this.meshPool.Length != meshPoolSize)
          this.meshPool = new Mesh[this.meshPoolSize];
        for (int index = 0; index < this.meshPool.Length; ++index)
        {
          if ((UnityEngine.Object) this.meshPool[index] == (UnityEngine.Object) null)
          {
            this.meshPool[index] = new Mesh();
            this.meshPool[index].hideFlags = HideFlags.DontSave;
          }
        }
      }
      else
      {
        MeshCollider component1 = this.theRenderer.GetComponent<MeshCollider>();
        if (this.meshPool == null || this.meshPool.Length != 1)
          this.meshPool = new Mesh[1];
        if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
        {
          this.meshPool[0] = component1.sharedMesh;
        }
        else
        {
          MeshFilter component2 = this.theRenderer.GetComponent<MeshFilter>();
          if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
            this.meshPool[0] = component2.sharedMesh;
        }
      }
      if (!this.executeInEditMode && !Application.isPlaying)
        return;
      this.orient = false;
      if ((UnityEngine.Object) this.trailMask == (UnityEngine.Object) null)
        return;
      this.trailMask.DisableKeyword("TRAIL_ALPHACLIP");
      this.trailMask.mainTexture = (Texture) null;
      this.trailMask.SetInt("_Cull", (int) this.cullMode);
      Material original = (Material) null;
      switch (this.effect)
      {
        case TrailStyle.Color:
          original = this.GetEffectMaterial("TrailEffectOutline");
          break;
        case TrailStyle.TextureStamp:
          original = this.GetEffectMaterial("TrailEffectTextureStamp");
          if ((UnityEngine.Object) TrailEffect.quadMesh == (UnityEngine.Object) null)
            TrailEffect.quadMesh = this.BuildQuadMesh();
          this.orient = this.ground && this.orientToSurface || this.lookToCamera || (UnityEngine.Object) this.lookTarget != (UnityEngine.Object) null;
          break;
        case TrailStyle.Clone:
          original = this.GetEffectMaterial("TrailEffectClone");
          break;
        case TrailStyle.Outline:
          original = this.GetEffectMaterial("TrailEffectOutline");
          break;
        case TrailStyle.SpaceDistortion:
          original = this.GetEffectMaterial("TrailEffectDistort");
          break;
        case TrailStyle.Dash:
          original = this.GetEffectMaterial("TrailEffectLaser");
          break;
      }
      if ((UnityEngine.Object) original == (UnityEngine.Object) null)
      {
        this.trail = (TrailEffect.SnapshotTransform[]) null;
        this.enabled = false;
      }
      else
      {
        original.SetInt("_Cull", (int) this.cullMode);
        if (this.trailMaterial == null || this.trailMaterial.Length != this.maxBatches)
        {
          if (this.trailMaterial != null)
          {
            for (int index = 0; index < this.trailMaterial.Length; ++index)
              this.DestroyMaterial(this.trailMaterial[index]);
          }
          this.trailMaterial = new Material[this.maxBatches];
        }
        for (int index = 0; index < this.trailMaterial.Length; ++index)
        {
          if ((UnityEngine.Object) this.trailMaterial[index] == (UnityEngine.Object) null || (UnityEngine.Object) this.trailMaterial[index].shader != (UnityEngine.Object) original.shader)
          {
            this.trailMaterial[index] = UnityEngine.Object.Instantiate<Material>(original);
            this.trailMaterial[index].hideFlags = HideFlags.DontSave;
          }
          this.SetMaterialProperties(this.trailMaterial[index]);
          this.trailMaterial[index].renderQueue = this.renderQueue + index + 1;
        }
        this.trailClearMask.renderQueue = this.renderQueue + this.maxBatches + 1;
        this.trailClearMask.SetInt("_Cull", (int) this.cullMode);
        if (this.trail == null || this.trail.Length != this.stepsBufferSize)
        {
          this.trail = new TrailEffect.SnapshotTransform[this.stepsBufferSize];
          for (int index = 0; index < this.trail.Length; ++index)
            this.trail[index].time = float.MinValue;
          this.trailIndex = -1;
        }
        if (this.sortIndices == null || this.sortIndices.Length != this.stepsBufferSize)
          this.sortIndices = new TrailEffect.SnapshotIndex[this.stepsBufferSize];
        if (this.matrices == null || this.matrices.Length != 1023 /*0x03FF*/)
          this.matrices = new Matrix4x4[1023 /*0x03FF*/];
        if (this.colors == null || this.colors.Length != 1023 /*0x03FF*/)
          this.colors = new Vector4[1023 /*0x03FF*/];
        this.StoreCurrentPositions();
      }
    }
  }

  public void SetProfile(TrailEffectProfile profile)
  {
    if (!((UnityEngine.Object) profile != (UnityEngine.Object) null))
      return;
    profile.Load(this);
  }

  private void SetMaterialProperties(Material trailMat)
  {
    switch (this.effect)
    {
      case TrailStyle.Color:
        trailMat.SetFloat("_NormalThreshold", this.normalThreshold);
        break;
      case TrailStyle.TextureStamp:
        trailMat.renderQueue = this.renderQueue + 1;
        trailMat.mainTexture = (Texture) this.texture;
        trailMat.SetFloat("_CutOff", this.textureCutOff);
        this.trailMask.mainTexture = (Texture) this.texture;
        this.trailMask.SetFloat("_CutOff", this.textureCutOff);
        this.trailMask.EnableKeyword("TRAIL_ALPHACLIP");
        break;
      case TrailStyle.Clone:
        Material sharedMaterial = this.theRenderer.sharedMaterial;
        if (!((UnityEngine.Object) sharedMaterial != (UnityEngine.Object) null))
          break;
        trailMat.mainTexture = sharedMaterial.mainTexture;
        trailMat.mainTextureScale = sharedMaterial.mainTextureScale;
        trailMat.mainTextureOffset = sharedMaterial.mainTextureOffset;
        trailMat.SetFloat("_CutOff", this.textureCutOff);
        if ((double) this.textureCutOff > 0.0)
        {
          trailMat.EnableKeyword("TRAIL_ALPHACLIP");
          break;
        }
        trailMat.DisableKeyword("TRAIL_ALPHACLIP");
        break;
      case TrailStyle.Outline:
        trailMat.SetFloat("_NormalThreshold", this.normalThreshold);
        break;
      case TrailStyle.SpaceDistortion:
        trailMat.SetColor("_AdditiveTint", this.trailTint);
        break;
      case TrailStyle.Dash:
        trailMat.SetVector("_LaserData", (Vector4) new Vector3(this.laserBandWidth, this.laserIntensity, this.laserFlash));
        break;
    }
  }

  private Material GetEffectMaterial(string materialName)
  {
    if (this.effectMaterials == null)
      this.effectMaterials = new Dictionary<string, Material>();
    Material effectMaterial;
    if (!this.effectMaterials.TryGetValue(materialName, out effectMaterial))
    {
      Material original = Resources.Load<Material>("TrailsFX/" + materialName);
      if ((UnityEngine.Object) original == (UnityEngine.Object) null)
        return (Material) null;
      effectMaterial = UnityEngine.Object.Instantiate<Material>(original);
      effectMaterial.hideFlags = HideFlags.DontSave;
      this.effectMaterials[materialName] = effectMaterial;
    }
    return effectMaterial;
  }

  private Mesh BuildQuadMesh()
  {
    Mesh mesh = new Mesh();
    mesh.name = "TrailQuadMesh";
    Vector3[] vector3Array1 = new Vector3[4];
    float y = 0.5f;
    float x = 0.5f;
    vector3Array1[0] = new Vector3(-x, -y, 0.0f);
    vector3Array1[1] = new Vector3(-x, y, 0.0f);
    vector3Array1[2] = new Vector3(x, -y, 0.0f);
    vector3Array1[3] = new Vector3(x, y, 0.0f);
    Vector2[] vector2Array = new Vector2[vector3Array1.Length];
    vector2Array[0] = new Vector2(0.0f, 0.0f);
    vector2Array[1] = new Vector2(0.0f, 1f);
    vector2Array[2] = new Vector2(1f, 0.0f);
    vector2Array[3] = new Vector2(1f, 1f);
    int[] numArray = new int[6]{ 0, 1, 2, 3, 2, 1 };
    Vector3[] vector3Array2 = new Vector3[vector3Array1.Length];
    for (int index = 0; index < vector3Array2.Length; ++index)
      vector3Array2[index] = Vector3.forward;
    mesh.vertices = vector3Array1;
    mesh.uv = vector2Array;
    mesh.triangles = numArray;
    mesh.normals = vector3Array2;
    mesh.RecalculateBounds();
    return mesh;
  }

  private Vector3 GetSnapshotScale()
  {
    if (this.scaleUniform)
    {
      float num = UnityEngine.Random.Range(this.scaleStartRandomMin.x, this.scaleStartRandomMax.x);
      if (this.isSkinned)
        return new Vector3(num * this.scale.x, num * this.scale.y, num * this.scale.z);
      Vector3 lossyScale = this.target.lossyScale;
      return new Vector3(lossyScale.x * this.scale.x * num, lossyScale.y * this.scale.y * num, lossyScale.z * this.scale.z * num);
    }
    if (this.isSkinned)
      return new Vector3(this.scale.x * UnityEngine.Random.Range(this.scaleStartRandomMin.x, this.scaleStartRandomMax.x), this.scale.y * UnityEngine.Random.Range(this.scaleStartRandomMin.y, this.scaleStartRandomMax.y), this.scale.z * UnityEngine.Random.Range(this.scaleStartRandomMin.z, this.scaleStartRandomMax.z));
    Vector3 lossyScale1 = this.target.lossyScale;
    return new Vector3(lossyScale1.x * this.scale.x * UnityEngine.Random.Range(this.scaleStartRandomMin.x, this.scaleStartRandomMax.x), lossyScale1.y * this.scale.y * UnityEngine.Random.Range(this.scaleStartRandomMin.y, this.scaleStartRandomMax.y), lossyScale1.z * this.scale.z * UnityEngine.Random.Range(this.scaleStartRandomMin.z, this.scaleStartRandomMax.z));
  }

  private Vector3 GetRandomizedPosition()
  {
    Vector3 vector3 = new Vector3(UnityEngine.Random.Range(this.localPositionRandomMin.x, this.localPositionRandomMax.x), UnityEngine.Random.Range(this.localPositionRandomMin.y, this.localPositionRandomMax.y), UnityEngine.Random.Range(this.localPositionRandomMin.z, this.localPositionRandomMax.z));
    Vector3 position = this.target.position;
    Vector3 randomizedPosition = !(this.lastPosition == position) ? Quaternion.LookRotation(position - this.lastPosition) * vector3 + position : vector3 + position;
    if (this.ground)
    {
      RaycastHit hitInfo;
      if (Physics.Raycast(new Ray(this.target.position, Vector3.down), out hitInfo))
      {
        randomizedPosition = hitInfo.point + randomizedPosition - this.target.position;
        this.groundNormal = hitInfo.normal;
      }
    }
    else if (this.effect == TrailStyle.TextureStamp)
      randomizedPosition += this.theRenderer.bounds.center - this.target.position;
    return randomizedPosition;
  }

  private Color GetSnapshotColor()
  {
    if (this.effect == TrailStyle.SpaceDistortion)
    {
      Vector2 normalized = ((Vector2) this.cam.WorldToViewportPoint(this.target.position) - (Vector2) this.cam.WorldToViewportPoint(this.lastPosition)).normalized;
      normalized.x += 0.5f;
      normalized.y += 0.5f;
      return new Color(normalized.x, normalized.y, 0.0f);
    }
    switch (this.colorSequence)
    {
      case ColorSequence.Cycle:
        if ((double) this.colorCycleDuration < 0.0)
          this.colorCycleDuration = 0.01f;
        double num;
        return this.bakedColorStartPalette[(int) (((num = (double) Time.time / (double) this.colorCycleDuration) - num) * 256.0)];
      case ColorSequence.PingPong:
        return this.bakedColorStartPalette[(int) ((double) Mathf.PingPong(Time.time * this.pingPongSpeed, 1f) * 256.0)];
      case ColorSequence.Random:
        return this.bakedColorStartPalette[UnityEngine.Random.Range(0, 256 /*0x0100*/)];
      case ColorSequence.FixedRandom:
        return this.colorRandomAtStart;
      default:
        return this.color;
    }
  }

  private void StoreCurrentPositions()
  {
    if (!this.executeInEditMode && !Application.isPlaying)
      return;
    Bounds bounds = this.theRenderer.bounds;
    this.lastCornerMinPos = bounds.min;
    this.lastCornerMaxPos = bounds.max;
    this.lastPosition = this.target.position;
    this.lastRelativePosition = this.lastPosition;
    if (this.worldPositionRelativeOption == PositionChangeRelative.OtherGameObject && (UnityEngine.Object) this.worldPositionRelativeTransform != (UnityEngine.Object) null)
      this.lastRelativePosition -= this.worldPositionRelativeTransform.position;
    this.lastRotation = this.target.rotation;
  }

  private void AddSnapshot()
  {
    if (!this.active || !this.theRenderer.enabled)
    {
      this.wasInactive = true;
    }
    else
    {
      if (this.wasInactive)
      {
        this.wasInactive = false;
        this.lastRandomizedPosition = this.GetRandomizedPosition();
        this.StoreCurrentPositions();
      }
      bool flag = Time.frameCount - this.startFrameCount < this.ignoreFrames;
      if (this.isLimitedToAnimationStates && !flag)
      {
        flag = true;
        int layerCount = this.animator.layerCount;
        for (int layerIndex = 0; layerIndex < layerCount & flag; ++layerIndex)
        {
          int shortNameHash = this.animator.GetCurrentAnimatorStateInfo(layerIndex).shortNameHash;
          for (int index = 0; index < this.stateHashes.Length; ++index)
          {
            if (this.stateHashes[index] == shortNameHash)
            {
              flag = false;
              break;
            }
          }
        }
      }
      if (flag)
      {
        this.lastRandomizedPosition = this.GetRandomizedPosition();
        this.StoreCurrentPositions();
      }
      else
      {
        float time = Time.time;
        int num1 = this.continuous ? this.maxStepsPerFrame : 0;
        if (num1 == 0)
        {
          if (this.checkWorldPosition)
          {
            Vector3 position = this.target.position;
            Vector3 b = this.lastPosition;
            if (this.worldPositionRelativeOption == PositionChangeRelative.OtherGameObject && (UnityEngine.Object) this.worldPositionRelativeTransform != (UnityEngine.Object) null)
            {
              position -= this.worldPositionRelativeTransform.position;
              b = this.lastRelativePosition;
            }
            float num2 = Vector3.Distance(position, b);
            if ((double) num2 >= (double) this.minDistance)
            {
              if (this.smooth)
                this.smoothDuration = time + 1f;
              else
                num1 = (int) ((double) num2 / (double) this.minDistance);
            }
          }
          if (this.checkScreenPosition)
          {
            if (this.minPixelDistance <= 0)
              this.minPixelDistance = 1;
            Vector2 viewportPoint1 = (Vector2) this.cam.WorldToViewportPoint(this.lastCornerMinPos);
            Camera cam1 = this.cam;
            Bounds bounds = this.theRenderer.bounds;
            Vector3 min = bounds.min;
            Vector2 viewportPoint2 = (Vector2) cam1.WorldToViewportPoint(min);
            int b = Mathf.Max(Mathf.CeilToInt(Mathf.Abs(viewportPoint2.x - viewportPoint1.x) * (float) this.cam.pixelWidth), Mathf.CeilToInt(Mathf.Abs(viewportPoint2.y - viewportPoint1.y) * (float) this.cam.pixelHeight)) / this.minPixelDistance;
            Vector2 viewportPoint3 = (Vector2) this.cam.WorldToViewportPoint(this.lastCornerMaxPos);
            Camera cam2 = this.cam;
            bounds = this.theRenderer.bounds;
            Vector3 max = bounds.max;
            Vector2 viewportPoint4 = (Vector2) cam2.WorldToViewportPoint(max);
            int num3 = Mathf.Max((int) ((double) Mathf.Abs(viewportPoint4.x - viewportPoint3.x) * (double) this.cam.pixelWidth), (int) ((double) Mathf.Abs(viewportPoint4.y - viewportPoint3.y) * (double) this.cam.pixelHeight));
            if (num3 >= this.minPixelDistance)
            {
              if (this.smooth)
              {
                this.smoothDuration = time + 1f;
              }
              else
              {
                int a = num3 / this.minPixelDistance;
                num1 = Mathf.Max(num1, Mathf.Max(a, b));
              }
            }
          }
          if (this.checkTime && (double) time - (double) this.lastIntervalTimeCheck >= (double) this.timeInterval)
          {
            this.lastIntervalTimeCheck = time;
            num1 = Mathf.Max(1, num1);
          }
        }
        if ((double) time < (double) this.smoothDuration)
          num1 = this.maxStepsPerFrame;
        if (num1 <= 0)
          return;
        if (num1 > this.maxStepsPerFrame)
          num1 = this.maxStepsPerFrame;
        this.SetupMesh();
        Vector3 randomizedPosition = this.GetRandomizedPosition();
        Vector3 vector3 = Vector3.zero;
        Vector3 upwards = Vector3.up;
        if (this.ground && this.orientToSurface)
        {
          vector3 = randomizedPosition + this.groundNormal;
          upwards = !(this.target.position != this.lastPosition) ? this.target.forward : this.target.position - this.lastPosition;
        }
        else if (this.orient)
        {
          if ((UnityEngine.Object) this.lookTarget != (UnityEngine.Object) null)
          {
            vector3 = this.lookTarget.position;
          }
          else
          {
            Camera camera = this.cam;
            if ((UnityEngine.Object) camera == (UnityEngine.Object) null)
              camera = Camera.main;
            if ((UnityEngine.Object) camera != (UnityEngine.Object) null)
              vector3 = camera.transform.position;
            else
              this.orient = false;
          }
        }
        Vector3 snapshotScale = this.GetSnapshotScale();
        Color snapshotColor = this.GetSnapshotColor();
        float num4 = time - Time.deltaTime;
        for (int index = 0; index < num1; ++index)
        {
          ++this.trailIndex;
          if (this.trailIndex >= this.trail.Length)
            this.trailIndex = 0;
          float t = (float) (index + 1) / (float) num1;
          Vector3 pos = Vector3.Lerp(this.lastRandomizedPosition, randomizedPosition, t);
          if (this.orient)
          {
            this.trail[this.trailIndex].matrix = Matrix4x4.TRS(pos, Quaternion.LookRotation(pos - vector3, upwards), snapshotScale);
          }
          else
          {
            Quaternion q = Quaternion.Slerp(this.lastRotation, this.target.rotation, t);
            this.trail[this.trailIndex].matrix = Matrix4x4.TRS(pos, q, snapshotScale);
          }
          this.trail[this.trailIndex].time = (float) ((double) num4 * (1.0 - (double) t) + (double) time * (double) t);
          this.trail[this.trailIndex].meshIndex = this.meshPoolIndex;
          this.trail[this.trailIndex].color = snapshotColor;
        }
        this.lastRandomizedPosition = randomizedPosition;
        this.StoreCurrentPositions();
      }
    }
  }

  private void AddSnapshot(Vector3 pos, Quaternion rotation)
  {
    if (!this.active || !this.theRenderer.enabled)
      return;
    this.SetupMesh();
    Vector3 snapshotScale = this.GetSnapshotScale();
    ++this.trailIndex;
    if (this.trailIndex >= this.trail.Length)
      this.trailIndex = 0;
    this.trail[this.trailIndex].matrix = Matrix4x4.TRS(pos, rotation, snapshotScale);
    this.trail[this.trailIndex].time = Time.time;
    this.trail[this.trailIndex].meshIndex = this.meshPoolIndex;
    this.trail[this.trailIndex].color = this.GetSnapshotColor();
  }

  private void RenderTrail()
  {
    if ((double) this.duration < 0.0)
      this.duration = 1f / 1000f;
    int count1 = 0;
    float time = Time.time;
    for (int index = 0; index < this.trail.Length; ++index)
    {
      float num = time - this.trail[index].time;
      if ((double) num < (double) this.duration)
      {
        this.sortIndices[count1].t = num / this.duration;
        this.sortIndices[count1].index = index;
        ++count1;
        if (count1 >= this.stepsBufferSize)
          break;
      }
    }
    if (count1 == 0)
      return;
    this.QuickSort(0, count1 - 1);
    this.batchNumber = 0;
    if (this.effect == TrailStyle.TextureStamp && count1 <= 1023 /*0x03FF*/)
    {
      this.SendToGPU(this.meshPoolIndex, 0, count1);
    }
    else
    {
      int meshIndex1 = this.trail[this.sortIndices[0].index].meshIndex;
      int startIndex = 0;
      int count2 = 1;
      for (int index = 1; index < count1; ++index)
      {
        int meshIndex2 = this.trail[this.sortIndices[index].index].meshIndex;
        if (meshIndex2 != meshIndex1 || count2 >= 1023 /*0x03FF*/)
        {
          this.SendToGPU(meshIndex1, startIndex, count2);
          meshIndex1 = meshIndex2;
          startIndex += count2;
          count2 = 0;
        }
        ++count2;
      }
      if (count2 <= 0)
        return;
      this.SendToGPU(meshIndex1, startIndex, count2);
    }
  }

  private void SendToGPU(int meshIndex, int startIndex, int count)
  {
    if (meshIndex < 0)
      return;
    Mesh mesh1 = this.effect == TrailStyle.TextureStamp ? TrailEffect.quadMesh : this.meshPool[meshIndex];
    if ((UnityEngine.Object) mesh1 == (UnityEngine.Object) null)
      return;
    int layer = this.target.gameObject.layer;
    if (this.drawBehind && this.batchNumber == 0)
    {
      Vector3 position = this.target.position;
      Mesh mesh2;
      Vector3 s;
      if (this.isSkinned)
      {
        mesh2 = this.SetupMesh();
        s = Vector3.one;
      }
      else
      {
        mesh2 = this.meshPool[meshIndex];
        s = this.target.lossyScale;
      }
      if ((UnityEngine.Object) mesh2 != (UnityEngine.Object) null)
      {
        Matrix4x4 matrix = Matrix4x4.TRS(position, this.target.rotation, s);
        if (this.subMeshMask > 0)
        {
          int subMeshCount = mesh2.subMeshCount;
          for (int submeshIndex = 0; submeshIndex < subMeshCount; ++submeshIndex)
          {
            if ((1 << submeshIndex & this.subMeshMask) != 0)
            {
              Graphics.DrawMesh(mesh2, matrix, this.trailMask, layer, (Camera) null, submeshIndex);
              Graphics.DrawMesh(mesh2, matrix, this.trailClearMask, layer, (Camera) null, submeshIndex);
            }
          }
        }
        else
        {
          Graphics.DrawMesh(mesh2, matrix, this.trailMask, layer);
          Graphics.DrawMesh(mesh2, matrix, this.trailClearMask, layer);
        }
      }
    }
    int index1 = 0;
    while (index1 < count)
    {
      int index2 = this.sortIndices[startIndex].index;
      float t = this.sortIndices[startIndex].t;
      int index3 = (int) (256.0 * (double) t) % 256 /*0x0100*/;
      Color color1 = this.trail[index2].color;
      Color color2 = this.bakedColorOverTime[index3];
      this.colors[index1].x = color2.r * color1.r;
      this.colors[index1].y = color2.g * color1.g;
      this.colors[index1].z = color2.b * color1.b;
      this.colors[index1].w = (float) ((double) color2.a * (double) color1.a * (1.0 - (double) t));
      float num = this.bakedScaleOverTime[index3];
      this.matrices[index1].m00 = this.trail[index2].matrix.m00 * num;
      this.matrices[index1].m01 = this.trail[index2].matrix.m01 * num;
      this.matrices[index1].m02 = this.trail[index2].matrix.m02 * num;
      this.matrices[index1].m03 = this.trail[index2].matrix.m03;
      this.matrices[index1].m10 = this.trail[index2].matrix.m10 * num;
      this.matrices[index1].m11 = this.trail[index2].matrix.m11 * num;
      this.matrices[index1].m12 = this.trail[index2].matrix.m12 * num;
      this.matrices[index1].m13 = this.trail[index2].matrix.m13;
      this.matrices[index1].m20 = this.trail[index2].matrix.m20 * num;
      this.matrices[index1].m21 = this.trail[index2].matrix.m21 * num;
      this.matrices[index1].m22 = this.trail[index2].matrix.m22 * num;
      this.matrices[index1].m23 = this.trail[index2].matrix.m23;
      this.matrices[index1].m30 = this.trail[index2].matrix.m30;
      this.matrices[index1].m31 = this.trail[index2].matrix.m31;
      this.matrices[index1].m32 = this.trail[index2].matrix.m32;
      this.matrices[index1].m33 = this.trail[index2].matrix.m33;
      ++index1;
      ++startIndex;
    }
    this.properties.SetVectorArray(TrailEffect.ShaderParams.ColorArrayId, this.colors);
    if (this.batchNumber < this.trailMaterial.Length - 1)
      ++this.batchNumber;
    if (this.supportsGPUInstancing)
    {
      for (int submeshIndex = 0; submeshIndex < mesh1.subMeshCount; ++submeshIndex)
      {
        if ((1 << submeshIndex & this.subMeshMask) != 0)
          Graphics.DrawMeshInstanced(mesh1, submeshIndex, this.trailMaterial[this.batchNumber], this.matrices, count, this.properties, ShadowCastingMode.Off, false, layer);
      }
      for (int submeshIndex = 0; submeshIndex < mesh1.subMeshCount; ++submeshIndex)
      {
        if ((1 << submeshIndex & this.subMeshMask) != 0)
          Graphics.DrawMeshInstanced(mesh1, submeshIndex, this.trailClearMask, this.matrices, count, (MaterialPropertyBlock) null, ShadowCastingMode.Off, false, layer);
      }
    }
    else
    {
      for (int index4 = 0; index4 < count; ++index4)
      {
        this.propertyBlock.SetVector(TrailEffect.ShaderParams.ColorArrayId, this.colors[index4]);
        for (int submeshIndex = 0; submeshIndex < mesh1.subMeshCount; ++submeshIndex)
        {
          if ((1 << submeshIndex & this.subMeshMask) != 0)
            Graphics.DrawMesh(mesh1, this.matrices[index4], this.trailMaterial[this.batchNumber], layer, (Camera) null, submeshIndex, this.propertyBlock, false, false);
        }
      }
      for (int submeshIndex = 0; submeshIndex < mesh1.subMeshCount; ++submeshIndex)
      {
        if ((1 << submeshIndex & this.subMeshMask) != 0)
        {
          for (int index5 = 0; index5 < count; ++index5)
            Graphics.DrawMesh(mesh1, this.matrices[index5], this.trailClearMask, layer, (Camera) null, submeshIndex, (MaterialPropertyBlock) null, false, false);
        }
      }
    }
  }

  private Mesh SetupMesh()
  {
    if (this.isSkinned)
    {
      int frameCount = Time.frameCount;
      if (frameCount != this.bakeTime)
      {
        ++this.meshPoolIndex;
        if (this.meshPoolIndex >= this.meshPool.Length)
          this.meshPoolIndex = 0;
        this.skinnedMeshRenderer.BakeMesh(this.meshPool[this.meshPoolIndex]);
        this.bakeTime = frameCount;
      }
    }
    return this.meshPool[this.meshPoolIndex];
  }

  private void QuickSort(int min, int max)
  {
    int min1 = min;
    int max1 = max;
    float t = this.sortIndices[(min + max) / 2].t;
    do
    {
      while ((double) this.sortIndices[min1].t < (double) t)
        ++min1;
      while ((double) this.sortIndices[max1].t > (double) t)
        --max1;
      if (min1 <= max1)
      {
        TrailEffect.SnapshotIndex sortIndex = this.sortIndices[min1];
        this.sortIndices[min1] = this.sortIndices[max1];
        this.sortIndices[max1] = sortIndex;
        ++min1;
        --max1;
      }
    }
    while (min1 <= max1);
    if (min < max1)
      this.QuickSort(min, max1);
    if (min1 >= max)
      return;
    this.QuickSort(min1, max);
  }

  private struct SnapshotTransform
  {
    public Matrix4x4 matrix;
    public float time;
    public int meshIndex;
    public Color color;
  }

  public struct SnapshotIndex
  {
    public float t;
    public int index;
  }

  private static class ShaderParams
  {
    public static int ColorArrayId = Shader.PropertyToID("_Colors");
  }
}
