// Decompiled with JetBrains decompiler
// Type: AFX_SkinRandomLight
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
public class AFX_SkinRandomLight : MonoBehaviour
{
  [Header("······全身电弧功能········")]
  [Space(21f)]
  [Header("角色蒙皮（将角色的所有身体部件添加到这里）")]
  public SkinnedMeshRenderer[] skinneds;
  [Header("闪电本体特效（line组件,数量将决定闪电数量）")]
  public LineRenderer[] lines = new LineRenderer[6];
  [Header("闪电精度（line段数）")]
  [Range(5f, 500f)]
  public int lightaccuracy = 50;
  private int lightshuliang = 6;
  [Header("闪电坐标刷新时间间隔")]
  public Vector2 shuaxinrange = new Vector2(0.1f, 0.25f);
  private float[] lightlife = new float[6];
  private float[] lighttime = new float[6];
  private Vector3[] vertexPositions;
  private Vector3[] vertexDir;
  private Vector3[] startpos = new Vector3[6];
  private Vector3[] endpos = new Vector3[6];
  private Vector3[] startdirs = new Vector3[6];
  private Vector3[] enddirs = new Vector3[6];
  private int[] randomStartpos = new int[6];
  private int[] randomEndpos = new int[6];
  [Header("闪电隆起高度")]
  public float height = 1f;
  [Header("闪电隆起高度依据电弧头尾距离决定，定义它在多大距离下达到最大高度")]
  public float distanceRange = 2.1f;
  [Header("电弧最大连接距离 （可以调整此值 来限制闪电的起始点和结束点的最大距离，（米））")]
  public float maxdis = 0.6f;
  [Space(21f)]
  [Header("调整这个曲线 决定闪电高度依据电弧头尾距离 变高的趋势（默认近低远高）")]
  public AnimationCurve curvelightGaodu = new AnimationCurve();
  [Header("闪电在生命过程中隆起（调整曲线，让闪电的隆起高度在生命中有变化）")]
  public AnimationCurve curvelightLifeGaodu = new AnimationCurve();
  [Space(31f)]
  [Header("`````````````````````````````````````````````````````````````````")]
  [Header("击打地面的闪电")]
  public bool isdm;
  [Space(11f)]
  [Header("闪电打击 范围区间")]
  public float lightingRangeXZ = 1.5f;
  [Header("连地闪电（line组件,数量将决定闪电数量）")]
  public LineRenderer[] dmlines = new LineRenderer[0];
  [Header("闪电打击 打击位置的特效 （粒子生命不要高于打击间隔）")]
  public Transform[] attackfx = new Transform[4];
  [Header("闪电击打位置刷新时间间隔")]
  public Vector2 shuaxinrange1 = new Vector2(0.12f, 0.25f);
  private float[] lightlife1 = new float[4];
  private float[] lighttime1 = new float[4];
  private int[] suijidingdian = new int[4];
  private Vector3[] startpos1 = new Vector3[6];
  private Vector3[] endpos1 = new Vector3[6];
  [Header("闪电精度（line段数）")]
  [Range(5f, 500f)]
  public int lightaccuracy1 = 50;
  [Header("闪电形态（近距离时）")]
  public AnimationCurve dmlinecurve = new AnimationCurve();
  [Header("闪电形态（远距离时）")]
  public AnimationCurve dmlinecurve1 = new AnimationCurve();
  [Header("最大距离 （闪电长度达到此距离时切换到远距离的闪电形态）")]
  public float maxdis1 = 3f;
  [Space(11f)]
  [Header("地面的位置（如果指定一个物体 将认为此物体的高度就是地面）")]
  public Transform dmgo;
  [Header("不指定地面物体的话，则需要指定一个世界坐标的位置 告诉我这个高度是地面")]
  public Vector3 dmpositoon = new Vector3(0.0f, 0.0f, 0.0f);
  private Mesh Meshaa;
  private float startdisend;
  private float ddd;
  private float gaodu;
  private float gm = 1f;
  private float dd;
  private float dis;

