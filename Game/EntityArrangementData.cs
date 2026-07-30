// Decompiled with JetBrains decompiler
// Type: EntityArrangementData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

#nullable disable
[Serializable]
public class EntityArrangementData
{
  public string showName;
  [OdinSerialize]
  public EntityArrangementData.Info[] Entities;
  private GameObject Parent;
  private GameObject[] children;

  public void Save()
  {
    GameObject parent;
    if (this.CheckRoot(out parent))
      return;
    bool flag = false;
    int childCount1 = parent.transform.childCount;
    for (int index = 0; index < childCount1; ++index)
    {
      if (parent.transform.GetChild(index).name.Contains("Group"))
      {
        flag = true;
        break;
      }
    }
    if (flag)
    {
      List<EntityArrangementData.Info> infoList = new List<EntityArrangementData.Info>();
      for (int index1 = 0; index1 < childCount1; ++index1)
      {
        Transform child1 = parent.transform.GetChild(index1);
        if (!child1.name.Contains("Group"))
        {
          int index2 = int.Parse(child1.name);
          EntityArrangementData.Info info = new EntityArrangementData.Info();
          info.GroupName = "";
          info.Position = child1.position;
          info.eulerAngles = child1.eulerAngles;
          info.Scale = child1.localScale;
          if (index2 >= this.Entities.Length)
          {
            info.delayTimer = 0.0f;
            info.ValArray = (float[]) null;
          }
          else
          {
            info.delayTimer = this.Entities[index2].delayTimer;
            info.ValArray = this.Entities[index1].ValArray;
          }
          infoList.Add(info);
        }
        else
        {
          int childCount2 = child1.childCount;
          for (int index3 = 0; index3 < childCount2; ++index3)
          {
            Transform child2 = child1.transform.GetChild(index3);
            int index4 = int.Parse(child2.name);
            EntityArrangementData.Info info = new EntityArrangementData.Info();
            info.GroupName = child1.name;
            info.Position = child2.position;
            info.eulerAngles = child2.eulerAngles;
            info.Scale = child2.localScale;
            if (index4 >= this.Entities.Length)
            {
              info.delayTimer = 0.0f;
              info.ValArray = (float[]) null;
            }
            else
            {
              info.delayTimer = this.Entities[index4].delayTimer;
              info.ValArray = this.Entities[index1].ValArray;
            }
            infoList.Add(info);
          }
        }
      }
      this.Entities = infoList.ToArray();
    }
    else
      this.Entities = this.NewEntities(childCount1, parent);
  }

  private EntityArrangementData.Info[] NewEntities(int childCount, GameObject parent)
  {
    EntityArrangementData.Info[] infoArray = new EntityArrangementData.Info[childCount];
    for (int index = 0; index < childCount; ++index)
    {
      Transform child = parent.transform.GetChild(index);
      if ((UnityEngine.Object) child == (UnityEngine.Object) null)
      {
        Debug.LogError((object) $"缺少子物体{index}");
      }
      else
      {
        if (infoArray[index] == null)
          infoArray[index] = new EntityArrangementData.Info();
        infoArray[index].Position = child.position;
        infoArray[index].eulerAngles = child.eulerAngles;
        infoArray[index].Scale = child.localScale;
        infoArray[index].delayTimer = index >= this.Entities.Length ? 0.0f : this.Entities[index].delayTimer;
        infoArray[index].ValArray = this.Entities[index].ValArray;
      }
    }
    return infoArray;
  }

  private bool CheckRoot(out GameObject parent)
  {
    parent = GameObject.Find(this.showName);
    return (UnityEngine.Object) parent == (UnityEngine.Object) null;
  }

  public void SetTimer(Transform[] selectTransforms, float timer)
  {
    foreach (UnityEngine.Object selectTransform in selectTransforms)
      this.Entities[int.Parse(selectTransform.name)].delayTimer = timer;
  }

  public void SetIncreasingTimer(Transform[] selectTransforms, float timer)
  {
    IOrderedEnumerable<Transform> source = ((IEnumerable<Transform>) selectTransforms).OrderBy<Transform, int>((Func<Transform, int>) (t1 => int.Parse(t1.name)));
    float delayTimer = this.Entities[int.Parse(source.First<Transform>().name)].delayTimer;
    foreach (UnityEngine.Object @object in (IEnumerable<Transform>) source)
    {
      this.Entities[int.Parse(@object.name)].delayTimer = delayTimer;
      delayTimer += timer;
    }
  }

