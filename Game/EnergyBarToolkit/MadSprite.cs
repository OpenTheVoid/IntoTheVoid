// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadSprite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
public class MadSprite : MadNode
{
  public MadPanel panel;
  private MadPanel cachedPanel;
  public bool visible = true;
  public bool editorSelectable = true;
  public MadSprite.PivotPoint pivotPoint = MadSprite.PivotPoint.Center;
  public Vector2 customPivotPoint = new Vector2(0.0f, 0.0f);
  public Color tint = Color.white;
  public MadSprite.InputType inputType;
  public Texture2D texture;
  public Texture2D lastTexture;
  public MadAtlas textureAtlas;
  public string textureAtlasSpriteGUID;
  public string lastTextureAtlasSpriteGUID;
  public Vector2 textureOffset;
  public Vector2 textureRepeat = new Vector2(1f, 1f);
  public bool hasPremultipliedAlpha;
  public int guiDepth;
  public MadSprite.EventFlags eventFlags = MadSprite.EventFlags.All;
  protected float left;
  protected float top;
  protected float right;
  protected float bottom;
  public float liveLeft;
  public float liveBottom;
  public float liveRight = 1f;
  public float liveTop = 1f;
  public bool hasLiveBounds;
  public bool renderLiveBoundsOnly;
  private bool triedToGetLiveBounds;
  public MadSprite.FillType fillType;
  public float fillValue = 1f;
  public float radialFillOffset;
  public float radialFillLength = 1f;
  private bool actionsInitialized;
  private string shaderName;
  private MadSprite.SetupShader setupShaderFunction;
  private int materialVariation;
  private Vector2 _initialSize;
  private bool _hasFocus;
  private MadSprite.Action _onMouseEnter = (MadSprite.Action) (sprite => { });
  private MadSprite.Action _onMouseExit = (MadSprite.Action) (sprite => { });
  private MadSprite.Action _onTouchEnter = (MadSprite.Action) (sprite => { });
  private MadSprite.Action _onTouchExit = (MadSprite.Action) (sprite => { });
  private MadSprite.Action _onMouseDown = (MadSprite.Action) (sprite => { });
  private MadSprite.Action _onMouseUp = (MadSprite.Action) (sprite => { });
  private MadSprite.Action _onTap = (MadSprite.Action) (sprite => { });
  private MadSprite.Action _onFocus = (MadSprite.Action) (sprite => { });
  private MadSprite.Action _onFocusLost = (MadSprite.Action) (sprite => { });

  public Texture2D currentTexture
  {
    get
    {
      switch (this.inputType)
      {
        case MadSprite.InputType.SingleTexture:
          return this.texture;
        case MadSprite.InputType.TextureAtlas:
          return (UnityEngine.Object) this.textureAtlas != (UnityEngine.Object) null ? this.textureAtlas.atlasTexture : (Texture2D) null;
        default:
          Debug.LogError((object) ("Unknown input type: " + this.inputType.ToString()));
          return (Texture2D) null;
      }
    }
  }

  public int currentTextureWidth
  {
    get
    {
      switch (this.inputType)
      {
        case MadSprite.InputType.SingleTexture:
          return this.texture.width;
        case MadSprite.InputType.TextureAtlas:
          return this.textureAtlas.GetItem(this.textureAtlasSpriteGUID).pixelsWidth;
        default:
          Debug.LogError((object) ("Unknown input type: " + this.inputType.ToString()));
          return 0;
      }
    }
  }

  public int currentTextureHeight
  {
    get
    {
      switch (this.inputType)
      {
        case MadSprite.InputType.SingleTexture:
          return this.texture.height;
        case MadSprite.InputType.TextureAtlas:
          return this.textureAtlas.GetItem(this.textureAtlasSpriteGUID).pixelsHeight;
        default:
          Debug.LogError((object) ("Unknown input type: " + this.inputType.ToString()));
          return 0;
      }
    }
  }

  public Vector2 initialSize
  {
    get
    {
      if (this._initialSize == Vector2.zero)
      {
        if ((UnityEngine.Object) this.currentTexture != (UnityEngine.Object) null)
          this.ResizeToTexture();
        else
          Debug.LogError((object) "Requesting size of sprite without texture.", (UnityEngine.Object) this);
      }
      return this._initialSize;
    }
    set => this._initialSize = value;
  }

  public Vector2 size
  {
    set
    {
      MadTransform.SetLocalScale(this.transform, value.x / this.initialSize.x, value.y / this.initialSize.y, 1f);
    }
    get
    {
      return new Vector2(this.transform.localScale.x * this.initialSize.x, this.transform.localScale.y * this.initialSize.y);
    }
  }

  public bool hasFocus
  {
    set
    {
      if (!this._hasFocus & value)
      {
        if ((UnityEngine.Object) this.panel.focusedSprite != (UnityEngine.Object) null && (UnityEngine.Object) this.panel.focusedSprite != (UnityEngine.Object) this)
        {
          this.panel.focusedSprite._hasFocus = false;
          this.panel.focusedSprite.onFocusLost(this.panel.focusedSprite);
        }
        this.panel.focusedSprite = this;
        this._hasFocus = true;
        this.onFocus(this);
      }
      else
      {
        if (!this._hasFocus || value)
          return;
        this.panel.focusedSprite = (MadSprite) null;
        this.onFocusLost(this);
        this._hasFocus = false;
      }
    }
    get => this._hasFocus;
  }

