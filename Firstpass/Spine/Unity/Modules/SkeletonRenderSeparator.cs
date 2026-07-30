// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.SkeletonRenderSeparator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
namespace Spine.Unity.Modules;

[ExecuteAlways]
[HelpURL("http://esotericsoftware.com/spine-unity-skeletonrenderseparator")]
public class SkeletonRenderSeparator : MonoBehaviour
{
  public const int DefaultSortingOrderIncrement = 5;
  [SerializeField]
  protected SkeletonRenderer skeletonRenderer;
  private MeshRenderer mainMeshRenderer;
  public bool copyPropertyBlock = true;
  [Tooltip("Copies MeshRenderer flags into each parts renderer")]
  public bool copyMeshRendererFlags = true;
  public List<SkeletonPartsRenderer> partsRenderers = new List<SkeletonPartsRenderer>();
  private MaterialPropertyBlock copiedBlock;

  public SkeletonRenderer SkeletonRenderer
  {
    get => this.skeletonRenderer;
    set
    {
      if ((Object) this.skeletonRenderer != (Object) null)
        this.skeletonRenderer.GenerateMeshOverride -= new SkeletonRenderer.InstructionDelegate(this.HandleRender);
      this.skeletonRenderer = value;
      if (!((Object) value == (Object) null))
        return;
      this.enabled = false;
    }
  }

  public static SkeletonRenderSeparator AddToSkeletonRenderer(
    SkeletonRenderer skeletonRenderer,
    int sortingLayerID = 0,
    int extraPartsRenderers = 0,
    int sortingOrderIncrement = 5,
    int baseSortingOrder = 0,
    bool addMinimumPartsRenderers = true)
  {
    if ((Object) skeletonRenderer == (Object) null)
    {
      Debug.Log((object) "Tried to add SkeletonRenderSeparator to a null SkeletonRenderer reference.");
      return (SkeletonRenderSeparator) null;
    }
    SkeletonRenderSeparator skeletonRenderer1 = skeletonRenderer.gameObject.AddComponent<SkeletonRenderSeparator>();
    skeletonRenderer1.skeletonRenderer = skeletonRenderer;
    skeletonRenderer.Initialize(false);
    int num = extraPartsRenderers;
    if (addMinimumPartsRenderers)
      num = extraPartsRenderers + skeletonRenderer.separatorSlots.Count + 1;
    Transform transform = skeletonRenderer.transform;
    List<SkeletonPartsRenderer> partsRenderers = skeletonRenderer1.partsRenderers;
    for (int index = 0; index < num; ++index)
    {
      SkeletonPartsRenderer skeletonPartsRenderer = SkeletonPartsRenderer.NewPartsRendererGameObject(transform, index.ToString());
      MeshRenderer meshRenderer = skeletonPartsRenderer.MeshRenderer;
      meshRenderer.sortingLayerID = sortingLayerID;
      meshRenderer.sortingOrder = baseSortingOrder + index * sortingOrderIncrement;
      partsRenderers.Add(skeletonPartsRenderer);
    }
    skeletonRenderer1.OnEnable();
    return skeletonRenderer1;
  }

  public SkeletonPartsRenderer AddPartsRenderer(int sortingOrderIncrement = 5, string name = null)
  {
    int num1 = 0;
    int num2 = 0;
    if (this.partsRenderers.Count > 0)
    {
      MeshRenderer meshRenderer = this.partsRenderers[this.partsRenderers.Count - 1].MeshRenderer;
      num1 = meshRenderer.sortingLayerID;
      num2 = meshRenderer.sortingOrder + sortingOrderIncrement;
    }
    if (string.IsNullOrEmpty(name))
      name = this.partsRenderers.Count.ToString();
    SkeletonPartsRenderer skeletonPartsRenderer = SkeletonPartsRenderer.NewPartsRendererGameObject(this.skeletonRenderer.transform, name);
    this.partsRenderers.Add(skeletonPartsRenderer);
    MeshRenderer meshRenderer1 = skeletonPartsRenderer.MeshRenderer;
    meshRenderer1.sortingLayerID = num1;
    meshRenderer1.sortingOrder = num2;
    return skeletonPartsRenderer;
  }

