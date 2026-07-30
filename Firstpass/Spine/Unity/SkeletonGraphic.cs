// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SkeletonGraphic
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Spine.Unity;

[ExecuteAlways]
[RequireComponent(typeof (CanvasRenderer), typeof (RectTransform))]
[DisallowMultipleComponent]
[AddComponentMenu("Spine/SkeletonGraphic (Unity UI Canvas)")]
public class SkeletonGraphic : 
  MaskableGraphic,
  ISkeletonComponent,
  IAnimationStateComponent,
  ISkeletonAnimation,
  IHasSkeletonDataAsset
{
  public SkeletonDataAsset skeletonDataAsset;
  [SpineSkin("", "skeletonDataAsset", true, false, true)]
  public string initialSkinName;
  public bool initialFlipX;
  public bool initialFlipY;
  [SpineAnimation("", "skeletonDataAsset", true, false)]
  public string startingAnimation;
  public bool startingLoop;
  public float timeScale = 1f;
  public bool freeze;
  public bool unscaledTime;
  private Texture overrideTexture;
  protected Skeleton skeleton;
  protected Spine.AnimationState state;
  [SerializeField]
  protected MeshGenerator meshGenerator = new MeshGenerator();
  private DoubleBuffered<MeshRendererBuffers.SmartMesh> meshBuffers;
  private SkeletonRendererInstruction currentInstructions = new SkeletonRendererInstruction();

  public SkeletonDataAsset SkeletonDataAsset => this.skeletonDataAsset;

  public static SkeletonGraphic NewSkeletonGraphicGameObject(
    SkeletonDataAsset skeletonDataAsset,
    Transform parent,
    Material material)
  {
    SkeletonGraphic skeletonGraphic = SkeletonGraphic.AddSkeletonGraphicComponent(new GameObject("New Spine GameObject"), skeletonDataAsset, material);
    if ((Object) parent != (Object) null)
      skeletonGraphic.transform.SetParent(parent, false);
    return skeletonGraphic;
  }

  public static SkeletonGraphic AddSkeletonGraphicComponent(
    GameObject gameObject,
    SkeletonDataAsset skeletonDataAsset,
    Material material)
  {
    SkeletonGraphic skeletonGraphic = gameObject.AddComponent<SkeletonGraphic>();
    if ((Object) skeletonDataAsset != (Object) null)
    {
      skeletonGraphic.material = material;
      skeletonGraphic.skeletonDataAsset = skeletonDataAsset;
      skeletonGraphic.Initialize(false);
    }
    return skeletonGraphic;
  }

  public Texture OverrideTexture
  {
    get => this.overrideTexture;
    set
    {
      this.overrideTexture = value;
      this.canvasRenderer.SetTexture(this.mainTexture);
    }
  }

  public override Texture mainTexture
  {
    get
    {
      if ((Object) this.overrideTexture != (Object) null)
        return this.overrideTexture;
      return !((Object) this.skeletonDataAsset == (Object) null) ? this.skeletonDataAsset.atlasAssets[0].PrimaryMaterial.mainTexture : (Texture) null;
    }
  }

  protected override void Awake()
  {
    base.Awake();
    if (this.IsValid)
      return;
    this.Initialize(false);
    this.Rebuild(CanvasUpdate.PreRender);
  }

  public override void Rebuild(CanvasUpdate update)
  {
    base.Rebuild(update);
    if (this.canvasRenderer.cull || update != CanvasUpdate.PreRender)
      return;
    this.UpdateMesh();
  }

  public virtual void Update()
  {
    if (this.freeze)
      return;
    this.Update(this.unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
  }

  public virtual void Update(float deltaTime)
  {
    if (!this.IsValid)
      return;
    deltaTime *= this.timeScale;
    this.skeleton.Update(deltaTime);
    this.state.Update(deltaTime);
    this.state.Apply(this.skeleton);
    if (this.UpdateLocal != null)
      this.UpdateLocal((ISkeletonAnimation) this);
    this.skeleton.UpdateWorldTransform();
    if (this.UpdateWorld != null)
    {
      this.UpdateWorld((ISkeletonAnimation) this);
      this.skeleton.UpdateWorldTransform();
    }
    if (this.UpdateComplete == null)
      return;
    this.UpdateComplete((ISkeletonAnimation) this);
  }

  public void LateUpdate()
  {
    if (this.freeze)
      return;
    this.UpdateMesh();
  }

  public Skeleton Skeleton
  {
    get => this.skeleton;
    internal set => this.skeleton = value;
  }

  public SkeletonData SkeletonData
  {
    get => this.skeleton != null ? this.skeleton.data : (SkeletonData) null;
  }

  public bool IsValid => this.skeleton != null;

  public Spine.AnimationState AnimationState => this.state;

  public MeshGenerator MeshGenerator => this.meshGenerator;

  public Mesh GetLastMesh() => this.meshBuffers.GetCurrent().mesh;

  public event UpdateBonesDelegate UpdateLocal;

  public event UpdateBonesDelegate UpdateWorld;

  public event UpdateBonesDelegate UpdateComplete;

  public event MeshGeneratorDelegate OnPostProcessVertices;

  public void Clear()
  {
    this.skeleton = (Skeleton) null;
    this.canvasRenderer.Clear();
  }

  public void Initialize(bool overwrite)
  {
    if (this.IsValid && !overwrite || (Object) this.skeletonDataAsset == (Object) null)
      return;
    SkeletonData skeletonData = this.skeletonDataAsset.GetSkeletonData(false);
    if (skeletonData == null || this.skeletonDataAsset.atlasAssets.Length == 0 || this.skeletonDataAsset.atlasAssets[0].MaterialCount <= 0)
      return;
    this.state = new Spine.AnimationState(this.skeletonDataAsset.GetAnimationStateData());
    if (this.state == null)
    {
      this.Clear();
    }
    else
    {
      this.skeleton = new Skeleton(skeletonData)
      {
        scaleX = this.initialFlipX ? -1f : 1f,
        scaleY = this.initialFlipY ? -1f : 1f
      };
      this.meshBuffers = new DoubleBuffered<MeshRendererBuffers.SmartMesh>();
      this.canvasRenderer.SetTexture(this.mainTexture);
      if (!string.IsNullOrEmpty(this.initialSkinName))
        this.skeleton.SetSkin(this.initialSkinName);
      if (string.IsNullOrEmpty(this.startingAnimation))
        return;
      Spine.Animation animation = this.skeletonDataAsset.GetSkeletonData(false).FindAnimation(this.startingAnimation);
      if (animation != null)
      {
        animation.PoseSkeleton(this.skeleton, 0.0f);
        this.skeleton.UpdateWorldTransform();
        this.state.SetAnimation(0, animation, this.startingLoop);
      }
      else
        this.startingAnimation = string.Empty;
    }
  }

  public void UpdateMesh()
  {
    if (!this.IsValid)
      return;
    this.skeleton.SetColor(this.color);
    MeshRendererBuffers.SmartMesh next = this.meshBuffers.GetNext();
    SkeletonRendererInstruction currentInstructions = this.currentInstructions;
    MeshGenerator.GenerateSingleSubmeshInstruction(currentInstructions, this.skeleton, this.material);
    bool updateTriangles = SkeletonRendererInstruction.GeometryNotEqual(currentInstructions, next.instructionUsed);
    this.meshGenerator.Begin();
    if (currentInstructions.hasActiveClipping)
      this.meshGenerator.AddSubmesh(currentInstructions.submeshInstructions.Items[0], updateTriangles);
    else
      this.meshGenerator.BuildMeshWithArrays(currentInstructions, updateTriangles);
    if ((Object) this.canvas != (Object) null)
      this.meshGenerator.ScaleVertexData(this.canvas.referencePixelsPerUnit);
    if (this.OnPostProcessVertices != null)
      this.OnPostProcessVertices(this.meshGenerator.Buffers);
    Mesh mesh = next.mesh;
    this.meshGenerator.FillVertexData(mesh);
    if (updateTriangles)
      this.meshGenerator.FillTrianglesSingle(mesh);
    this.meshGenerator.FillLateVertexData(mesh);
    this.canvasRenderer.SetMesh(mesh);
    next.instructionUsed.Set(currentInstructions);
  }
}
