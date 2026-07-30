// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SkeletonRenderer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

#nullable disable
namespace Spine.Unity;

[ExecuteAlways]
[RequireComponent(typeof (MeshFilter), typeof (MeshRenderer))]
[DisallowMultipleComponent]
[HelpURL("http://esotericsoftware.com/spine-unity-rendering")]
public class SkeletonRenderer : MonoBehaviour, ISkeletonComponent, IHasSkeletonDataAsset
{
  [SerializeField]
  public SkeletonDataAsset skeletonDataAsset;
  [SerializeField]
  [SpineSkin("", "", true, false, true)]
  public string initialSkinName;
  [SerializeField]
  public bool initialFlipX;
  [SerializeField]
  public bool initialFlipY;
  [FormerlySerializedAs("submeshSeparators")]
  [SerializeField]
  [SpineSlot("", "", false, true, false)]
  protected string[] separatorSlotNames = new string[0];
  [NonSerialized]
  public readonly List<Spine.Slot> separatorSlots = new List<Spine.Slot>();
  [Range(-0.1f, 0.0f)]
  public float zSpacing;
  public bool useClipping = true;
  public bool immutableTriangles;
  public bool pmaVertexColors = true;
  public bool clearStateOnDisable;
  public bool tintBlack;
  public bool singleSubmesh;
  [FormerlySerializedAs("calculateNormals")]
  public bool addNormals;
  public bool calculateTangents;
  public SpriteMaskInteraction maskInteraction;
  public SkeletonRenderer.SpriteMaskInteractionMaterials maskMaterials = new SkeletonRenderer.SpriteMaskInteractionMaterials();
  public static readonly int STENCIL_COMP_PARAM_ID = Shader.PropertyToID("_StencilComp");
  public const CompareFunction STENCIL_COMP_MASKINTERACTION_NONE = CompareFunction.Always;
  public const CompareFunction STENCIL_COMP_MASKINTERACTION_VISIBLE_INSIDE = CompareFunction.LessEqual;
  public const CompareFunction STENCIL_COMP_MASKINTERACTION_VISIBLE_OUTSIDE = CompareFunction.Greater;
  public bool disableRenderingOnOverride = true;
  [NonSerialized]
  private readonly Dictionary<Material, Material> customMaterialOverride = new Dictionary<Material, Material>();
  [NonSerialized]
  private readonly Dictionary<Spine.Slot, Material> customSlotMaterials = new Dictionary<Spine.Slot, Material>();
  [NonSerialized]
  private readonly SkeletonRendererInstruction currentInstructions = new SkeletonRendererInstruction();
  private readonly MeshGenerator meshGenerator = new MeshGenerator();
  [NonSerialized]
  private readonly MeshRendererBuffers rendererBuffers = new MeshRendererBuffers();
  private MeshRenderer meshRenderer;
  private MeshFilter meshFilter;
  [NonSerialized]
  public bool valid;
  [NonSerialized]
  public Skeleton skeleton;

  private event SkeletonRenderer.InstructionDelegate generateMeshOverride;

  public event SkeletonRenderer.InstructionDelegate GenerateMeshOverride
  {
    add
    {
      this.generateMeshOverride += value;
      if (!this.disableRenderingOnOverride || this.generateMeshOverride == null)
        return;
      this.Initialize(false);
      this.meshRenderer.enabled = false;
    }
    remove
    {
      this.generateMeshOverride -= value;
      if (!this.disableRenderingOnOverride || this.generateMeshOverride != null)
        return;
      this.Initialize(false);
      this.meshRenderer.enabled = true;
    }
  }

  public event MeshGeneratorDelegate OnPostProcessVertices;

  public Dictionary<Material, Material> CustomMaterialOverride => this.customMaterialOverride;

  public Dictionary<Spine.Slot, Material> CustomSlotMaterials => this.customSlotMaterials;

  public Skeleton Skeleton
  {
    get
    {
      this.Initialize(false);
      return this.skeleton;
    }
  }

  public event SkeletonRenderer.SkeletonRendererDelegate OnRebuild;

  public SkeletonDataAsset SkeletonDataAsset => this.skeletonDataAsset;