  public void OnEnable()
  {
    if ((Object) this.skeletonRenderer == (Object) null)
      return;
    if (this.copiedBlock == null)
      this.copiedBlock = new MaterialPropertyBlock();
    this.mainMeshRenderer = this.skeletonRenderer.GetComponent<MeshRenderer>();
    this.skeletonRenderer.GenerateMeshOverride -= new SkeletonRenderer.InstructionDelegate(this.HandleRender);
    this.skeletonRenderer.GenerateMeshOverride += new SkeletonRenderer.InstructionDelegate(this.HandleRender);
    if (!this.copyMeshRendererFlags)
      return;
    LightProbeUsage lightProbeUsage = this.mainMeshRenderer.lightProbeUsage;
    bool receiveShadows = this.mainMeshRenderer.receiveShadows;
    ReflectionProbeUsage reflectionProbeUsage = this.mainMeshRenderer.reflectionProbeUsage;
    ShadowCastingMode shadowCastingMode = this.mainMeshRenderer.shadowCastingMode;
    MotionVectorGenerationMode vectorGenerationMode = this.mainMeshRenderer.motionVectorGenerationMode;
    Transform probeAnchor = this.mainMeshRenderer.probeAnchor;
    for (int index = 0; index < this.partsRenderers.Count; ++index)
    {
      SkeletonPartsRenderer partsRenderer = this.partsRenderers[index];
      if (!((Object) partsRenderer == (Object) null))
      {
        MeshRenderer meshRenderer = partsRenderer.MeshRenderer;
        meshRenderer.lightProbeUsage = lightProbeUsage;
        meshRenderer.receiveShadows = receiveShadows;
        meshRenderer.reflectionProbeUsage = reflectionProbeUsage;
        meshRenderer.shadowCastingMode = shadowCastingMode;
        meshRenderer.motionVectorGenerationMode = vectorGenerationMode;
        meshRenderer.probeAnchor = probeAnchor;
      }
    }
  }

  public void OnDisable()
  {
    if ((Object) this.skeletonRenderer == (Object) null)
      return;
    this.skeletonRenderer.GenerateMeshOverride -= new SkeletonRenderer.InstructionDelegate(this.HandleRender);
    this.skeletonRenderer.LateUpdate();
    foreach (SkeletonPartsRenderer partsRenderer in this.partsRenderers)
      partsRenderer.ClearMesh();
  }

  private void HandleRender(SkeletonRendererInstruction instruction)
  {
    int count = this.partsRenderers.Count;
    if (count <= 0)
      return;
    if (this.copyPropertyBlock)
      this.mainMeshRenderer.GetPropertyBlock(this.copiedBlock);
    MeshGenerator.Settings settings = new MeshGenerator.Settings()
    {
      addNormals = this.skeletonRenderer.addNormals,
      calculateTangents = this.skeletonRenderer.calculateTangents,
      immutableTriangles = false,
      pmaVertexColors = this.skeletonRenderer.pmaVertexColors,
      tintBlack = this.skeletonRenderer.tintBlack,
      useClipping = true,
      zSpacing = this.skeletonRenderer.zSpacing
    };
    ExposedList<SubmeshInstruction> submeshInstructions = instruction.submeshInstructions;
    SubmeshInstruction[] items = submeshInstructions.Items;
    int num = submeshInstructions.Count - 1;
    int index1 = 0;
    SkeletonPartsRenderer partsRenderer = this.partsRenderers[index1];
    int index2 = 0;
    int startSubmesh = 0;
    for (; index2 <= num; ++index2)
    {
      if (items[index2].forceSeparate || index2 == num)
      {
        partsRenderer.MeshGenerator.settings = settings;
        if (this.copyPropertyBlock)
          partsRenderer.SetPropertyBlock(this.copiedBlock);
        partsRenderer.RenderParts(instruction.submeshInstructions, startSubmesh, index2 + 1);
        startSubmesh = index2 + 1;
        ++index1;
        if (index1 < count)
          partsRenderer = this.partsRenderers[index1];
        else
          break;
      }
    }
    for (; index1 < count; ++index1)
      this.partsRenderers[index1].ClearMesh();
  }
}
