// Decompiled with JetBrains decompiler
// Type: LockPickingArcComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using UnityEngine.UI;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class LockPickingArcComponent : MonoBehaviour
{
  public LockPickingAsset asset;
  [SerializeField]
  private Transform TemplateCircle;
  private List<Transform> circles = new List<Transform>();
  private Func<ElementType, Color> getBoardArcColor = new Func<ElementType, Color>(LockPickingArcComponent.ElmtToColorHelper);
  private Func<ElementType, Color> getArcRealColor = new Func<ElementType, Color>(LockPickingArcComponent.ElmtToColorHelper);
  private Func<int, Image> getArcImage;
  private Func<int, Animator> getArcAnimator;
  public int id;
  public int timeLimit;
  public int speed;
  public List<ElementType> elementOrder;

  public void DrawAsset(LockPickingAsset asset)
  {
    this.asset = asset;
    this.Draw();
  }

  public void Awake()
  {
    this.getBoardArcColor = this.MemoizedFunc<ElementType, Color>(new Func<ElementType, Color>(this.ElmtToColorRuntimeHelper));
    this.getArcRealColor = this.MemoizedFunc<ElementType, Color>(new Func<ElementType, Color>(LockPickingArcComponent.ElmtToColorHelper));
  }

  public void SetBoardArcColor(int idx)
  {
    this.getArcImage(idx).color = this.getBoardArcColor(this.asset.Arcs[idx].elementType);
  }

  public void SetArcRealColor(int idx)
  {
    this.getArcImage(idx).color = this.getArcRealColor(this.asset.Arcs[idx].elementType);
  }

  public Color GetBoardArcColor(ElementType e) => this.getBoardArcColor(e);

  public Color GetArcRealColor(ElementType e) => this.getArcRealColor(e);

  private Func<T, K> MemoizedFunc<T, K>(Func<T, K> input)
  {
    Dictionary<T, K> cache = new Dictionary<T, K>();
    return (Func<T, K>) (t =>
    {
      K k;
      if (cache.TryGetValue(t, out k))
        return k;
      cache[t] = input(t);
      return cache[t];
    });
  }

  public void PrepareStatePreview(bool b)
  {
    for (int index = 0; index < this.circles.Count; ++index)
    {
      if (this.asset.Arcs[index].elementType != ElementType.Null)
      {
        if (b)
          this.SetArcRealColor(index);
        else
          this.SetBoardArcColor(index);
      }
    }
  }

  public void Draw()
  {
    if ((UnityEngine.Object) this.asset == (UnityEngine.Object) null)
      return;
    for (int index = 0; index < this.asset.Arcs.Count; ++index)
    {
      LockPickingArc arc = this.asset.Arcs[index];
      Transform transform = UnityEngine.Object.Instantiate<Transform>(this.TemplateCircle, this.transform);
      Image component = transform.GetChild(0).GetComponent<Image>();
      component.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, arc.start);
      component.fillAmount = arc.angle / 360f;
      component.color = this.getBoardArcColor(arc.elementType);
      this.circles.Add(transform);
    }
    this.getArcImage = this.MemoizedFunc<int, Image>((Func<int, Image>) (idx => this.circles[idx].GetChild(0).GetComponent<Image>()));
    this.getArcAnimator = this.MemoizedFunc<int, Animator>((Func<int, Animator>) (idx => this.circles[idx].GetComponent<Animator>()));
    for (int index = 0; index < this.circles.Count; ++index)
      this.getArcAnimator(index).enabled = false;
  }

  public void PlayArcAnim(int idx, string anim)
  {
    if (string.IsNullOrEmpty(anim))
    {
      this.getArcAnimator(idx).Play("SectorIdle");
      this.getArcAnimator(idx).enabled = false;
    }
    else
    {
      this.getArcAnimator(idx).enabled = true;
      this.getArcAnimator(idx).Play(anim);
    }
  }

  public static Color ElmtToColorHelper(ElementType e)
  {
    Color colorHelper;
    switch (e)
    {
      case ElementType.ELMT0:
        Color color1;
        colorHelper = ColorUtility.TryParseHtmlString("#c5d5ff", out color1) ? color1 : Color.white;
        break;
      case ElementType.ELMT1:
        Color color2;
        colorHelper = ColorUtility.TryParseHtmlString("#33b6ff", out color2) ? color2 : Color.white;
        break;
      case ElementType.ELMT2:
        Color color3;
        colorHelper = ColorUtility.TryParseHtmlString("#ffb340", out color3) ? color3 : Color.white;
        break;
      case ElementType.ELMT3:
        Color color4;
        colorHelper = ColorUtility.TryParseHtmlString("#81ffbb", out color4) ? color4 : Color.white;
        break;
      default:
        colorHelper = Color.black;
        break;
    }
    return colorHelper;
  }

  private Color ElmtToColorRuntimeHelper(ElementType e)
  {
    Color colorRuntimeHelper;
    switch (e)
    {
      case ElementType.ELMT0:
        Color color1;
        colorRuntimeHelper = ColorUtility.TryParseHtmlString("#4d4d4d", out color1) ? color1 : Color.white;
        break;
      case ElementType.ELMT1:
        Color color2;
        colorRuntimeHelper = ColorUtility.TryParseHtmlString("#4d4d4d", out color2) ? color2 : Color.white;
        break;
      case ElementType.ELMT2:
        Color color3;
        colorRuntimeHelper = ColorUtility.TryParseHtmlString("#4d4d4d", out color3) ? color3 : Color.white;
        break;
      case ElementType.ELMT3:
        Color color4;
        colorRuntimeHelper = ColorUtility.TryParseHtmlString("#4d4d4d", out color4) ? color4 : Color.white;
        break;
      default:
        colorRuntimeHelper = this.TemplateCircle.GetChild(0).GetComponent<Image>().color;
        break;
    }
    return colorRuntimeHelper;
  }

  public void LoadAsset(int id)
  {
  }

  public void Clear()
  {
    foreach (Component circle in this.circles)
      UnityEngine.Object.Destroy((UnityEngine.Object) circle.gameObject);
    this.circles.Clear();
  }

  public void FromAsset(LockPickingAsset asset)
  {
    this.asset = asset;
    this.id = asset.ID;
    this.timeLimit = asset.TimeLimit;
    this.speed = asset.Speed;
    this.elementOrder = asset.elementOrder.CreateDeepCopy<List<ElementType>>();
  }

  public bool Check()
  {
    if (this.timeLimit <= 0)
    {
      Debug.LogError((object) "倒计时必须大于0");
      return false;
    }
    if (this.speed != 0)
      return true;
    Debug.LogError((object) "速度不能等于0");
    return false;
  }

  public void SaveToAsset(LockPickingAsset asset)
  {
    asset.ID = this.id;
    asset.TimeLimit = this.timeLimit;
    asset.Speed = this.speed;
    asset.Arcs.Clear();
    asset.elementOrder = this.elementOrder.CreateDeepCopy<List<ElementType>>();
    for (int index = 0; index < this.transform.childCount; ++index)
    {
      Transform child = this.transform.GetChild(index);
      if (child.name.Contains("trackCircle"))
      {
        Image component = child.GetChild(0).GetComponent<Image>();
        asset.Arcs.Add(new LockPickingArc()
        {
          start = component.transform.localRotation.eulerAngles.z,
          angle = component.fillAmount * 360f,
          elementType = child.gameObject.GetComponent<LockPickingArcComponent2>().ElementType,
          reverseWhenActivate = child.gameObject.GetComponent<LockPickingArcComponent2>().reverseWhenActivate
        });
      }
    }
  }

  public void GenerateN(int n)
  {
    for (int index = 0; index < n; ++index)
    {
      Transform transform = UnityEngine.Object.Instantiate<Transform>(this.TemplateCircle, this.transform);
      transform.gameObject.AddComponent<LockPickingArcComponent2>();
      Image component = transform.GetChild(0).GetComponent<Image>();
      component.fillAmount = (float) (1.0 / (double) n * 0.66666668653488159);
      component.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, (float) (index * 36));
      component.color = LockPickingArcComponent.ElmtToColorHelper(ElementType.Null);
    }
  }

  public void AddArc()
  {
    UnityEngine.Object.Instantiate<Transform>(this.TemplateCircle, this.transform).gameObject.AddComponent<LockPickingArcComponent2>();
  }

  public void EditorClear()
  {
    this.asset = (LockPickingAsset) null;
    this.elementOrder?.Clear();
    List<Transform> transformList = new List<Transform>();
    for (int index = 0; index < this.transform.childCount; ++index)
    {
      Transform child = this.transform.GetChild(index);
      if (child.name.Contains("trackCircle"))
        transformList.Add(child);
    }
    for (int index = 0; index < transformList.Count; ++index)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) transformList[index].gameObject);
  }
}