  public MadSprite.Action onMouseEnter
  {
    get
    {
      return (this.eventFlags & MadSprite.EventFlags.MouseHover) != MadSprite.EventFlags.None ? this._onMouseEnter : new MadSprite.Action(this.NullAction);
    }
    set
    {
      this.InitActions();
      this._onMouseEnter = value;
    }
  }

  public MadSprite.Action onMouseExit
  {
    get
    {
      return (this.eventFlags & MadSprite.EventFlags.MouseHover) != MadSprite.EventFlags.None ? this._onMouseExit : new MadSprite.Action(this.NullAction);
    }
    set
    {
      this.InitActions();
      this._onMouseExit = value;
    }
  }

  public MadSprite.Action onTouchEnter
  {
    get
    {
      return (this.eventFlags & MadSprite.EventFlags.Touch) != MadSprite.EventFlags.None ? this._onTouchEnter : new MadSprite.Action(this.NullAction);
    }
    set
    {
      this.InitActions();
      this._onTouchEnter = value;
    }
  }

  public MadSprite.Action onTouchExit
  {
    get
    {
      return (this.eventFlags & MadSprite.EventFlags.Touch) != MadSprite.EventFlags.None ? this._onTouchExit : new MadSprite.Action(this.NullAction);
    }
    set
    {
      this.InitActions();
      this._onTouchExit = value;
    }
  }

  public MadSprite.Action onMouseDown
  {
    get
    {
      return (this.eventFlags & MadSprite.EventFlags.MouseClick) != MadSprite.EventFlags.None ? this._onMouseDown : new MadSprite.Action(this.NullAction);
    }
    set
    {
      this.InitActions();
      this._onMouseDown = value;
    }
  }

  public MadSprite.Action onMouseUp
  {
    get
    {
      MadDraggable parent = this.FindParent<MadDraggable>();
      return ((UnityEngine.Object) parent == (UnityEngine.Object) null || !parent.dragging) && (this.eventFlags & MadSprite.EventFlags.MouseClick) != MadSprite.EventFlags.None ? this._onMouseUp : new MadSprite.Action(this.NullAction);
    }
    set
    {
      this.InitActions();
      this._onMouseUp = value;
    }
  }

  public MadSprite.Action onTap
  {
    get
    {
      return (this.eventFlags & MadSprite.EventFlags.Touch) != MadSprite.EventFlags.None ? this._onTap : new MadSprite.Action(this.NullAction);
    }
    set
    {
      this.InitActions();
      this._onTap = value;
    }
  }

  public MadSprite.Action onFocus
  {
    get
    {
      return (this.eventFlags & MadSprite.EventFlags.Focus) != MadSprite.EventFlags.None ? this._onFocus : new MadSprite.Action(this.NullAction);
    }
    set
    {
      this.InitActions();
      this._onFocus = value;
    }
  }

  public MadSprite.Action onFocusLost
  {
    get
    {
      return (this.eventFlags & MadSprite.EventFlags.Focus) != MadSprite.EventFlags.None ? this._onFocusLost : new MadSprite.Action(this.NullAction);
    }
    set
    {
      this.InitActions();
      this._onFocusLost = value;
    }
  }

  private void NullAction(MadSprite s)
  {
  }

  public virtual Rect GetBounds()
  {
    this.UpdatePivotPoint();
    return new Rect(this.left * this.initialSize.x, this.bottom * this.initialSize.y, this.initialSize.x, this.initialSize.y);
  }

  public virtual Rect GetTransformedBounds()
  {
    this.UpdatePivotPoint();
    return MadMath.Translate(MadMath.Scale(this.GetBounds(), (Vector2) this.transform.localScale), (Vector2) this.transform.localPosition);
  }

  private Rect GetLiveBounds()
  {
    this.UpdatePivotPoint();
    return new Rect((this.left + this.liveLeft) * this.initialSize.x, (this.bottom + this.liveBottom) * this.initialSize.y, (this.liveRight - this.liveLeft) * this.initialSize.x, (this.liveTop - this.liveBottom) * this.initialSize.y);
  }

  public void GetWorldCorners(ref Vector3[] arr)
  {
    Rect bounds = this.GetBounds();
    Vector3 vector3_1 = this.transform.TransformPoint(new Vector3(bounds.xMin, bounds.yMax, this.transform.position.z));
    Vector3 vector3_2 = this.transform.TransformPoint(new Vector3(bounds.xMax, bounds.yMax, this.transform.position.z));
    Vector3 vector3_3 = this.transform.TransformPoint(new Vector3(bounds.xMax, bounds.yMin, this.transform.position.z));
    Vector3 vector3_4 = this.transform.TransformPoint(new Vector3(bounds.xMin, bounds.yMin, this.transform.position.z));
    arr[0] = vector3_1;
    arr[1] = vector3_2;
    arr[2] = vector3_3;
    arr[3] = vector3_4;
  }