  public GameObject[] PreView()
  {
    this.CreateRoot();
    this.CreateChild(false);
    return this.children;
  }

  public GameObject[] Play()
  {
    this.CreateRoot();
    this.CreateChild(true);
    return this.children;
  }

  private void CreateRoot()
  {
    if ((UnityEngine.Object) this.Parent == (UnityEngine.Object) null)
      this.Parent = GameObject.Find(this.showName);
    if (!((UnityEngine.Object) this.Parent == (UnityEngine.Object) null))
      return;
    this.Parent = new GameObject();
    this.Parent.name = this.showName;
  }

  private void CreateChild(bool delay)
  {
    try
    {
      if ((UnityEngine.Object) this.Parent == (UnityEngine.Object) null || this.Entities == null)
      {
        LogManager.LogError($"Parent或Entities为空: Parent={this.Parent}, Entities={this.Entities}");
      }
      else
      {
        for (int index = this.Parent.transform.childCount - 1; index >= 0; --index)
        {
          Transform child = this.Parent.transform.GetChild(index);
          if ((UnityEngine.Object) child != (UnityEngine.Object) null)
            UnityEngine.Object.DestroyImmediate((UnityEngine.Object) child.gameObject);
        }
        this.children = new GameObject[this.Entities.Length];
        for (int i = 0; i < this.Entities.Length; ++i)
        {
          EntityArrangementData.Info entity = this.Entities[i];
          if (entity != null)
          {
            try
            {
              if (string.IsNullOrEmpty(entity.GroupName))
              {
                this.CreateChild(i, entity, this.Parent.transform);
              }
              else
              {
                Transform transform = this.Parent.transform.Find(entity.GroupName);
                if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
                {
                  transform = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
                  transform.transform.SetParent(this.Parent.transform);
                  transform.name = entity.GroupName.ToString();
                  transform.transform.localPosition = Vector3.zero;
                }
                if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
                  this.CreateChild(i, entity, transform.transform);
              }
            }
            catch (Exception ex)
            {
              LogManager.LogError($"创建Entity {i} 时发生错误: {ex.Message}\n{ex.StackTrace}");
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError($"CreateChild方法发生错误: {ex.Message}\n{ex.StackTrace}");
    }
  }

  private void CreateChildDelay(int i, EntityArrangementData.Info info)
  {
    Task task = ((Func<Task>) (async () =>
    {
      await Task.Delay(TimeSpan.FromSeconds((double) info.delayTimer));
      this.CreateChild(i, info, this.Parent.transform);
    }))();
  }

  private void CreateChild(int i, EntityArrangementData.Info info, Transform parent)
  {
    try
    {
      if ((UnityEngine.Object) parent == (UnityEngine.Object) null || info == null || this.children == null || i < 0 || i >= this.children.Length)
      {
        LogManager.LogError($"CreateChild参数无效: parent={parent}, info={info}, i={i}, children.Length={this.children?.Length}");
      }
      else
      {
        GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
        if (!((UnityEngine.Object) primitive != (UnityEngine.Object) null))
          return;
        this.children[i] = primitive;
        primitive.transform.SetParent(parent);
        primitive.name = i.ToString();
        primitive.transform.position = info.Position;
        primitive.transform.eulerAngles = info.eulerAngles;
        primitive.transform.localScale = info.Scale;
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError($"CreateChild(int, Info, Transform)方法发生错误: {ex.Message}\n{ex.StackTrace}");
    }
  }

  [Serializable]
  public class Info
  {
    public string GroupName;
    public Vector3 Position;
    public Vector3 eulerAngles;
    public Vector3 Scale;
    public float delayTimer;
    public float[] ValArray;

    public Info()
    {
      this.GroupName = "";
      this.Position = Vector3.zero;
      this.eulerAngles = Vector3.zero;
      this.Scale = Vector3.one;
      this.delayTimer = 0.0f;
      this.ValArray = (float[]) null;
    }
  }
}