  public static T NewSpineGameObject<T>(SkeletonDataAsset skeletonDataAsset) where T : SkeletonRenderer
  {
    return SkeletonRenderer.AddSpineComponent<T>(new GameObject("New Spine GameObject"), skeletonDataAsset);
  }

  public static T AddSpineComponent<T>(GameObject gameObject, SkeletonDataAsset skeletonDataAsset) where T : SkeletonRenderer
  {
    T obj = gameObject.AddComponent<T>();
    if ((UnityEngine.Object) skeletonDataAsset != (UnityEngine.Object) null)
    {
      obj.skeletonDataAsset = skeletonDataAsset;
      obj.Initialize(false);
    }
    return obj;
  }

  public void SetMeshSettings(MeshGenerator.Settings settings)
  {
    this.calculateTangents = settings.calculateTangents;
    this.immutableTriangles = settings.immutableTriangles;
    this.pmaVertexColors = settings.pmaVertexColors;
    this.tintBlack = settings.tintBlack;
    this.useClipping = settings.useClipping;
    this.zSpacing = settings.zSpacing;
    this.meshGenerator.settings = settings;
  }

  public virtual void Awake() => this.Initialize(false);

  private void OnDisable()
  {
    if (!this.clearStateOnDisable || !this.valid)
      return;
    this.ClearState();
  }

  private void OnDestroy()
  {
    this.rendererBuffers.Dispose();
    this.valid = false;
  }

  public virtual void ClearState()
  {
    MeshFilter component = this.GetComponent<MeshFilter>();
    if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      component.sharedMesh = (Mesh) null;
    this.currentInstructions.Clear();
    if (this.skeleton == null)
      return;
    this.skeleton.SetToSetupPose();
  }

  public void EnsureMeshGeneratorCapacity(int minimumVertexCount)
  {
    this.meshGenerator.EnsureVertexCapacity(minimumVertexCount);
  }

  public virtual void Initialize(bool overwrite)
  {
    if (this.valid && !overwrite)
      return;
    if ((UnityEngine.Object) this.meshFilter != (UnityEngine.Object) null)
      this.meshFilter.sharedMesh = (Mesh) null;
    this.meshRenderer = this.GetComponent<MeshRenderer>();
    if ((UnityEngine.Object) this.meshRenderer != (UnityEngine.Object) null && this.meshRenderer.enabled)
      this.meshRenderer.sharedMaterial = (Material) null;
    this.currentInstructions.Clear();
    this.rendererBuffers.Clear();
    this.meshGenerator.Begin();
    this.skeleton = (Skeleton) null;
    this.valid = false;
    if ((UnityEngine.Object) this.skeletonDataAsset == (UnityEngine.Object) null)
      return;
    SkeletonData skeletonData = this.skeletonDataAsset.GetSkeletonData(false);
    if (skeletonData == null)
      return;
    this.valid = true;
    this.meshFilter = this.GetComponent<MeshFilter>();
    this.meshRenderer = this.GetComponent<MeshRenderer>();
    this.rendererBuffers.Initialize();
    this.skeleton = new Skeleton(skeletonData)
    {
      scaleX = this.initialFlipX ? -1f : 1f,
      scaleY = this.initialFlipY ? -1f : 1f
    };
    if (!string.IsNullOrEmpty(this.initialSkinName) && !string.Equals(this.initialSkinName, "default", StringComparison.Ordinal))
      this.skeleton.SetSkin(this.initialSkinName);
    this.separatorSlots.Clear();
    for (int index = 0; index < this.separatorSlotNames.Length; ++index)
      this.separatorSlots.Add(this.skeleton.FindSlot(this.separatorSlotNames[index]));
    this.LateUpdate();
    if (this.OnRebuild == null)
      return;
    this.OnRebuild(this);
  }