  protected virtual void OnEnable()
  {
    if ((UnityEngine.Object) this.panel == (UnityEngine.Object) null)
    {
      this.panel = MadPanel.FirstOrNull(this.transform);
      this.cachedPanel = this.panel;
    }
    else
      this.cachedPanel = (MadPanel) null;
    if (!MadTransform.instantiating)
      this.RegisterSprite();
    this.UpdateTexture();
  }

  public void TryFocus()
  {
    if ((this.eventFlags & MadSprite.EventFlags.Focus) == MadSprite.EventFlags.None)
      return;
    this.hasFocus = true;
  }

  private void OnDisable() => this.UnregisterSprite(this.panel);

  protected virtual void Start() => this.RegisterSprite();

  private void OnDestroy() => this.UnregisterSprite(this.panel);

  private void RegisterSpriteIfNeeded()
  {
    if (!((UnityEngine.Object) this.panel != (UnityEngine.Object) this.cachedPanel))
      return;
    if ((UnityEngine.Object) this.cachedPanel != (UnityEngine.Object) null)
      this.UnregisterSprite(this.cachedPanel);
    this.cachedPanel = this.panel;
    if (!((UnityEngine.Object) this.panel != (UnityEngine.Object) null))
      return;
    this.RegisterSprite();
  }

  private void RegisterSprite()
  {
    if ((UnityEngine.Object) this.panel != (UnityEngine.Object) null)
      this.panel.sprites.Add(this);
    else
      Debug.LogError((object) "Panel not set or cannot find any panel on scene.");
  }

  private void UnregisterSprite(MadPanel panel)
  {
    if (!((UnityEngine.Object) panel != (UnityEngine.Object) null))
      return;
    panel.sprites.Remove(this);
  }

  protected virtual void Update()
  {
    this.RegisterSpriteIfNeeded();
    this.UpdateRenderMode();
    this.UpdateTexture();
    int num = (UnityEngine.Object) this.panel == (UnityEngine.Object) null ? 1 : 0;
    if (!this.NeedLiveBounds())
      return;
    this.RecalculateLiveBounds();
  }

  private void UpdateRenderMode()
  {
    if (this.panel.renderMode != MadPanel.RenderMode.DepthBased)
      return;
    Vector3 localPosition = this.transform.localPosition;
    MadTransform.SetLocalPosition(this.transform, new Vector3(localPosition.x, localPosition.y, (float) -this.guiDepth * 0.1f));
  }

  private void UpdateTexture()
  {
    if (!((UnityEngine.Object) this.texture != (UnityEngine.Object) this.lastTexture) && !(this.textureAtlasSpriteGUID != this.lastTextureAtlasSpriteGUID))
      return;
    this.liveLeft = this.liveBottom = 0.0f;
    this.liveRight = this.liveTop = 1f;
    this.hasLiveBounds = false;
    this.triedToGetLiveBounds = false;
    if (this.NeedLiveBounds())
      this.RecalculateLiveBounds();
    this.lastTexture = this.texture;
    this.lastTextureAtlasSpriteGUID = this.textureAtlasSpriteGUID;
  }

  private bool NeedLiveBounds()
  {
    if (this.fillType == MadSprite.FillType.None || this.hasLiveBounds || this.triedToGetLiveBounds || !((UnityEngine.Object) this.currentTexture != (UnityEngine.Object) null))
      return false;
    return this.inputType != MadSprite.InputType.TextureAtlas || !string.IsNullOrEmpty(this.textureAtlasSpriteGUID);
  }

  public void SetMaterial(string shader, MadSprite.SetupShader setupShader)
  {
    this.shaderName = shader;
    this.setupShaderFunction = setupShader;
  }

  private void InitActions()
  {
    if (!Application.isPlaying || this.actionsInitialized)
      return;
    BoxCollider boxCollider = this.gameObject.GetComponent<BoxCollider>();
    if ((UnityEngine.Object) boxCollider == (UnityEngine.Object) null)
      boxCollider = this.gameObject.AddComponent<BoxCollider>();
    Rect rect = this.hasLiveBounds ? this.GetLiveBounds() : this.GetBounds();
    boxCollider.center = (Vector3) rect.center;
    boxCollider.size = new Vector3(rect.width, rect.height, 0.01f);
    this.actionsInitialized = true;
  }

  public virtual bool CanDraw()
  {
    return (this.inputType != MadSprite.InputType.TextureAtlas || !((UnityEngine.Object) this.textureAtlas == (UnityEngine.Object) null) && !string.IsNullOrEmpty(this.textureAtlasSpriteGUID) && this.textureAtlas.GetItem(this.textureAtlasSpriteGUID) != null) && (UnityEngine.Object) this.currentTexture != (UnityEngine.Object) null;
  }

