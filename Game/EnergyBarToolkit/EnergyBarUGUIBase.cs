// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.EnergyBarUGUIBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace EnergyBarToolkit;

public abstract class EnergyBarUGUIBase : EnergyBarBase
{
  public List<EnergyBarUGUIBase.SpriteTex> spritesBackground = new List<EnergyBarUGUIBase.SpriteTex>();
  public List<EnergyBarUGUIBase.SpriteTex> spritesForeground = new List<EnergyBarUGUIBase.SpriteTex>();
  public Text label;
  public bool labelInheritOpacity;
  public EnergyBarUGUIBase.SpriteTex effectBurnSprite;
  public bool debugMode;
  [SerializeField]
  protected List<GameObject> createdChildren = new List<GameObject>(32 /*0x20*/);
  [SerializeField]
  protected List<EnergyBarUGUIBase.SpriteBind> backgroundBinds = new List<EnergyBarUGUIBase.SpriteBind>(16 /*0x10*/);
  [SerializeField]
  protected List<EnergyBarUGUIBase.SpriteBind> foregroundBinds = new List<EnergyBarUGUIBase.SpriteBind>(16 /*0x10*/);
  protected RectTransform rectTransform;

  public override Rect DrawAreaRect => new Rect();

  public abstract void SetNativeSize();

  public abstract void Rebuild();

  protected override void OnEnable()
  {
    base.OnEnable();
    this.rectTransform = this.GetComponent<RectTransform>();
  }

  protected override void Update()
  {
    base.Update();
    this.UpdateLabel();
    this.UpdateBackgroundForegroundColor();
    if (!Application.isEditor)
      return;
    this.UpdateDebugMode(this.debugMode);
  }

  private void UpdateBackgroundForegroundColor()
  {
    this.UpdateColor(this.backgroundBinds, this.spritesBackground);
    this.UpdateColor(this.foregroundBinds, this.spritesForeground);
  }

  private void UpdateColor(
    List<EnergyBarUGUIBase.SpriteBind> binds,
    List<EnergyBarUGUIBase.SpriteTex> sprites)
  {
    for (int index1 = 0; index1 < binds.Count; ++index1)
    {
      EnergyBarUGUIBase.SpriteBind bind = binds[index1];
      Image image = bind.image;
      int index2 = bind.index;
      if (sprites.Count > index2 && (UnityEngine.Object) image != (UnityEngine.Object) null)
      {
        EnergyBarUGUIBase.SpriteTex sprite = sprites[index2];
        image.color = this.ComputeColor(sprite.color);
      }
    }
  }

  private void UpdateLabel()
  {
    if (!((UnityEngine.Object) this.label != (UnityEngine.Object) null))
      return;
    this.label.text = this.LabelFormatResolve(this.labelFormat);
    if (!this.labelInheritOpacity)
      return;
    this.label.color = new Color(this.label.color.r, this.label.color.g, this.label.color.b, this.opacity);
  }

  protected void BuildBackgroundImages()
  {
    this.BuildImagesFromList(this.spritesBackground, "bg_", ref this.backgroundBinds);
  }

  protected void BuildForegroundImages()
  {
    this.BuildImagesFromList(this.spritesForeground, "fg_", ref this.foregroundBinds);
  }

  private void BuildImagesFromList(
    List<EnergyBarUGUIBase.SpriteTex> sprites,
    string prefix,
    ref List<EnergyBarUGUIBase.SpriteBind> store)
  {
    for (int index = 0; index < sprites.Count; ++index)
    {
      EnergyBarUGUIBase.SpriteTex sprite1 = sprites[index];
      Sprite sprite2 = sprite1.sprite;
      if (!((UnityEngine.Object) sprite2 == (UnityEngine.Object) null))
      {
        Image child = this.CreateChild<Image>(prefix + (index + 1).ToString());
        child.sprite = sprite2;
        child.material = sprite1.material;
        child.SetNativeSize();
        child.type = this.GetImageType();
        child.color = sprite1.color;
        store.Add(new EnergyBarUGUIBase.SpriteBind(child, index));
      }
    }
  }

  protected virtual Image.Type GetImageType() => Image.Type.Simple;

  protected T GetChild<T>(string childName, Transform parent) where T : Component
  {
    T child = EnergyBarUGUIBase.GetChild<T>(parent, "generated_" + childName);
    this.createdChildren.Add(child.gameObject);
    this.ApplyDebugMode(child.gameObject, this.debugMode);
    return child;
  }

  public static T GetChild<T>(Transform parent, string name, bool disabled = false) where T : Component
  {
    Transform transform = parent.transform.Find(name);
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      return EnergyBarUGUIBase.CreateChild<T>(parent, name, disabled);
    GameObject gameObject = transform.gameObject;
    if (disabled)
      MadGameObject.SetActive(gameObject, false);
    else
      MadGameObject.SetActive(gameObject, true);
    gameObject.transform.SetParent(parent);
    gameObject.transform.localRotation = Quaternion.identity;
    gameObject.transform.localScale = Vector3.one;
    gameObject.transform.localPosition = Vector3.zero;
    T child = gameObject.GetComponent<T>();
    if ((UnityEngine.Object) child == (UnityEngine.Object) null)
      child = gameObject.AddComponent<T>();
    if (MadTransform.registerUndo)
      MadUndo.RegisterCreatedObjectUndo((UnityEngine.Object) gameObject, "Created " + name);
    return child;
  }

  protected T CreateChild<T>(string childName) where T : Component
  {
    return this.GetChild<T>(childName, this.transform);
  }

