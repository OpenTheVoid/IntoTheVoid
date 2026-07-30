// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
[RequireComponent(typeof (MadBigMeshRenderer))]
[RequireComponent(typeof (MadMaterialStore))]
public class MadPanel : MadNode
{
  private static List<MadPanel> panels = new List<MadPanel>();
  public MadPanel.RenderMode renderMode;
  public bool halfPixelOffset = true;
  public bool hideInvisibleSprites;
  [NonSerialized]
  public bool ignoreInput;
  [NonSerialized]
  public HashSet<MadSprite> sprites = new HashSet<MadSprite>();
  private MadMaterialStore _materialStore;
  [HideInInspector]
  private MadSprite _focusedSprite;
  private int _focusedSpriteModCount;
  private Camera _currentCamera;
  private HashSet<MadSprite> hoverSprites = new HashSet<MadSprite>();
  private bool haveTouch;
  private HashSet<MadSprite> touchDownSprites = new HashSet<MadSprite>();
  private static HashSet<MadSprite> EmptyMadSpriteHashSet = new HashSet<MadSprite>();
  private static List<MadSprite> EmptyMadSpriteList = new List<MadSprite>();

  public MadMaterialStore materialStore
  {
    get
    {
      if ((UnityEngine.Object) this._materialStore == (UnityEngine.Object) null)
        this._materialStore = this.gameObject.AddComponent<MadMaterialStore>();
      return this._materialStore;
    }
    private set => this._materialStore = value;
  }

  public MadSprite focusedSprite
  {
    get => this._focusedSprite;
    set
    {
      this._focusedSprite = value;
      ++this._focusedSpriteModCount;
      if (this.onFocusChanged == null)
        return;
      this.onFocusChanged(this._focusedSprite);
    }
  }

  public Camera currentCamera
  {
    get
    {
      if ((UnityEngine.Object) this._currentCamera == (UnityEngine.Object) null || (this._currentCamera.cullingMask & 1 << this.gameObject.layer) == 0)
      {
        this._currentCamera = (Camera) null;
        foreach (Camera camera in UnityEngine.Object.FindObjectsOfType(typeof (Camera)) as Camera[])
        {
          if ((camera.cullingMask & 1 << this.gameObject.layer) != 0)
          {
            if ((UnityEngine.Object) this._currentCamera != (UnityEngine.Object) null)
              Debug.Log((object) $"There are multiple cameras that are rendering the \"{LayerMask.LayerToName(this.gameObject.layer)}\" layer. Please adjust your culling masks and/or change layer of this Panel object.", (UnityEngine.Object) this);
            else
              this._currentCamera = camera;
          }
        }
      }
      return this._currentCamera;
    }
  }

  public event MadPanel.Event1<MadSprite> onFocusChanged;

  private void OnGUI()
  {
    if (!MadTrial.isTrialVersion)
      return;
    MadTrial.InfoLabel("This is an evaluation version of Mad Level Manager");
  }

  public Vector3 WorldToPanel(Camera worldCamera, Vector3 worldPos)
  {
    return this.currentCamera.ScreenToWorldPoint(worldCamera.WorldToScreenPoint(worldPos)) with
    {
      z = 0.0f
    };
  }

  private void OnEnable()
  {
    this.Unity5Check();
    MadPanel.panels.Add(this);
    this.materialStore = this.GetComponent<MadMaterialStore>();
    MeshRenderer component1 = this.gameObject.GetComponent<MeshRenderer>();
    if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
      MadGameObject.SafeDestroy((UnityEngine.Object) component1);
    MeshFilter component2 = this.gameObject.GetComponent<MeshFilter>();
    if (!((UnityEngine.Object) component2 != (UnityEngine.Object) null))
      return;
    MadGameObject.SafeDestroy((UnityEngine.Object) component2);
  }

  private void Start() => this.TryInitializeUnityUI();

  private void TryInitializeUnityUI()
  {
  }

  private void Unity5Check()
  {
  }

  private void OnDisable() => MadPanel.panels.Remove(this);

  private void Update()
  {
    if (this.halfPixelOffset)
    {
      float pixelSize = this.FindParent<MadRootNode>().pixelSize;
      float x = 0.0f;
      float y = 0.0f;
      if (Screen.height % 2 == 0)
        y = pixelSize;
      if (Screen.width % 2 == 0)
        x = pixelSize;
      MadTransform.SetLocalPosition(this.transform, new Vector3(x, y, 0.0f));
    }
    this.UpdateInput();
  }

  private void UpdateInput()
  {
    if (this.ignoreInput)
      return;
    this.UpdateMouseInput();
  }