  public virtual Material GetMaterial()
  {
    Material material;
    if (!string.IsNullOrEmpty(this.shaderName) && this.setupShaderFunction != null)
    {
      material = this.materialVariation != 0 ? this.panel.materialStore.MaterialFor((Texture) this.currentTexture, this.shaderName, this.materialVariation) : this.panel.materialStore.CreateUnique((Texture) this.currentTexture, this.shaderName, out this.materialVariation);
      this.setupShaderFunction(material);
    }
    else
      material = !this.hasPremultipliedAlpha ? (this.panel.renderMode != MadPanel.RenderMode.DepthBased ? this.panel.materialStore.MaterialFor((Texture) this.currentTexture, "Energy Bar Toolkit/Unlit/Transparent Tint") : this.panel.materialStore.MaterialFor((Texture) this.currentTexture, "Energy Bar Toolkit/Unlit/Transparent Tint Depth Based")) : (this.panel.renderMode != MadPanel.RenderMode.DepthBased ? this.panel.materialStore.MaterialFor((Texture) this.currentTexture, "Energy Bar Toolkit/Unlit/Transparent Tint Pre") : this.panel.materialStore.MaterialFor((Texture) this.currentTexture, "Energy Bar Toolkit/Unlit/Transparent Tint Pre Depth Based"));
    return material;
  }

  public virtual void DrawOn(
    ref MadList<Vector3> vertices,
    ref MadList<Color32> colors,
    ref MadList<Vector2> uv,
    ref MadList<int> triangles,
    out Material material)
  {
    this.UpdatePivotPoint();
    if (this.fillType == MadSprite.FillType.None || (double) this.fillValue > 0.0)
    {
      if ((this.fillType == MadSprite.FillType.RadialCW || this.fillType == MadSprite.FillType.RadialCCW) && ((double) this.fillValue != 1.0 || (double) this.radialFillLength != 1.0))
        this.DrawOnQuad(ref vertices, ref colors, ref uv, ref triangles);
      else
        this.DrawOnRegular(ref vertices, ref colors, ref uv, ref triangles);
    }
    material = this.GetMaterial();
  }

  public void DrawOnRegular(
    ref MadList<Vector3> vertices,
    ref MadList<Color32> colors,
    ref MadList<Vector2> uv,
    ref MadList<int> triangles)
  {
    Matrix4x4 matrix4x4 = this.TransformMatrix();
    Rect bounds = this.GetBounds();
    float x1 = 0.0f;
    float y1 = this.initialSize.y;
    float x2 = this.initialSize.x;
    float y2 = 0.0f;
    float x3 = this.textureOffset.x;
    float y3 = this.textureOffset.y + this.textureRepeat.y;
    float x4 = this.textureOffset.x + this.textureRepeat.x;
    float y4 = this.textureOffset.y;
    this.fillValue = Mathf.Clamp01(this.fillValue);
    Rect rect = new Rect(0.0f, 0.0f, 1f, 1f);
    if (this.renderLiveBoundsOnly)
    {
      x3 += this.LiveCoordX(0.0f);
      x1 += this.LiveCoordX(0.0f) * this.initialSize.x;
      x2 *= this.LiveCoordX(1f);
      x4 += this.LiveCoordX(1f) - 1f;
      y1 *= this.LiveCoordY(1f);
      y3 += this.LiveCoordY(1f) - 1f;
      y2 += this.LiveCoordY(0.0f) * this.initialSize.y;
      y4 += this.LiveCoordY(0.0f);
      rect = new Rect(this.LiveCoordX(0.0f), this.LiveCoordY(0.0f), this.LiveCoordX(1f) - this.LiveCoordX(0.0f), this.LiveCoordY(1f) - this.LiveCoordY(0.0f));
    }
    if ((double) this.fillValue != 1.0)
    {
      switch (this.fillType)
      {
        case MadSprite.FillType.LeftToRight:
          x4 = rect.xMin + rect.width * this.fillValue;
          x2 = x4 * this.initialSize.x;
          break;
        case MadSprite.FillType.RightToLeft:
          x3 = rect.xMax - rect.width * this.fillValue;
          x1 = x3 * this.initialSize.x;
          break;
        case MadSprite.FillType.BottomToTop:
          y3 = rect.yMin + rect.height * this.fillValue;
          y1 = y3 * this.initialSize.y;
          break;
        case MadSprite.FillType.TopToBottom:
          y4 = rect.yMax - rect.height * this.fillValue;
          y2 = y4 * this.initialSize.y;
          break;
        case MadSprite.FillType.ExpandHorizontal:
          float num1 = (float) (0.5 + (double) this.fillValue / 2.0);
          x4 = rect.xMin + rect.width * num1;
          x2 = x4 * this.initialSize.x;
          x3 = rect.xMax - rect.width * num1;
          x1 = x3 * this.initialSize.x;
          break;
        case MadSprite.FillType.ExpandVertical:
          float num2 = (float) (0.5 + (double) this.fillValue / 2.0);
          y3 = rect.yMin + rect.height * num2;
          y1 = y3 * this.initialSize.y;
          y4 = rect.yMax - rect.height * num2;
          y2 = y4 * this.initialSize.y;
          break;
      }
    }
    vertices.Add(matrix4x4.MultiplyPoint(this.PivotPointTranslate(new Vector3(x1, y2, 0.0f), bounds)));
    vertices.Add(matrix4x4.MultiplyPoint(this.PivotPointTranslate(new Vector3(x1, y1, 0.0f), bounds)));
    vertices.Add(matrix4x4.MultiplyPoint(this.PivotPointTranslate(new Vector3(x2, y1, 0.0f), bounds)));
    vertices.Add(matrix4x4.MultiplyPoint(this.PivotPointTranslate(new Vector3(x2, y2, 0.0f), bounds)));
    Color32 tint = (Color32) this.tint;
    colors.Add(tint);
    colors.Add(tint);
    colors.Add(tint);
    colors.Add(tint);
    uv.Add(this.FixUV(new Vector2(x3, y4)));
    uv.Add(this.FixUV(new Vector2(x3, y3)));
    uv.Add(this.FixUV(new Vector2(x4, y3)));
    uv.Add(this.FixUV(new Vector2(x4, y4)));
    int e = vertices.Count - 4;
    triangles.Add(e);
    triangles.Add(1 + e);
    triangles.Add(2 + e);
    triangles.Add(e);
    triangles.Add(2 + e);
    triangles.Add(3 + e);
  }

