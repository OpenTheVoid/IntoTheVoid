// Decompiled with JetBrains decompiler
// Type: OneTouchDrawLineComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class OneTouchDrawLineComponent : Graphic
{
  public Image line;
  public Image corner;
  public Image head;
  public float halfWidth = 50f;
  private Vector2[] points;
  private Stack<GameObject> tempLinePool = new Stack<GameObject>();
  private Stack<GameObject> usingLines = new Stack<GameObject>();
  private Stack<GameObject> tempCornerPool = new Stack<GameObject>();
  private Stack<GameObject> usingCorners = new Stack<GameObject>();

  private bool UseImage => (Object) this.line != (Object) null;

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    vh.Clear();
    Vector2[] points = this.points;
    if (points == null || points.Length <= 1)
      return;
    this.Draw(vh, this.points);
  }

  public void Init(Color color, float halfWidth)
  {
    this.color = color;
    this.halfWidth = halfWidth;
  }

  private void Draw(VertexHelper vh, params Vector2[] points)
  {
    for (int index = 0; index < points.Length - 1; index += 2)
    {
      UIVertex[] line = this.CreateLine(points[index], points[index + 1]);
      vh.AddUIVertexQuad(line);
    }
  }

  public void Clear() => this.points = (Vector2[]) null;

  public void SetPoints(params float[] _points)
  {
    this.points = new Vector2[_points.Length / 2];
    for (int index = 0; index < _points.Length; index += 2)
      this.points[index / 2] = new Vector2(_points[index], _points[index + 1]);
    if (this.points.Length > 2)
    {
      List<Vector2> vector2List1 = new List<Vector2>();
      vector2List1.Add(this.points[0]);
      vector2List1.Add(this.points[1]);
      Vector2 vector2_1 = (this.points[1] - this.points[0]).normalized;
      Vector2 vector2_2;
      for (int index = 2; index < this.points.Length - 1; index += 2)
      {
        if (this.points[index] == this.points[index - 1])
        {
          vector2_2 = this.points[index + 1] - this.points[index];
          Vector2 normalized = vector2_2.normalized;
          if (vector2_1 != normalized)
          {
            vector2List1.Add(this.points[index]);
            vector2List1.Add(this.points[index + 1]);
            vector2_1 = normalized;
          }
          else
          {
            List<Vector2> vector2List2 = vector2List1;
            vector2List2[vector2List2.Count - 1] = this.points[index + 1];
          }
        }
        else
        {
          vector2List1.Add(this.points[index]);
          vector2List1.Add(this.points[index + 1]);
          vector2_2 = this.points[index + 1] - this.points[index];
          vector2_1 = vector2_2.normalized;
        }
      }
      this.points = vector2List1.ToArray();
    }
    if (this.UseImage)
      this.DrawByImage();
    else
      this.SetVerticesDirty();
  }

  public void Dispose()
  {
    this.Clear();
    if (!this.UseImage)
      return;
    this.RecycleLines();
    this.RecycleCorners();
  }

  protected override void OnEnable()
  {
    if ((Object) this.head != (Object) null)
      this.head.CustomActive(false);
    this.SetAllDirty();
  }

  private void DrawByImage()
  {
    if (this.points.Length == 0)
      this.head.CustomActive(false);
    else
      this.head.CustomActive(true);
    this.RecycleLines();
    this.RecycleCorners();
    for (int index = 0; index < this.points.Length - 1; index += 2)
    {
      this.CreateLineByImage(this.points[index], this.points[index + 1]);
      int num = this.points.Length - 2;
    }
    Vector2 vector2_1;
    for (int index = 0; index < this.points.Length - 1; index += 2)
    {
      if (index < this.points.Length - 3)
      {
        vector2_1 = this.points[index + 1] - this.points[index];
        Vector2 normalized1 = vector2_1.normalized;
        vector2_1 = this.points[index + 3] - this.points[index + 1];
        Vector2 normalized2 = vector2_1.normalized;
        if (normalized1 != normalized2)
        {
          if (normalized1 == Vector2.right && normalized2 == Vector2.up)
            this.CreateCornerByImage(this.points[index + 1], Vector2.up);
          if (normalized1 == Vector2.right && normalized2 == Vector2.down)
            this.CreateCornerByImage(this.points[index + 1], Vector2.left);
          if (normalized1 == Vector2.up && normalized2 == Vector2.right)
            this.CreateCornerByImage(this.points[index + 1], Vector2.down);
          if (normalized1 == Vector2.up && normalized2 == Vector2.left)
            this.CreateCornerByImage(this.points[index + 1], Vector2.left);
          if (normalized1 == Vector2.left && normalized2 == Vector2.up)
            this.CreateCornerByImage(this.points[index + 1], Vector2.right);
          if (normalized1 == Vector2.left && normalized2 == Vector2.down)
            this.CreateCornerByImage(this.points[index + 1], Vector2.down);
          if (normalized1 == Vector2.down && normalized2 == Vector2.left)
            this.CreateCornerByImage(this.points[index + 1], Vector2.up);
          if (normalized1 == Vector2.down && normalized2 == Vector2.right)
            this.CreateCornerByImage(this.points[index + 1], Vector2.right);
        }
      }
      int num = this.points.Length - 2;
    }
    if (this.points.Length < 2)
      return;
    Vector2[] points1 = this.points;
    Vector2 vector2_2 = points1[points1.Length - 1];
    Vector2[] points2 = this.points;
    Vector2 vector2_3 = points2[points2.Length - 2];
    vector2_1 = vector2_2 - vector2_3;
    Vector2 normalized = vector2_1.normalized;
    if (this.points.Length >= 4)
    {
      Vector2[] points3 = this.points;
      Vector2 vector2_4 = points3[points3.Length - 3];
      Vector2[] points4 = this.points;
      Vector2 vector2_5 = points4[points4.Length - 4];
      vector2_1 = vector2_4 - vector2_5;
      if (!(vector2_1.normalized == -normalized))
        this.head.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, Vector2.SignedAngle(Vector2.up, normalized));
    }
    else
      this.head.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, Vector2.SignedAngle(Vector2.up, normalized));
    Transform transform = this.head.transform;
    Vector2[] points5 = this.points;
    Vector3 vector3 = (Vector3) points5[points5.Length - 1];
    transform.localPosition = vector3;
  }

  private void CreateCornerByImage(Vector2 pos, Vector2 dir)
  {
    GameObject gameObject = this.tempCornerPool.Count <= 0 ? Object.Instantiate<GameObject>(this.corner.gameObject, this.transform) : this.tempCornerPool.Pop();
    if (!((Object) this.corner != (Object) null))
      return;
    gameObject.transform.localPosition = (Vector3) pos;
    gameObject.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, Vector2.SignedAngle(Vector2.up, dir));
    gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
    gameObject.SetActive(true);
    Animator component = gameObject.GetComponent<Animator>();
    component.Play("Idle");
    component.keepAnimatorStateOnDisable = true;
    this.usingCorners.Push(gameObject);
  }

  public void PlayImageLineAnim(string animName)
  {
    foreach (GameObject usingCorner in this.usingCorners)
      usingCorner.GetComponent<Animator>().Play(animName);
    foreach (GameObject usingLine in this.usingLines)
      usingLine.GetComponent<Animator>().Play(animName);
  }

  private void CreateLineByImage(Vector2 start, Vector2 end)
  {
    Vector2 normalized = (end - start).normalized;
    Vector2 vector2 = new Vector2(normalized.y, -normalized.x);
    GameObject gameObject = this.tempLinePool.Count <= 0 ? Object.Instantiate<GameObject>(this.line.gameObject, this.transform) : this.tempLinePool.Pop();
    gameObject.transform.localPosition = (Vector3) ((end + start) / 2f);
    gameObject.transform.localRotation = (double) math.abs(end.x - start.x) <= 1.0 ? Quaternion.Euler(0.0f, 0.0f, Vector2.SignedAngle(Vector2.up, normalized)) : Quaternion.Euler(0.0f, 0.0f, Vector2.SignedAngle(Vector2.up, normalized));
    float num = this.halfWidth * 2f;
    if ((Object) this.corner != (Object) null)
    {
      float x = this.corner.rectTransform.sizeDelta.x;
      gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(x, (end - start).magnitude);
    }
    else
      gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(this.halfWidth * 2f, (end - start).magnitude);
    gameObject.SetActive(true);
    Animator component = gameObject.GetComponent<Animator>();
    component.Play("Idle");
    component.keepAnimatorStateOnDisable = true;
    this.usingLines.Push(gameObject);
  }

  private void RecycleLines()
  {
    foreach (GameObject usingLine in this.usingLines)
    {
      usingLine.SetActive(false);
      this.tempLinePool.Push(usingLine);
    }
    this.usingLines.Clear();
  }

  private void RecycleCorners()
  {
    foreach (GameObject usingCorner in this.usingCorners)
    {
      usingCorner.SetActive(false);
      this.tempCornerPool.Push(usingCorner);
    }
    this.usingCorners.Clear();
  }

  private UIVertex[] CreateLine(Vector2 start, Vector2 end)
  {
    UIVertex[] line = new UIVertex[4];
    for (int index = 0; index < 4; ++index)
    {
      UIVertex simpleVert = UIVertex.simpleVert with
      {
        color = (Color32) this.color
      };
      line[index] = simpleVert;
    }
    Vector2 normalized = (end - start).normalized;
    Vector2 vector2 = new Vector2(normalized.y, -normalized.x);
    line[0].position = (Vector3) (start + vector2 * this.halfWidth - normalized * this.halfWidth);
    line[1].position = (Vector3) (start - vector2 * this.halfWidth - normalized * this.halfWidth);
    line[2].position = (Vector3) (end - vector2 * this.halfWidth + normalized * this.halfWidth);
    line[3].position = (Vector3) (end + vector2 * this.halfWidth + normalized * this.halfWidth);
    return line;
  }
}