  public void UpdateLineCount(int count)
  {
    this.lightshuliang = count;
    this.curvelightGaodu.keys = new Keyframe[2]
    {
      new Keyframe(0.0f, 0.0f),
      new Keyframe(1f, 1f)
    };
    this.curvelightLifeGaodu.keys = new Keyframe[2]
    {
      new Keyframe(0.0f, 0.4f),
      new Keyframe(1f, 1f)
    };
    this.startpos = new Vector3[this.lightshuliang];
    this.endpos = new Vector3[this.lightshuliang];
    this.startdirs = new Vector3[this.lightshuliang];
    this.enddirs = new Vector3[this.lightshuliang];
    this.lightlife = new float[this.lightshuliang];
    this.lines = new LineRenderer[count];
    for (int index = 0; index < this.lightlife.Length; ++index)
      this.lightlife[index] = Random.Range(this.shuaxinrange.x, this.shuaxinrange.y);
    this.dmlinecurve.keys = new Keyframe[3]
    {
      new Keyframe(0.0f, 0.0f),
      new Keyframe(0.5f, 1f),
      new Keyframe(1f, 0.0f)
    };
    this.dmlinecurve1.keys = new Keyframe[3]
    {
      new Keyframe(0.0f, 0.0f),
      new Keyframe(0.5f, -1f),
      new Keyframe(1f, 0.0f)
    };
  }

  private void Reset()
  {
    this.lightshuliang = 6;
    this.curvelightGaodu.keys = new Keyframe[2]
    {
      new Keyframe(0.0f, 0.0f),
      new Keyframe(1f, 1f)
    };
    this.curvelightLifeGaodu.keys = new Keyframe[2]
    {
      new Keyframe(0.0f, 0.4f),
      new Keyframe(1f, 1f)
    };
    this.startpos = new Vector3[this.lightshuliang];
    this.endpos = new Vector3[this.lightshuliang];
    this.startdirs = new Vector3[this.lightshuliang];
    this.enddirs = new Vector3[this.lightshuliang];
    this.lightlife = new float[this.lightshuliang];
    this.lines = new LineRenderer[6];
    for (int index = 0; index < this.lightlife.Length; ++index)
      this.lightlife[index] = Random.Range(this.shuaxinrange.x, this.shuaxinrange.y);
    this.dmlinecurve.keys = new Keyframe[3]
    {
      new Keyframe(0.0f, 0.0f),
      new Keyframe(0.5f, 1f),
      new Keyframe(1f, 0.0f)
    };
    this.dmlinecurve1.keys = new Keyframe[3]
    {
      new Keyframe(0.0f, 0.0f),
      new Keyframe(0.5f, -1f),
      new Keyframe(1f, 0.0f)
    };
  }

  private void OnEnable()
  {
    this.Meshaa = new Mesh();
    this.lightshuliang = this.lines.Length;
    this.startpos = new Vector3[this.lightshuliang];
    this.endpos = new Vector3[this.lightshuliang];
    this.startdirs = new Vector3[this.lightshuliang];
    this.enddirs = new Vector3[this.lightshuliang];
    this.lightlife = new float[this.lightshuliang];
    this.lighttime = new float[this.lightshuliang];
    this.randomStartpos = new int[this.lightshuliang];
    this.randomEndpos = new int[this.lightshuliang];
    this.lightlife1 = new float[this.dmlines.Length];
    this.lighttime1 = new float[this.dmlines.Length];
    this.suijidingdian = new int[this.dmlines.Length];
    this.startpos1 = new Vector3[this.dmlines.Length];
    this.endpos1 = new Vector3[this.dmlines.Length];
    this.MyRandomTime0();
    this.MyRandomTime1();
  }

  private void OnDisable()
  {
  }