  public void DrawOnQuad(
    ref MadList<Vector3> vertices,
    ref MadList<Color32> colors,
    ref MadList<Vector2> uv,
    ref MadList<int> triangles)
  {
    int num1 = this.fillType == MadSprite.FillType.RadialCCW ? 1 : 0;
    Matrix4x4 matrix4x4 = this.TransformMatrix();
    Rect bounds = this.GetBounds();
    MadSprite.Quad other1 = new MadSprite.Quad(num1 != 0);
    MadSprite.Quad other2 = new MadSprite.Quad(num1 != 0);
    MadSprite.Quad other3 = new MadSprite.Quad(num1 != 0);
    MadSprite.Quad other4 = new MadSprite.Quad(num1 != 0);
    other1.anchor = MadSprite.Quad.Point.BottomRight;
    other2.anchor = MadSprite.Quad.Point.BottomLeft;
    other3.anchor = MadSprite.Quad.Point.TopLeft;
    other4.anchor = MadSprite.Quad.Point.TopRight;
    MadSprite.Quad quad1 = new MadSprite.Quad(other1);
    MadSprite.Quad quad2 = new MadSprite.Quad(other2);
    MadSprite.Quad quad3 = new MadSprite.Quad(other3);
    MadSprite.Quad quad4 = new MadSprite.Quad(other4);
    MadSprite.Quad[] quadArray = new MadSprite.Quad[8];
    if (num1 == 0)
    {
      quadArray[0] = other2;
      quadArray[1] = other3;
      quadArray[2] = other4;
      quadArray[3] = other1;
      quadArray[4] = quad2;
      quadArray[5] = quad3;
      quadArray[6] = quad4;
      quadArray[7] = quad1;
    }
    else
    {
      quadArray[7] = quad2;
      quadArray[6] = quad3;
      quadArray[5] = quad4;
      quadArray[4] = quad1;
      quadArray[3] = other2;
      quadArray[2] = other3;
      quadArray[1] = other4;
      quadArray[0] = other1;
    }
    float num2 = this.radialFillOffset % 1f;
    if ((double) num2 < 0.0)
      ++num2;
    float num3 = Mathf.Clamp01(this.fillValue) * this.radialFillLength;
    float f1 = num2 * 4f;
    float f2 = (float) (((double) num2 + (double) num3) * 4.0);
    for (int index = Mathf.FloorToInt(f1); index < Mathf.CeilToInt(f2); ++index)
    {
      MadSprite.Quad quad5 = quadArray[index % 8];
      quad5.offset = (double) index >= (double) f1 ? 0.0f : f1 - (float) index;
      quad5.progress = (double) f2 <= (double) (index + 1) ? f2 - (float) index - quad5.offset : 1f - quad5.offset;
    }
    float x = this.initialSize.x;
    float y = this.initialSize.y;
    float num4 = x / 2f;
    float num5 = y / 2f;
    List<Vector2[]> vector2ArrayList1 = new List<Vector2[]>();
    List<Vector2[]> vector2ArrayList2 = new List<Vector2[]>();
    vector2ArrayList1.Add(other2.Points(num4, y, x, num5));
    vector2ArrayList2.Add(other2.Points(0.5f, 1f, 1f, 0.5f));
    vector2ArrayList1.Add(quad2.Points(num4, y, x, num5));
    vector2ArrayList2.Add(quad2.Points(0.5f, 1f, 1f, 0.5f));
    vector2ArrayList1.Add(other3.Points(num4, num5, x, 0.0f));
    vector2ArrayList2.Add(other3.Points(0.5f, 0.5f, 1f, 0.0f));
    vector2ArrayList1.Add(quad3.Points(num4, num5, x, 0.0f));
    vector2ArrayList2.Add(quad3.Points(0.5f, 0.5f, 1f, 0.0f));
    vector2ArrayList1.Add(other4.Points(0.0f, num5, num4, 0.0f));
    vector2ArrayList2.Add(other4.Points(0.0f, 0.5f, 0.5f, 0.0f));
    vector2ArrayList1.Add(quad4.Points(0.0f, num5, num4, 0.0f));
    vector2ArrayList2.Add(quad4.Points(0.0f, 0.5f, 0.5f, 0.0f));
    vector2ArrayList1.Add(other1.Points(0.0f, y, num4, num5));
    vector2ArrayList2.Add(other1.Points(0.0f, 1f, 0.5f, 0.5f));
    vector2ArrayList1.Add(quad1.Points(0.0f, y, num4, num5));
    vector2ArrayList2.Add(quad1.Points(0.0f, 1f, 0.5f, 0.5f));
    Color32 tint = (Color32) this.tint;
    for (int index1 = 0; index1 < 8; ++index1)
    {
      Vector2[] vector2Array1 = vector2ArrayList1[index1];
      Vector2[] vector2Array2 = vector2ArrayList2[index1];
      if (vector2Array1.Length != 0)
      {
        int count = vertices.Count;
        for (int index2 = 0; index2 < vector2Array1.Length; ++index2)
        {
          vertices.Add(matrix4x4.MultiplyPoint(this.PivotPointTranslate((Vector3) vector2Array1[index2], bounds)));
          uv.Add(this.FixUV(vector2Array2[index2]));
          colors.Add(tint);
        }
        triangles.Add(count);
        triangles.Add(1 + count);
        triangles.Add(2 + count);
        if (vector2Array1.Length > 3)
        {
          triangles.Add(count);
          triangles.Add(2 + count);
          triangles.Add(3 + count);
        }
      }
    }
  }