  private void UpdateTouchInput()
  {
    Touch[] touches = Input.touches;
    HashSet<MadSprite> madSpriteSet = new HashSet<MadSprite>();
    bool ignorePointer = false;
    this.CheckIgnorePointer(ref ignorePointer);
    this.haveTouch = Input.touchCount > 0;
    if (touches.Length == 1)
    {
      Touch touch = touches[0];
      List<MadSprite> madSpriteList = ignorePointer ? MadPanel.EmptyMadSpriteList : this.AllSpritesForScreenPoint(touch.position);
      for (int index = 0; index < madSpriteList.Count; ++index)
        madSpriteSet.Add(madSpriteList[index]);
      foreach (MadSprite sprite in madSpriteSet)
      {
        if (touch.phase == TouchPhase.Began)
        {
          this.touchDownSprites.Add(sprite);
          sprite.onTouchEnter(sprite);
        }
        else if (touch.phase == TouchPhase.Ended && this.touchDownSprites.Contains(sprite))
        {
          sprite.onTap(sprite);
          sprite.TryFocus();
        }
        else if (this.IsDragging(sprite))
        {
          sprite.onTouchExit(sprite);
          this.touchDownSprites.Remove(sprite);
        }
      }
    }
    List<MadSprite> madSpriteList1 = new List<MadSprite>();
    foreach (MadSprite touchDownSprite in this.touchDownSprites)
    {
      if (!madSpriteSet.Contains(touchDownSprite))
      {
        madSpriteList1.Add(touchDownSprite);
        touchDownSprite.onTouchExit(touchDownSprite);
      }
    }
    foreach (MadSprite madSprite in madSpriteList1)
      this.hoverSprites.Remove(madSprite);
  }

  private void UpdateMouseInput()
  {
    if (this.haveTouch)
      return;
    bool ignorePointer = false;
    this.CheckIgnorePointer(ref ignorePointer);
    HashSet<MadSprite> madSpriteSet = ignorePointer ? MadPanel.EmptyMadSpriteHashSet : new HashSet<MadSprite>((IEnumerable<MadSprite>) this.AllSpritesForScreenPoint((Vector2) Input.mousePosition));
    foreach (MadSprite sprite in madSpriteSet)
    {
      if (this.hoverSprites.Add(sprite))
        sprite.onMouseEnter(sprite);
      if (this.IsDragging(sprite))
        this.touchDownSprites.Remove(sprite);
    }
    if (madSpriteSet.Count != this.hoverSprites.Count)
    {
      List<MadSprite> madSpriteList = new List<MadSprite>();
      foreach (MadSprite hoverSprite in this.hoverSprites)
      {
        if (!madSpriteSet.Contains(hoverSprite))
        {
          madSpriteList.Add(hoverSprite);
          hoverSprite.onMouseExit(hoverSprite);
        }
      }
      foreach (MadSprite madSprite in madSpriteList)
        this.hoverSprites.Remove(madSprite);
    }
    if (!ignorePointer && Input.GetMouseButtonDown(0))
    {
      foreach (MadSprite hoverSprite in this.hoverSprites)
      {
        hoverSprite.onMouseDown(hoverSprite);
        this.touchDownSprites.Add(hoverSprite);
      }
    }
    if (ignorePointer || !Input.GetMouseButtonUp(0))
      return;
    int focusedSpriteModCount = this._focusedSpriteModCount;
    foreach (MadSprite touchDownSprite in this.touchDownSprites)
    {
      if (madSpriteSet.Contains(touchDownSprite))
      {
        touchDownSprite.onMouseUp(touchDownSprite);
        touchDownSprite.TryFocus();
      }
    }
    this.touchDownSprites.Clear();
    if (focusedSpriteModCount != this._focusedSpriteModCount || !((UnityEngine.Object) this.focusedSprite != (UnityEngine.Object) null))
      return;
    this.focusedSprite.hasFocus = false;
  }

  private void CheckIgnorePointer(ref bool ignorePointer)
  {
  }

  private bool IsDragging(MadSprite sprite)
  {
    MadDraggable parent = sprite.FindParent<MadDraggable>();
    return (UnityEngine.Object) parent != (UnityEngine.Object) null && parent.dragging;
  }

  private List<MadSprite> AllSpritesForScreenPoint(Vector2 point)
  {
    List<MadSprite> madSpriteList = new List<MadSprite>();
    foreach (RaycastHit raycastHit in Physics.RaycastAll(this.currentCamera.ScreenPointToRay((Vector3) point), 4000f))
    {
      MadSprite component = raycastHit.collider.GetComponent<MadSprite>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null && (UnityEngine.Object) component.panel == (UnityEngine.Object) this)
        madSpriteList.Add(component);
    }
    return madSpriteList;
  }

  public static MadPanel FirstOrNull(Transform currentTransform)
  {
    if ((UnityEngine.Object) currentTransform != (UnityEngine.Object) null)
    {
      MadPanel parent = MadTransform.FindParent<MadPanel>(currentTransform);
      if ((UnityEngine.Object) parent != (UnityEngine.Object) null)
        return parent;
    }
    return MadPanel.panels.Count > 0 ? MadPanel.panels[0] : UnityEngine.Object.FindObjectOfType(typeof (MadPanel)) as MadPanel;
  }

  public static MadPanel UniqueOrNull()
  {
    if (MadPanel.panels.Count == 1)
      return MadPanel.panels[0];
    UnityEngine.Object[] objectsOfType = UnityEngine.Object.FindObjectsOfType(typeof (MadPanel));
    return objectsOfType.Length == 1 ? objectsOfType[0] as MadPanel : (MadPanel) null;
  }

  public static MadPanel[] All() => MadPanel.panels.ToArray();

  public delegate void Event1<T>(T t);

  public enum RenderMode
  {
    Legacy,
    DepthBased,
  }
}