  private void Update()
  {
    if (this.lines.Length < 1)
      return;
    this.vertexPositions = new Vector3[0];
    this.vertexDir = new Vector3[0];
    for (int index = 0; index < this.skinneds.Length; ++index)
    {
      this.skinneds[index].BakeMesh(this.Meshaa);
      this.vertexPositions = ((IEnumerable<Vector3>) this.vertexPositions).Concat<Vector3>((IEnumerable<Vector3>) this.Meshaa.vertices).ToArray<Vector3>();
      this.vertexDir = ((IEnumerable<Vector3>) this.vertexDir).Concat<Vector3>((IEnumerable<Vector3>) this.Meshaa.normals).ToArray<Vector3>();
    }
    for (int index1 = 0; index1 < this.lightshuliang; ++index1)
    {
      if (this.startpos.Length > index1 && this.endpos.Length > index1 && this.startdirs.Length > index1 && this.enddirs.Length > index1 && this.lightlife.Length > index1 && this.lighttime.Length > index1 && this.randomStartpos.Length > index1 && this.randomEndpos.Length > index1)
      {
        if ((double) this.lighttime[index1] <= (double) this.lightlife[index1])
        {
          this.lighttime[index1] += Time.deltaTime;
          this.vertexPositions[this.randomStartpos[index1]] = this.transform.TransformPoint(this.vertexPositions[this.randomStartpos[index1]]);
          this.startpos[index1] = this.vertexPositions[this.randomStartpos[index1]];
          this.startdirs[index1] = this.vertexDir[this.randomStartpos[index1]];
          this.vertexPositions[this.randomEndpos[index1]] = this.transform.TransformPoint(this.vertexPositions[this.randomEndpos[index1]]);
          this.endpos[index1] = this.vertexPositions[this.randomEndpos[index1]];
          this.enddirs[index1] = this.vertexDir[this.randomEndpos[index1]];
          if ((double) Vector3.Distance(this.startpos[index1], this.endpos[index1]) > (double) this.maxdis * 1.5)
            this.endpos[index1] = new Vector3(this.startpos[index1].x, this.startpos[index1].y, this.startpos[index1].z);
          if (this.lines.Length > index1 && (Object) this.lines[index1] != (Object) null)
          {
            this.lines[index1].useWorldSpace = true;
            this.lines[index1].positionCount = this.lightaccuracy;
            for (int index2 = 0; index2 < this.lines[index1].positionCount; ++index2)
            {
              this.startdisend = Vector3.Distance(this.startpos[index1], this.endpos[index1]);
              this.ddd = this.startdisend / this.distanceRange;
              this.gaodu = Mathf.Lerp(0.0f, this.height, this.ddd);
              this.gm = 1f;
              this.gm = this.curvelightLifeGaodu.Evaluate(this.lighttime[index1] / this.lightlife[index1]);
              this.gaodu *= this.gm;
              Vector3 vector3_1 = this.startdirs[index1] * this.gaodu;
              Vector3 a = this.startpos[index1] + vector3_1;
              Vector3 vector3_2 = this.enddirs[index1] * this.gaodu;
              Vector3 b = this.endpos[index1] + vector3_2;
              Vector3 controlPoint = Vector3.Lerp(a, b, 0.5f);
              this.dd = (float) index2 / (float) this.lines[index1].positionCount;
              this.lines[index1].SetPosition(index2, AFX_SkinRandomLight.BezierCurve(this.startpos[index1], controlPoint, this.endpos[index1], this.dd));
            }
          }
        }
        else
        {
          this.lighttime[index1] = 0.0f;
          int num = Random.Range(0, this.vertexPositions.Length - 1);
          this.randomStartpos[index1] = num;
          List<int> intList = new List<int>();
          for (int index3 = num; index3 < this.vertexPositions.Length - 11; index3 += 10)
          {
            this.dis = Vector3.Distance(this.vertexPositions[this.randomStartpos[index1]], this.vertexPositions[index3]);
            if ((double) this.dis < (double) this.maxdis)
              intList.Add(index3);
          }
          if (intList.Count >= 2)
          {
            int index4 = Random.Range(0, intList.Count - 1);
            this.randomEndpos[index1] = intList[index4];
          }
          else
            this.randomEndpos[index1] = Random.Range(0, this.vertexPositions.Length - 1);
        }
      }
    }
    if (this.isdm)
    {
      Vector3 position1 = this.gameObject.transform.position;
      RaycastHit hitInfo;
      bool flag = Physics.Linecast(position1, position1 + Vector3.down * 200f, out hitInfo, 134217728 /*0x08000000*/);
      if (flag)
        this.dmgo = hitInfo.transform;
      if (this.dmlines.Length < 1)
        return;
      if ((Object) this.dmgo != (Object) null)
      {
        this.dmpositoon = this.dmgo.position;
        if (flag)
          this.dmpositoon = hitInfo.point;
      }
      for (int index5 = 0; index5 < this.dmlines.Length; ++index5)
      {
        this.dmlines[index5].gameObject.SetActive(true);
        if ((double) this.lighttime1[index5] <= (double) this.lightlife1[index5])
        {
          this.lighttime1[index5] += Time.deltaTime;
          this.vertexPositions[this.suijidingdian[index5]] = this.transform.TransformPoint(this.vertexPositions[this.suijidingdian[index5]]);
          this.startpos1[index5] = this.vertexPositions[this.suijidingdian[index5]];
          if (this.attackfx.Length > index5 && (Object) this.attackfx[index5] != (Object) null)
            this.attackfx[index5].position = this.endpos1[index5];
          if (this.dmlines.Length > index5 && (Object) this.dmlines[index5] != (Object) null)
          {
            this.dmlines[index5].useWorldSpace = true;
            this.dmlines[index5].positionCount = this.lightaccuracy1;
            Vector3 vector3 = new Vector3(this.startpos1[index5].x, this.dmpositoon.y, this.startpos1[index5].z);
            Vector3 normalized = (Vector3.Lerp(this.startpos1[index5], this.endpos1[index5], 0.5f) - vector3).normalized;
            float num1 = Vector3.Distance(this.startpos1[index5], this.endpos1[index5]);
            for (int index6 = 0; index6 < this.dmlines[index5].positionCount; ++index6)
            {
              float num2 = (float) index6 / (float) this.dmlines[index5].positionCount;
              Vector3 position2 = Vector3.Lerp(this.startpos1[index5], this.endpos1[index5], num2) + normalized * Mathf.Lerp(this.dmlinecurve.Evaluate(num2) * this.curvelightLifeGaodu.Evaluate(this.lighttime1[index5] / this.lightlife1[index5]), this.dmlinecurve1.Evaluate(num2) * this.curvelightLifeGaodu.Evaluate(this.lighttime1[index5] / this.lightlife1[index5]), Mathf.Lerp(0.0f, 1f, num1 / this.maxdis1));
              this.dmlines[index5].SetPosition(index6, position2);
            }
          }
        }
        else
        {
          this.lighttime1[index5] = 0.0f;
          int num = Random.Range(0, this.vertexPositions.Length - 1);
          this.suijidingdian[index5] = num;
          this.endpos1[index5] = new Vector3(Random.Range(this.transform.position.x - this.lightingRangeXZ, this.transform.position.x + this.lightingRangeXZ), this.dmpositoon.y, Random.Range(this.transform.position.z - this.lightingRangeXZ, this.transform.position.z + this.lightingRangeXZ));
          if (this.attackfx.Length > index5 && (Object) this.attackfx[index5] != (Object) null)
          {
            this.attackfx[index5].gameObject.SetActive(false);
            this.attackfx[index5].position = this.endpos1[index5];
            this.attackfx[index5].gameObject.SetActive(true);
          }
        }
      }
    }
    else
    {
      if (this.dmlines.Length < 1)
        return;
      for (int index = 0; index < this.dmlines.Length; ++index)
        this.dmlines[index].gameObject.SetActive(false);
    }
  }

  public void MyRandomTime0()
  {
    for (int index = 0; index < this.lightlife.Length; ++index)
      this.lightlife[index] = Random.Range(this.shuaxinrange.x, this.shuaxinrange.y);
  }

  public void MyRandomTime1()
  {
    for (int index = 0; index < this.lightlife1.Length; ++index)
      this.lightlife1[index] = Random.Range(this.shuaxinrange1.x, this.shuaxinrange1.y);
  }

  public static Vector3 BezierCurve(
    Vector3 startPoint,
    Vector3 controlPoint,
    Vector3 endPoint,
    float t)
  {
    t = Mathf.Clamp01(t);
    float num1 = 1f - t;
    float num2 = t * t;
    return num1 * num1 * startPoint + 2f * num1 * t * controlPoint + num2 * endPoint;
  }
}