  private float LiveCoordX(float pos) => this.liveLeft + (this.liveRight - this.liveLeft) * pos;

  private float LiveCoordY(float pos) => this.liveBottom + (this.liveTop - this.liveBottom) * pos;

  private Vector2 FixUV(Vector2 uv)
  {
    if (this.inputType != MadSprite.InputType.TextureAtlas)
      return uv;
    Rect region = this.textureAtlas.GetItem(this.textureAtlasSpriteGUID).region;
    return new Vector2(region.x + region.width * uv.x, region.y + region.height * uv.y);
  }

  protected Matrix4x4 TransformMatrix()
  {
    return this.panel.transform.worldToLocalMatrix * this.transform.localToWorldMatrix;
  }

  protected void UpdatePivotPoint()
  {
    switch (this.pivotPoint)
    {
      case MadSprite.PivotPoint.BottomLeft:
        this.left = 0.0f;
        this.bottom = 0.0f;
        break;
      case MadSprite.PivotPoint.TopLeft:
        this.left = 0.0f;
        this.bottom = -1f;
        break;
      case MadSprite.PivotPoint.TopRight:
        this.left = -1f;
        this.bottom = -1f;
        break;
      case MadSprite.PivotPoint.BottomRight:
        this.left = -1f;
        this.bottom = 0.0f;
        break;
      case MadSprite.PivotPoint.Left:
        this.left = 0.0f;
        this.bottom = -0.5f;
        break;
      case MadSprite.PivotPoint.Top:
        this.left = -0.5f;
        this.bottom = -1f;
        break;
      case MadSprite.PivotPoint.Right:
        this.left = -1f;
        this.bottom = -0.5f;
        break;
      case MadSprite.PivotPoint.Bottom:
        this.left = -0.5f;
        this.bottom = 0.0f;
        break;
      case MadSprite.PivotPoint.Center:
        this.left = -0.5f;
        this.bottom = -0.5f;
        break;
      case MadSprite.PivotPoint.Custom:
        this.left = -this.customPivotPoint.x;
        this.bottom = -this.customPivotPoint.y;
        break;
      default:
        Debug.LogError((object) ("Unkwnown pivot point: " + this.pivotPoint.ToString()));
        break;
    }
    this.top = this.bottom + 1f;
    this.right = this.left + 1f;
  }

  protected Vector3 PivotPointTranslate(Vector3 p, Rect bounds)
  {
    return new Vector3(p.x + bounds.width * this.left, p.y + bounds.height * this.bottom, p.z);
  }

  public void ResizeToTexture()
  {
    switch (this.inputType)
    {
      case MadSprite.InputType.SingleTexture:
        if (!((UnityEngine.Object) this.texture != (UnityEngine.Object) null))
          break;
        this.initialSize = new Vector2((float) this.texture.width, (float) this.texture.height);
        break;
      case MadSprite.InputType.TextureAtlas:
        MadAtlas.Item obj = this.textureAtlas.GetItem(this.textureAtlasSpriteGUID);
        if (obj == null)
          break;
        this.initialSize = new Vector2((float) obj.pixelsWidth, (float) obj.pixelsHeight);
        break;
      default:
        Debug.LogError((object) ("Unknown input type: " + this.inputType.ToString()));
        break;
    }
  }

  public void MinMaxDepthRecursively(out int min, out int max)
  {
    min = this.guiDepth;
    max = this.guiDepth;
    foreach (MadSprite child in MadTransform.FindChildren<MadSprite>(this.transform))
    {
      min = Mathf.Min(min, child.guiDepth);
      max = Mathf.Max(max, child.guiDepth);
    }
  }