  public virtual void LateUpdate()
  {
    if (!this.valid)
      return;
    bool generateMeshOverride = this.generateMeshOverride != null;
    if (!this.meshRenderer.enabled && !generateMeshOverride)
      return;
    SkeletonRendererInstruction currentInstructions = this.currentInstructions;
    ExposedList<SubmeshInstruction> submeshInstructions = currentInstructions.submeshInstructions;
    MeshRendererBuffers.SmartMesh nextMesh = this.rendererBuffers.GetNextMesh();
    bool updateTriangles;
    if (this.singleSubmesh)
    {
      MeshGenerator.GenerateSingleSubmeshInstruction(currentInstructions, this.skeleton, this.skeletonDataAsset.atlasAssets[0].PrimaryMaterial);
      if (this.customMaterialOverride.Count > 0)
        MeshGenerator.TryReplaceMaterials(submeshInstructions, this.customMaterialOverride);
      this.meshGenerator.settings = new MeshGenerator.Settings()
      {
        pmaVertexColors = this.pmaVertexColors,
        zSpacing = this.zSpacing,
        useClipping = this.useClipping,
        tintBlack = this.tintBlack,
        calculateTangents = this.calculateTangents,
        addNormals = this.addNormals
      };
      this.meshGenerator.Begin();
      updateTriangles = SkeletonRendererInstruction.GeometryNotEqual(currentInstructions, nextMesh.instructionUsed);
      if (currentInstructions.hasActiveClipping)
        this.meshGenerator.AddSubmesh(submeshInstructions.Items[0], updateTriangles);
      else
        this.meshGenerator.BuildMeshWithArrays(currentInstructions, updateTriangles);
    }
    else
    {
      MeshGenerator.GenerateSkeletonRendererInstruction(currentInstructions, this.skeleton, this.customSlotMaterials, this.separatorSlots, generateMeshOverride, this.immutableTriangles);
      if (this.customMaterialOverride.Count > 0)
        MeshGenerator.TryReplaceMaterials(submeshInstructions, this.customMaterialOverride);
      if (generateMeshOverride)
      {
        this.generateMeshOverride(currentInstructions);
        if (this.disableRenderingOnOverride)
          return;
      }
      updateTriangles = SkeletonRendererInstruction.GeometryNotEqual(currentInstructions, nextMesh.instructionUsed);
      this.meshGenerator.settings = new MeshGenerator.Settings()
      {
        pmaVertexColors = this.pmaVertexColors,
        zSpacing = this.zSpacing,
        useClipping = this.useClipping,
        tintBlack = this.tintBlack,
        calculateTangents = this.calculateTangents,
        addNormals = this.addNormals
      };
      this.meshGenerator.Begin();
      if (currentInstructions.hasActiveClipping)
        this.meshGenerator.BuildMesh(currentInstructions, updateTriangles);
      else
        this.meshGenerator.BuildMeshWithArrays(currentInstructions, updateTriangles);
    }
    if (this.OnPostProcessVertices != null)
      this.OnPostProcessVertices(this.meshGenerator.Buffers);
    Mesh mesh = nextMesh.mesh;
    this.meshGenerator.FillVertexData(mesh);
    this.rendererBuffers.UpdateSharedMaterials(submeshInstructions);
    if (updateTriangles)
    {
      this.meshGenerator.FillTriangles(mesh);
      this.meshRenderer.sharedMaterials = this.rendererBuffers.GetUpdatedSharedMaterialsArray();
    }
    else if (this.rendererBuffers.MaterialsChangedInLastUpdate())
      this.meshRenderer.sharedMaterials = this.rendererBuffers.GetUpdatedSharedMaterialsArray();
    this.meshGenerator.FillLateVertexData(mesh);
    this.meshFilter.sharedMesh = mesh;
    nextMesh.instructionUsed.Set(currentInstructions);
    if (!((UnityEngine.Object) this.meshRenderer != (UnityEngine.Object) null))
      return;
    this.AssignSpriteMaskMaterials();
  }

  public void FindAndApplySeparatorSlots(
    string startsWith,
    bool clearExistingSeparators = true,
    bool updateStringArray = false)
  {
    if (string.IsNullOrEmpty(startsWith))
      return;
    this.FindAndApplySeparatorSlots((Func<string, bool>) (slotName => slotName.StartsWith(startsWith)), clearExistingSeparators, updateStringArray);
  }

