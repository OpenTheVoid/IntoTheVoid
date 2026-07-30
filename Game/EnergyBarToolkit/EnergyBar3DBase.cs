// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.EnergyBar3DBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public abstract class EnergyBar3DBase : EnergyBarBase
{
  public const int DepthSpace = 32 /*0x20*/;
  public MadPanel panel;
  public bool premultipliedAlpha;
  public int guiDepth = 1;
  public GameObject anchorObject;
  public Camera anchorCamera;
  public EnergyBar3DBase.TextureMode textureMode;
  public EnergyBarBase.Tex[] texturesBackground = new EnergyBarBase.Tex[0];
  public EnergyBarBase.Tex[] texturesForeground = new EnergyBarBase.Tex[0];
  public MadAtlas atlas;
  public EnergyBar3DBase.AtlasTex[] atlasTexturesBackground = new EnergyBar3DBase.AtlasTex[0];
  public EnergyBar3DBase.AtlasTex[] atlasTexturesForeground = new EnergyBar3DBase.AtlasTex[0];
  public EnergyBar3DBase.LookAtMode lookAtMode;
  public GameObject lookAtObject;
  public MadFont labelFont;
  public float labelScale = 32f;
  public EnergyBar3DBase.Pivot labelPivot = EnergyBar3DBase.Pivot.Center;
  public bool editorSelectable = true;
  [SerializeField]
  private bool underThePanel = true;
  private MadText labelSprite;
  private List<MadSprite> spriteObjectsBg = new List<MadSprite>();
  private List<MadSprite> spriteObjectsFg = new List<MadSprite>();
  private List<GameObject> hiddenObjects = new List<GameObject>();
  [SerializeField]
  private EnergyBar3DBase.Pivot _pivot = EnergyBar3DBase.Pivot.Center;
  private Transform anchorParentCache;
  private MadAnchor anchorCache;
  private Transform container;

  protected bool useAtlas => this.textureMode == EnergyBar3DBase.TextureMode.TextureAtlas;

  public virtual EnergyBar3DBase.Pivot pivot
  {
    get => this._pivot;
    set => this._pivot = value;
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.EnableAllHidden();
  }

  protected override void Start()
  {
    base.Start();
    this.ReconnectPanelIfNeeded(true);
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    this.DisableAllHidden();
  }

  protected virtual void OnDestroy() => this.DestroyAllHidden(true);

  protected override void Update()
  {
    base.Update();
    this.ReconnectPanelIfNeeded(false);
    this.UpdatePanelInfo();
    this.UpdateContainer();
    this.UpdateLabel();
    this.UpdateAnchor();
    this.UpdateColors();
    this.UpdatePivot();
    this.UpdateLookAt();
  }

  protected void UpdateContainer()
  {
    if (!((UnityEngine.Object) this.container != (UnityEngine.Object) null))
      return;
    this.ApplyTransform((Component) this.container);
  }

  private void UpdateLabel()
  {
    if ((UnityEngine.Object) this.labelSprite == (UnityEngine.Object) null)
      return;
    this.labelSprite.scale = this.labelScale;
    this.labelSprite.pivotPoint = EnergyBar3DBase.Translate(this.labelPivot);
    this.labelSprite.transform.localPosition = (Vector3) this.LabelPositionPixels;
    this.labelSprite.text = this.LabelFormatResolve(this.labelFormat);
    this.labelSprite.tint = this.ComputeColor(this.labelColor);
  }

  private void UpdateAnchor()
  {
    if ((UnityEngine.Object) this.transform.parent != (UnityEngine.Object) this.anchorParentCache)
    {
      this.anchorParentCache = this.transform.parent;
      this.anchorCache = !((UnityEngine.Object) this.anchorParentCache != (UnityEngine.Object) null) ? (MadAnchor) null : this.anchorParentCache.GetComponent<MadAnchor>();
    }
    if ((UnityEngine.Object) this.anchorCache != (UnityEngine.Object) null)
    {
      this.anchorObject = this.anchorCache.anchorObject;
      this.anchorCamera = this.anchorCache.anchorCamera;
    }
    else
    {
      this.anchorObject = (GameObject) null;
      this.anchorCamera = (Camera) null;
    }
  }

  private void UpdateColors()
  {
    if (this.textureMode == EnergyBar3DBase.TextureMode.Textures)
    {
      this.UpdateTextureColors(this.spriteObjectsBg, (EnergyBarBase.AbstractTex[]) this.texturesBackground);
      this.UpdateTextureColors(this.spriteObjectsFg, (EnergyBarBase.AbstractTex[]) this.texturesForeground);
    }
    else
    {
      this.UpdateTextureColors(this.spriteObjectsBg, (EnergyBarBase.AbstractTex[]) this.atlasTexturesBackground);
      this.UpdateTextureColors(this.spriteObjectsFg, (EnergyBarBase.AbstractTex[]) this.atlasTexturesForeground);
    }
  }

  private void UpdateTextureColors(List<MadSprite> sprites, EnergyBarBase.AbstractTex[] textures)
  {
    if (sprites.Count != textures.Length)
      return;
    for (int index = 0; index < sprites.Count; ++index)
    {
      MadSprite sprite = sprites[index];
      EnergyBarBase.AbstractTex texture = textures[index];
      if (!((UnityEngine.Object) sprite == (UnityEngine.Object) null))
      {
        sprite.visible = this.IsVisible();
        sprite.tint = this.ComputeColor(texture.color);
      }
    }
  }

  private void UpdatePivot()
  {
    MadSprite.PivotPoint pivotPoint = EnergyBar3DBase.Translate(this.pivot);
    for (int index = 0; index < this.spriteObjectsBg.Count; ++index)
    {
      MadSprite madSprite = this.spriteObjectsBg[index];
      if ((UnityEngine.Object) madSprite != (UnityEngine.Object) null)
        madSprite.pivotPoint = pivotPoint;
    }
    for (int index = 0; index < this.spriteObjectsFg.Count; ++index)
    {
      MadSprite madSprite = this.spriteObjectsFg[index];
      if ((UnityEngine.Object) madSprite != (UnityEngine.Object) null)
        madSprite.pivotPoint = pivotPoint;
    }
  }

  private void UpdateLookAt()
  {
    Transform transform;
    switch (this.lookAtMode)
    {
      case EnergyBar3DBase.LookAtMode.Disabled:
        return;
      case EnergyBar3DBase.LookAtMode.CustomObject:
        if (!((UnityEngine.Object) this.lookAtObject != (UnityEngine.Object) null))
          return;
        transform = this.lookAtObject.transform;
        break;
      case EnergyBar3DBase.LookAtMode.MainCamera:
        Camera main = Camera.main;
        if ((UnityEngine.Object) main != (UnityEngine.Object) null)
        {
          transform = main.transform;
          break;
        }
        Debug.LogWarning((object) "Cannot find camera tagged as MainCamera. Plase make sure that there is one.", (UnityEngine.Object) this);
        return;
      default:
        Debug.LogError((object) ("Unknown option: " + this.lookAtMode.ToString()));
        return;
    }
    this.transform.LookAt(this.transform.position + (this.transform.position - transform.position));
  }

  private void ReconnectPanelIfNeeded(bool firstTime)
  {
    if (!((UnityEngine.Object) this.panel == (UnityEngine.Object) null))
      return;
    this.panel = MadPanel.FirstOrNull(this.transform);
    if ((UnityEngine.Object) this.panel == (UnityEngine.Object) null & firstTime)
    {
      Debug.LogError((object) "You have to initialize scene first! Please execute Tools -> Energy Bar Toolkit -> Initialize");
    }
    else
    {
      bool flag = (UnityEngine.Object) MadTransform.FindParent<MadPanel>(this.transform) == (UnityEngine.Object) this.panel;
      if (flag && !this.underThePanel)
        this.transform.localScale /= this.panel.transform.lossyScale.x;
      else if (!flag && this.underThePanel)
        this.transform.localScale *= this.panel.transform.lossyScale.x;
      this.underThePanel = flag;
    }
  }

  private void UpdatePanelInfo()
  {
    if (!((UnityEngine.Object) this.panel != (UnityEngine.Object) null) || !Application.isEditor || Application.isPlaying)
      return;
    this.underThePanel = (UnityEngine.Object) MadTransform.FindParent<MadPanel>(this.transform) == (UnityEngine.Object) this.panel;
  }

  private void EnableAllHidden()
  {
    for (int index = 0; index < this.hiddenObjects.Count; ++index)
      this.hiddenObjects[index].SetActive(true);
    if (!((UnityEngine.Object) this.container != (UnityEngine.Object) null))
      return;
    this.container.gameObject.SetActive(true);
  }

  private void DisableAllHidden()
  {
    for (int index = 0; index < this.hiddenObjects.Count; ++index)
      this.hiddenObjects[index].SetActive(false);
    if (!((UnityEngine.Object) this.container != (UnityEngine.Object) null))
      return;
    this.container.gameObject.SetActive(false);
  }

  private void DestroyAllHidden(bool forceImmediate = false)
  {
    for (int index = 0; index < this.hiddenObjects.Count; ++index)
      this.DestroyHidden(this.hiddenObjects[index], forceImmediate);
    this.hiddenObjects.Clear();
    if (!((UnityEngine.Object) this.container != (UnityEngine.Object) null))
      return;
    this.DestroyHidden(this.container.gameObject, forceImmediate);
    this.container = (Transform) null;
  }

  protected virtual void Rebuild()
  {
    this.spriteObjectsBg.Clear();
    this.spriteObjectsFg.Clear();
    this.DestroyAllHidden();
    List<MadSprite> children = MadTransform.FindChildren<MadSprite>(this.transform, (MadTransform.Predicate<MadSprite>) (s => (s.hideFlags | HideFlags.HideInHierarchy) != 0), 0);
    if (children.Count <= 0)
      return;
    Debug.Log((object) $"There were {children.Count.ToString()} hidden unmanaged sprites under this bar. I will remove them.");
    for (int index = 0; index < children.Count; ++index)
      MadGameObjectDestroy.SafeDestroy((UnityEngine.Object) children[index].gameObject);
  }

  protected int BuildBackgroundTextures(int depth)
  {
    return this.useAtlas ? this.BuildTextures<EnergyBar3DBase.AtlasTex>(this.atlasTexturesBackground, "bg_", depth, ref this.spriteObjectsBg) : this.BuildTextures<EnergyBarBase.Tex>(this.texturesBackground, "bg_", depth, ref this.spriteObjectsBg);
  }

  protected int BuildForegroundTextures(int depth)
  {
    return this.useAtlas ? this.BuildTextures<EnergyBar3DBase.AtlasTex>(this.atlasTexturesForeground, "fg_", depth, ref this.spriteObjectsFg) : this.BuildTextures<EnergyBarBase.Tex>(this.texturesForeground, "fg_", depth, ref this.spriteObjectsFg);
  }

  private int BuildTextures<T>(
    T[] textures,
    string prefix,
    int startDepth,
    ref List<MadSprite> sprites)
  {
    int num = 0;
    foreach (T texture in textures)
    {
      EnergyBarBase.Tex tex = (object) texture as EnergyBarBase.Tex;
      EnergyBar3DBase.AtlasTex atlasTex = (object) texture as EnergyBar3DBase.AtlasTex;
      if ((tex == null || tex.Valid) && (atlasTex == null || atlasTex.Valid))
      {
        MadSprite hidden = this.CreateHidden<MadSprite>($"_{prefix}{num + 1:D2}");
        hidden.guiDepth = startDepth + num;
        if (tex != null)
        {
          hidden.texture = tex.texture;
        }
        else
        {
          hidden.inputType = MadSprite.InputType.TextureAtlas;
          hidden.textureAtlas = this.atlas;
          hidden.textureAtlasSpriteGUID = atlasTex.spriteGUID;
        }
        hidden.tint = tex != null ? tex.color : atlasTex.color;
        hidden.gameObject.AddComponent<ColorBind>().tex = tex;
        sprites.Add(hidden);
        ++num;
      }
    }
    return startDepth + num;
  }

  protected int RebuildLabel(int depth)
  {
    if (this.labelEnabled && (UnityEngine.Object) this.labelFont != (UnityEngine.Object) null)
    {
      this.labelSprite = this.CreateHidden<MadText>("_label");
      this.labelSprite.font = this.labelFont;
      this.labelSprite.guiDepth = depth++;
    }
    this.UpdateLabel();
    return depth;
  }

  public Rect AnyBackgroundOrForegroundSpriteSize()
  {
    MadSprite madSprite = (MadSprite) null;
    if (this.spriteObjectsBg.Count > 0)
      madSprite = this.spriteObjectsBg[0];
    if ((UnityEngine.Object) madSprite == (UnityEngine.Object) null && this.spriteObjectsFg.Count > 0)
      madSprite = this.spriteObjectsFg[0];
    if ((UnityEngine.Object) madSprite != (UnityEngine.Object) null)
      return madSprite.GetTransformedBounds();
    Texture2D texture2D = (Texture2D) null;
    if (this.texturesBackground.Length != 0)
      texture2D = this.texturesBackground[0].texture;
    if ((UnityEngine.Object) texture2D == (UnityEngine.Object) null && this.texturesForeground.Length != 0)
      texture2D = this.texturesForeground[0].texture;
    if (!((UnityEngine.Object) texture2D != (UnityEngine.Object) null))
      return new Rect();
    Vector2 vector2 = EnergyBar3DBase.PivotOffset(this.pivot);
    float width = (float) texture2D.width;
    float height = (float) texture2D.height;
    return new Rect(vector2.x * width, (1f - vector2.y) * height, width, height);
  }

  protected void ApplyTransform(Component c)
  {
    if (!((UnityEngine.Object) c != (UnityEngine.Object) null))
      return;
    this.ApplyTransform(c.gameObject);
  }

  protected void ApplyTransform(GameObject go)
  {
    if (!((UnityEngine.Object) go != (UnityEngine.Object) null))
      return;
    go.transform.SetPositionAndRotation(this.transform.position, this.transform.rotation);
    go.transform.localScale = this.transform.lossyScale;
  }

  protected void DestroyHidden(GameObject go, bool forceImmediate)
  {
    if (forceImmediate)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) go);
    else
      MadGameObjectDestroy.SafeDestroy((UnityEngine.Object) go);
  }

  protected T CreateHidden<T>(string name, Transform parent = null) where T : Component
  {
    if ((UnityEngine.Object) this.container == (UnityEngine.Object) null)
    {
      this.container = new GameObject("_container").transform;
      this.container.gameObject.hideFlags = HideFlags.HideAndDontSave;
    }
    if ((UnityEngine.Object) parent == (UnityEngine.Object) null)
      parent = this.container;
    T child = MadTransform.CreateChild<T>(parent, name, true);
    if ((object) child is MadSprite)
    {
      MadSprite madSprite = (object) child as MadSprite;
      madSprite.panel = this.panel;
      if (child.GetType() == typeof (MadSprite))
        madSprite.hasPremultipliedAlpha = this.premultipliedAlpha;
    }
    MadGameObject.SetActive(child.gameObject, true);
    child.gameObject.hideFlags = HideFlags.HideAndDontSave;
    this.hiddenObjects.Insert(0, child.gameObject);
    return child;
  }

  protected override bool IsVisible()
  {
    if (!base.IsVisible())
      return false;
    if (!((UnityEngine.Object) this.anchorObject != (UnityEngine.Object) null))
      return true;
    Camera camera;
    if ((UnityEngine.Object) this.anchorCamera != (UnityEngine.Object) null)
    {
      camera = this.anchorCamera;
    }
    else
    {
      camera = Camera.main;
      if ((UnityEngine.Object) camera == (UnityEngine.Object) null)
        return true;
    }
    return (double) Vector3.Dot(this.anchorObject.transform.position - camera.transform.position, camera.transform.forward) >= 0.0;
  }

  protected bool TextureValid(Texture2D tex, string atlasTex)
  {
    return this.useAtlas ? this.AtlasTextureValid(atlasTex) : (UnityEngine.Object) tex != (UnityEngine.Object) null;
  }

  protected void SetTexture(MadSprite sprite, Texture2D tex, string atlasTex)
  {
    if (this.useAtlas)
    {
      sprite.inputType = MadSprite.InputType.TextureAtlas;
      sprite.textureAtlas = this.atlas;
      sprite.textureAtlasSpriteGUID = atlasTex;
      sprite.texture = (Texture2D) null;
    }
    else
    {
      sprite.inputType = MadSprite.InputType.SingleTexture;
      sprite.textureAtlas = (MadAtlas) null;
      sprite.lastTextureAtlasSpriteGUID = (string) null;
      sprite.texture = tex;
    }
  }

  protected bool AtlasTextureValid(string guid)
  {
    return !((UnityEngine.Object) this.atlas == (UnityEngine.Object) null) && this.atlas.GetItem(guid) != null;
  }

  protected static MadSprite.PivotPoint Translate(EnergyBar3DBase.Pivot pivot)
  {
    switch (pivot)
    {
      case EnergyBar3DBase.Pivot.Left:
        return MadSprite.PivotPoint.Left;
      case EnergyBar3DBase.Pivot.Top:
        return MadSprite.PivotPoint.Top;
      case EnergyBar3DBase.Pivot.Right:
        return MadSprite.PivotPoint.Right;
      case EnergyBar3DBase.Pivot.Bottom:
        return MadSprite.PivotPoint.Bottom;
      case EnergyBar3DBase.Pivot.TopLeft:
        return MadSprite.PivotPoint.TopLeft;
      case EnergyBar3DBase.Pivot.TopRight:
        return MadSprite.PivotPoint.TopRight;
      case EnergyBar3DBase.Pivot.BottomRight:
        return MadSprite.PivotPoint.BottomRight;
      case EnergyBar3DBase.Pivot.BottomLeft:
        return MadSprite.PivotPoint.BottomLeft;
      case EnergyBar3DBase.Pivot.Center:
        return MadSprite.PivotPoint.Center;
      default:
        Debug.Log((object) ("Unknown pivot point: " + pivot.ToString()));
        return MadSprite.PivotPoint.Center;
    }
  }

  protected static Vector2 PivotOffset(EnergyBar3DBase.Pivot pivot)
  {
    switch (pivot)
    {
      case EnergyBar3DBase.Pivot.Left:
        return new Vector2(0.0f, -0.5f);
      case EnergyBar3DBase.Pivot.Top:
        return new Vector2(-0.5f, -1f);
      case EnergyBar3DBase.Pivot.Right:
        return new Vector2(-1f, -0.5f);
      case EnergyBar3DBase.Pivot.Bottom:
        return new Vector2(-0.5f, 0.0f);
      case EnergyBar3DBase.Pivot.TopLeft:
        return new Vector2(0.0f, -1f);
      case EnergyBar3DBase.Pivot.TopRight:
        return new Vector2(-1f, -1f);
      case EnergyBar3DBase.Pivot.BottomRight:
        return new Vector2(-1f, 0.0f);
      case EnergyBar3DBase.Pivot.BottomLeft:
        return new Vector2(0.0f, 0.0f);
      case EnergyBar3DBase.Pivot.Center:
        return new Vector2(-0.5f, -0.5f);
      default:
        Debug.Log((object) ("Unknown pivot point: " + pivot.ToString()));
        return Vector2.zero;
    }
  }

  public new enum Pivot
  {
    Left,
    Top,
    Right,
    Bottom,
    TopLeft,
    TopRight,
    BottomRight,
    BottomLeft,
    Center,
  }

  public enum BarType
  {
    Filled,
    Repeated,
    Sequence,
    Transform,
  }

  public enum TextureMode
  {
    Textures,
    TextureAtlas,
  }

  public enum LookAtMode
  {
    Disabled,
    CustomObject,
    MainCamera,
  }

  [Serializable]
  public class AtlasTex : EnergyBarBase.AbstractTex
  {
    public string spriteGUID = "";

    public bool Valid => !string.IsNullOrEmpty(this.spriteGUID);

    public override int GetHashCode()
    {
      return MadHashCode.Add(MadHashCode.Add(37, (object) this.spriteGUID), (Vector4) this.color);
    }
  }
}