  public void RecalculateLiveBounds()
  {
    this.triedToGetLiveBounds = true;
    int width1 = this.currentTexture.width;
    int num1;
    int num2;
    int width2;
    int height;
    if (this.inputType == MadSprite.InputType.TextureAtlas)
    {
      Rect region = this.textureAtlas.GetItem(this.textureAtlasSpriteGUID).region;
      num1 = Mathf.RoundToInt(region.x * (float) this.currentTexture.width);
      num2 = Mathf.RoundToInt(region.y * (float) this.currentTexture.height);
      width2 = Mathf.RoundToInt(region.width * (float) this.currentTexture.width);
      height = Mathf.RoundToInt(region.height * (float) this.currentTexture.height);
    }
    else
    {
      num1 = num2 = 0;
      width2 = this.currentTexture.width;
      height = this.currentTexture.height;
    }
    Color32[] pixels32 = this.currentTexture.GetPixels32();
    int num3 = -1;
    int num4 = -1;
    int num5 = -1;
    int num6 = -1;
    for (int index1 = 0; index1 < height; ++index1)
    {
      for (int index2 = 0; index2 < width2; ++index2)
      {
        int index3 = (num2 + index1) * width1 + (num1 + index2);
        if (this.IsOpaque(pixels32[index3]))
        {
          if (num3 == -1 || index2 < num3)
            num3 = index2;
          if (num4 == -1)
            num4 = index1;
          if (index2 > num5)
            num5 = index2;
          num6 = index1;
        }
      }
    }
    this.liveLeft = (float) num3 / (float) width2;
    this.liveBottom = (float) num4 / (float) height;
    this.liveRight = (float) num5 / (float) width2;
    this.liveTop = (float) num6 / (float) height;
    this.hasLiveBounds = true;
  }

  private bool IsOpaque(Color32 color) => color.a > (byte) 0;

  public void AnimScale(Vector3 from, Vector3 to, float time, MadiTween.EaseType easing)
  {
    this.transform.localScale = from;
    this.AnimScaleTo(to, time, easing);
  }

  public void AnimScaleTo(Vector3 scale, float time, MadiTween.EaseType easing)
  {
    MadiTween.ScaleTo(this.gameObject, MadiTween.Hash((object) nameof (scale), (object) scale, (object) nameof (time), (object) time, (object) "easetype", (object) easing));
  }

  public void AnimMove(Vector3 from, Vector3 to, float time, MadiTween.EaseType easing)
  {
    this.transform.localPosition = from;
    this.AnimMoveTo(to, time, easing);
  }

  public void AnimMoveTo(Vector3 target, float time, MadiTween.EaseType easing)
  {
    MadiTween.MoveTo(this.gameObject, MadiTween.Hash((object) "position", (object) target, (object) nameof (time), (object) time, (object) "easetype", (object) easing, (object) "islocal", (object) true));
  }

  public void AnimRotate(Vector3 from, Vector3 to, float time, MadiTween.EaseType easing)
  {
    this.transform.localScale = from;
    this.AnimScaleTo(to, time, easing);
  }

  public void AnimRotateTo(Vector3 rotation, float time, MadiTween.EaseType easing)
  {
    MadiTween.RotateTo(this.gameObject, MadiTween.Hash((object) nameof (rotation), (object) rotation, (object) nameof (time), (object) time, (object) "easetype", (object) easing, (object) "islocal", (object) true));
  }

  public void AnimColor(Color from, Color to, float time, MadiTween.EaseType easing)
  {
    this.tint = from;
    this.AnimColorTo(to, time, easing);
  }

  public void AnimColorTo(Color color, float time, MadiTween.EaseType easing)
  {
    MadiTween.ValueTo(this.gameObject, MadiTween.Hash((object) "from", (object) this.tint, (object) "to", (object) color, (object) nameof (time), (object) time, (object) "onupdate", (object) "OnTintChange", (object) "easetype", (object) easing));
  }

  public void OnTintChange(Color color) => this.tint = color;

  private class Quad
  {
    public MadSprite.Quad.Point anchor;
    public float offset;
    public float progress;
    public bool invert;

    public Quad(bool invert) => this.invert = invert;

    public Quad(MadSprite.Quad other)
    {
      this.anchor = other.anchor;
      this.offset = other.offset;
      this.progress = other.progress;
      this.invert = other.invert;
    }