  public void FindAndApplySeparatorSlots(
    Func<string, bool> slotNamePredicate,
    bool clearExistingSeparators = true,
    bool updateStringArray = false)
  {
    if (slotNamePredicate == null || !this.valid)
      return;
    if (clearExistingSeparators)
      this.separatorSlots.Clear();
    foreach (Spine.Slot slot in this.skeleton.slots)
    {
      if (slotNamePredicate(slot.data.name))
        this.separatorSlots.Add(slot);
    }
    if (!updateStringArray)
      return;
    List<string> stringList = new List<string>();
    foreach (Spine.Slot slot in this.skeleton.slots)
    {
      string name = slot.data.name;
      if (slotNamePredicate(name))
        stringList.Add(name);
    }
    if (!clearExistingSeparators)
    {
      foreach (string separatorSlotName in this.separatorSlotNames)
        stringList.Add(separatorSlotName);
    }
    this.separatorSlotNames = stringList.ToArray();
  }

  public void ReapplySeparatorSlotNames()
  {
    if (!this.valid)
      return;
    this.separatorSlots.Clear();
    int index = 0;
    for (int length = this.separatorSlotNames.Length; index < length; ++index)
    {
      Spine.Slot slot = this.skeleton.FindSlot(this.separatorSlotNames[index]);
      if (slot != null)
        this.separatorSlots.Add(slot);
    }
  }

  private void AssignSpriteMaskMaterials()
  {
    if (this.maskMaterials.materialsMaskDisabled.Length != 0 && (UnityEngine.Object) this.maskMaterials.materialsMaskDisabled[0] != (UnityEngine.Object) null && this.maskInteraction == SpriteMaskInteraction.None)
      this.meshRenderer.materials = this.maskMaterials.materialsMaskDisabled;
    else if (this.maskInteraction == SpriteMaskInteraction.VisibleInsideMask)
    {
      if ((this.maskMaterials.materialsInsideMask.Length == 0 || (UnityEngine.Object) this.maskMaterials.materialsInsideMask[0] == (UnityEngine.Object) null) && !this.InitSpriteMaskMaterialsInsideMask())
        return;
      this.meshRenderer.materials = this.maskMaterials.materialsInsideMask;
    }
    else
    {
      if (this.maskInteraction != SpriteMaskInteraction.VisibleOutsideMask || (this.maskMaterials.materialsOutsideMask.Length == 0 || (UnityEngine.Object) this.maskMaterials.materialsOutsideMask[0] == (UnityEngine.Object) null) && !this.InitSpriteMaskMaterialsOutsideMask())
        return;
      this.meshRenderer.materials = this.maskMaterials.materialsOutsideMask;
    }
  }

  private bool InitSpriteMaskMaterialsInsideMask()
  {
    return this.InitSpriteMaskMaterialsForMaskType(CompareFunction.LessEqual, ref this.maskMaterials.materialsInsideMask);
  }

  private bool InitSpriteMaskMaterialsOutsideMask()
  {
    return this.InitSpriteMaskMaterialsForMaskType(CompareFunction.Greater, ref this.maskMaterials.materialsOutsideMask);
  }

  private bool InitSpriteMaskMaterialsForMaskType(
    CompareFunction maskFunction,
    ref Material[] materialsToFill)
  {
    Material[] materialsMaskDisabled = this.maskMaterials.materialsMaskDisabled;
    materialsToFill = new Material[materialsMaskDisabled.Length];
    for (int index = 0; index < materialsMaskDisabled.Length; ++index)
    {
      Material material = new Material(materialsMaskDisabled[index]);
      material.SetFloat(SkeletonRenderer.STENCIL_COMP_PARAM_ID, (float) maskFunction);
      materialsToFill[index] = material;
    }
    return true;
  }

  [Serializable]
  public class SpriteMaskInteractionMaterials
  {
    public Material[] materialsMaskDisabled = new Material[0];
    public Material[] materialsInsideMask = new Material[0];
    public Material[] materialsOutsideMask = new Material[0];
  }

  public delegate void InstructionDelegate(SkeletonRendererInstruction instruction);

  public delegate void SkeletonRendererDelegate(SkeletonRenderer skeletonRenderer);
}