  protected T CreateChild<T>(string childName, Transform parent) where T : Component
  {
    T child = EnergyBarUGUIBase.CreateChild<T>(parent, "generated_" + childName);
    this.createdChildren.Add(child.gameObject);
    this.SetAsLastGenerated(child.transform);
    this.ApplyDebugMode(child.gameObject, this.debugMode);
    return child;
  }

  public static T CreateChild<T>(Transform parent, string name, bool disabled = false) where T : Component
  {
    GameObject go;
    if (parent is RectTransform)
      go = new GameObject(name, new System.Type[1]
      {
        typeof (RectTransform)
      });
    else
      go = new GameObject(name);
    if (disabled)
      MadGameObject.SetActive(go, false);
    go.transform.SetParent(parent);
    go.transform.localRotation = Quaternion.identity;
    go.transform.localScale = Vector3.one;
    go.transform.localPosition = Vector3.zero;
    T child = go.GetComponent<T>();
    if ((UnityEngine.Object) child == (UnityEngine.Object) null)
      child = go.AddComponent<T>();
    if (MadTransform.registerUndo)
      MadUndo.RegisterCreatedObjectUndo((UnityEngine.Object) go, "Created " + name);
    return child;
  }

  private void SetAsLastGenerated(Transform child)
  {
    int index = this.NonGeneratedLowestIndex();
    if (index != -1)
      child.SetSiblingIndex(index);
    else
      child.SetAsLastSibling();
  }

  private int NonGeneratedLowestIndex()
  {
    int b = int.MaxValue;
    for (int index = 0; index < this.transform.childCount; ++index)
    {
      Transform child = this.transform.GetChild(index);
      if (!this.IsGenerated(child))
        b = Mathf.Min(child.GetSiblingIndex(), b);
    }
    return b == int.MaxValue ? -1 : b;
  }

  private bool IsGenerated(Transform child) => child.name.StartsWith("generated_");

  protected void RemoveCreatedChildren()
  {
    if (!Application.isPlaying)
    {
      for (int index = 0; index < this.createdChildren.Count; ++index)
        MadGameObjectDestroy.SafeDestroy((UnityEngine.Object) this.createdChildren[index]);
      List<Transform> children = MadTransform.FindChildren<Transform>(this.transform, (MadTransform.Predicate<Transform>) (c => c.name.StartsWith("generated_")), 0);
      for (int index = 0; index < children.Count; ++index)
        MadGameObjectDestroy.SafeDestroy((UnityEngine.Object) children[index].gameObject);
    }
    else
    {
      if (this.createdChildren != null)
      {
        for (int index = 0; index < this.createdChildren.Count; ++index)
        {
          if (!((UnityEngine.Object) this.createdChildren[index] == (UnityEngine.Object) null) && !((UnityEngine.Object) this.createdChildren[index].transform == (UnityEngine.Object) null))
            MadGameObject.SetActive(this.createdChildren[index], false);
        }
      }
      List<Transform> children = MadTransform.FindChildren<Transform>(this.transform, (MadTransform.Predicate<Transform>) (c => c.name.StartsWith("generated_")), 0);
      for (int index = 0; index < children.Count; ++index)
        MadGameObject.SetActive(children[index].gameObject, false);
    }
    this.createdChildren.Clear();
    this.backgroundBinds.Clear();
    this.foregroundBinds.Clear();
  }

  protected void SetSize(RectTransform rt, float w, float h) => this.SetSize(rt, new Vector2(w, h));

  protected void SetSize(RectTransform rt, Vector2 size)
  {
    Rect rect = rt.rect;
    if (!Mathf.Approximately(rect.width, size.x))
      rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
    if (Mathf.Approximately(rect.height, size.y))
      return;
    rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
  }

  protected override bool IsVisible()
  {
    if (!base.IsVisible())
      return false;
    Rect rect = this.rectTransform.rect;
    if ((double) rect.size.x > 0.0)
    {
      rect = this.rectTransform.rect;
      if ((double) rect.size.y > 0.0)
        return true;
    }
    return false;
  }

  protected void MoveLabelToTop()
  {
    if ((UnityEngine.Object) this.label == (UnityEngine.Object) null || !((UnityEngine.Object) this.label.transform.parent == (UnityEngine.Object) this.transform))
      return;
    this.label.transform.SetAsLastSibling();
  }

  private void UpdateDebugMode(bool value)
  {
    for (int index = 0; index < this.createdChildren.Count; ++index)
    {
      GameObject createdChild = this.createdChildren[index];
      if ((UnityEngine.Object) createdChild != (UnityEngine.Object) null)
        this.ApplyDebugMode(createdChild.gameObject, value);
    }
  }

  private void ApplyDebugMode(GameObject gameObject, bool enabled)
  {
    gameObject.hideFlags = enabled ? HideFlags.None : HideFlags.None;
  }

  public void GetRectTransform() => this.rectTransform = this.GetComponent<RectTransform>();

  [Serializable]
  public class SpriteTex : EnergyBarBase.AbstractTex
  {
    public Sprite sprite;
    public Material material;

    public SpriteTex()
    {
    }

    public SpriteTex(Sprite sprite) => this.sprite = sprite;

    public override int GetHashCode()
    {
      return MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(37, (UnityEngine.Object) this.sprite != (UnityEngine.Object) null ? this.sprite.GetInstanceID() : 0), (UnityEngine.Object) this.material != (UnityEngine.Object) null ? this.material.GetInstanceID() : 0), (Vector4) this.color);
    }
  }

  [Serializable]
  public class SpriteBind
  {
    public Image image;
    public int index;

    public SpriteBind(Image image, int index)
    {
      this.image = image;
      this.index = index;
    }
  }
}