    public Vector2[] Points(float left, float top, float right, float bottom)
    {
      if ((double) this.progress == 0.0)
        return new Vector2[0];
      if ((double) this.progress == 1.0)
        return new Vector2[4]
        {
          new Vector2(left, bottom),
          new Vector2(left, top),
          new Vector2(right, top),
          new Vector2(right, bottom)
        };
      float num1 = this.Y(this.progress + this.offset);
      float x1 = left + (right - left) * num1;
      float y1 = bottom + (top - bottom) * num1;
      float num2 = this.offset + this.progress;
      float num3 = this.Y(this.offset);
      float x2 = left + (right - left) * num3;
      float y2 = bottom + (top - bottom) * num3;
      switch (this.anchor)
      {
        case MadSprite.Quad.Point.TopLeft:
          return !this.invert ? ((double) num2 < 0.5 ? new Vector2[3]
          {
            new Vector2(left, top),
            new Vector2(right, top - y2),
            new Vector2(right, top - y1)
          } : ((double) this.offset < 0.5 ? new Vector2[4]
          {
            new Vector2(left, top),
            new Vector2(right, top - y2),
            new Vector2(right, bottom),
            new Vector2(x1, bottom)
          } : new Vector2[3]
          {
            new Vector2(left, top),
            new Vector2(x2, bottom),
            new Vector2(x1, bottom)
          })) : ((double) num2 < 0.5 ? new Vector2[3]
          {
            new Vector2(left, top),
            new Vector2(x2, bottom),
            new Vector2(x1, bottom)
          } : ((double) this.offset < 0.5 ? new Vector2[4]
          {
            new Vector2(left, top),
            new Vector2(x2, bottom),
            new Vector2(right, bottom),
            new Vector2(right, top - y1)
          } : new Vector2[3]
          {
            new Vector2(left, top),
            new Vector2(right, top - y2),
            new Vector2(right, top - y1)
          }));
        case MadSprite.Quad.Point.TopRight:
          return !this.invert ? ((double) num2 < 0.5 ? new Vector2[3]
          {
            new Vector2(right, top),
            new Vector2(right - x2, bottom),
            new Vector2(right - x1, bottom)
          } : ((double) this.offset < 0.5 ? new Vector2[4]
          {
            new Vector2(right, top),
            new Vector2(right - x2, bottom),
            new Vector2(left, bottom),
            new Vector2(left, top - y1)
          } : new Vector2[3]
          {
            new Vector2(right, top),
            new Vector2(left, top - y2),
            new Vector2(left, top - y1)
          })) : ((double) num2 < 0.5 ? new Vector2[3]
          {
            new Vector2(right, top),
            new Vector2(left, top - y2),
            new Vector2(left, top - y1)
          } : ((double) this.offset < 0.5 ? new Vector2[4]
          {
            new Vector2(right, top),
            new Vector2(left, top - y2),
            new Vector2(left, bottom),
            new Vector2(right - x1, bottom)
          } : new Vector2[3]
          {
            new Vector2(right, top),
            new Vector2(right - x2, bottom),
            new Vector2(right - x1, bottom)
          }));
        case MadSprite.Quad.Point.BottomRight:
          return !this.invert ? ((double) num2 < 0.5 ? new Vector2[3]
          {
            new Vector2(right, bottom),
            new Vector2(left, y2),
            new Vector2(left, y1)
          } : ((double) this.offset < 0.5 ? new Vector2[4]
          {
            new Vector2(right, bottom),
            new Vector2(left, y2),
            new Vector2(left, top),
            new Vector2(right - x1, top)
          } : new Vector2[3]
          {
            new Vector2(right, bottom),
            new Vector2(right - x2, top),
            new Vector2(right - x1, top)
          })) : ((double) num2 < 0.5 ? new Vector2[3]
          {
            new Vector2(right, bottom),
            new Vector2(right - x2, top),
            new Vector2(right - x1, top)
          } : ((double) this.offset < 0.5 ? new Vector2[4]
          {
            new Vector2(right, bottom),
            new Vector2(right - x2, top),
            new Vector2(left, top),
            new Vector2(left, y1)
          } : new Vector2[3]
          {
            new Vector2(right, bottom),
            new Vector2(left, y2),
            new Vector2(left, y1)
          }));
        case MadSprite.Quad.Point.BottomLeft:
          return !this.invert ? ((double) num2 < 0.5 ? new Vector2[3]
          {
            new Vector2(left, bottom),
            new Vector2(x2, top),
            new Vector2(x1, top)
          } : ((double) this.offset < 0.5 ? new Vector2[4]
          {
            new Vector2(left, bottom),
            new Vector2(x2, top),
            new Vector2(right, top),
            new Vector2(right, y1)
          } : new Vector2[3]
          {
            new Vector2(left, bottom),
            new Vector2(right, y2),
            new Vector2(right, y1)
          })) : ((double) num2 < 0.5 ? new Vector2[3]
          {
            new Vector2(left, bottom),
            new Vector2(right, y2),
            new Vector2(right, y1)
          } : ((double) this.offset < 0.5 ? new Vector2[4]
          {
            new Vector2(left, bottom),
            new Vector2(right, y2),
            new Vector2(right, top),
            new Vector2(x1, top)
          } : new Vector2[3]
          {
            new Vector2(left, bottom),
            new Vector2(x2, top),
            new Vector2(x1, top)
          }));
        default:
          Debug.LogError((object) "Should not be here");
          return new Vector2[0];
      }
    }

    private float Y(float val)
    {
      float num = 1f;
      return Mathf.Tan((float) (((double) val < 0.5 ? (double) val : 1.0 - (double) val) * 90.0 * (Math.PI / 180.0))) * num;
    }

    public enum Point
    {
      TopLeft,
      TopRight,
      BottomRight,
      BottomLeft,
    }
  }

  public enum InputType
  {
    SingleTexture,
    TextureAtlas,
  }

  public enum PivotPoint
  {
    BottomLeft,
    TopLeft,
    TopRight,
    BottomRight,
    Left,
    Top,
    Right,
    Bottom,
    Center,
    Custom,
  }

  public enum FillType
  {
    None,
    LeftToRight,
    RightToLeft,
    BottomToTop,
    TopToBottom,
    ExpandHorizontal,
    ExpandVertical,
    RadialCW,
    RadialCCW,
  }

  public enum EventFlags
  {
    None = 0,
    MouseHover = 1,
    MouseClick = 2,
    Touch = 4,
    Focus = 8,
    All = 15, // 0x0000000F
  }

  public delegate void Action(MadSprite sprite);

  public delegate void SetupShader(Material material);
}
