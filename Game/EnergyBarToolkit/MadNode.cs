// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadNode : MonoBehaviour
{
  [HideInInspector]
  public bool managed;

  public static bool Instantiating { get; private set; }

  private MadRootNode Root
  {
    get
    {
      if (this is MadRootNode)
        return (MadRootNode) this;
      Transform transform = this.transform;
      do
      {
        transform = transform.parent;
        MadRootNode component = transform.GetComponent<MadRootNode>();
        if ((Object) component != (Object) null)
          return component;
      }
      while ((Object) transform.parent != (Object) null);
      Debug.LogError((object) "Missing root node?!");
      return (MadRootNode) null;
    }
  }

  public T CreateChild<T>(string name) where T : MadNode
  {
    GameObject gameObject = (GameObject) null;
    try
    {
      MadNode.Instantiating = true;
      gameObject = new GameObject(name);
      gameObject.transform.parent = this.gameObject.transform;
      gameObject.transform.localScale = Vector3.one;
      gameObject.transform.localPosition = Vector3.zero;
    }
    finally
    {
      MadNode.Instantiating = false;
    }
    return gameObject.AddComponent<T>();
  }

  public T CreateChild<T>(string name, T template) where T : MadNode
  {
    return (T) this.CreateChild(name, template.gameObject);
  }

  public MadNode CreateChild(string name, GameObject template)
  {
    GameObject gameObject = (GameObject) null;
    try
    {
      MadNode.Instantiating = true;
      gameObject = Object.Instantiate<GameObject>(template);
      gameObject.transform.parent = this.gameObject.transform;
      gameObject.name = name;
    }
    finally
    {
      MadNode.Instantiating = false;
    }
    MadNode component = gameObject.GetComponent<MadNode>();
    if (!((Object) component == (Object) null))
      return component;
    Debug.LogError((object) "Template doesn't have Node component");
    return (MadNode) null;
  }

  public T FindParent<T>() where T : Component
  {
    for (Transform parent = this.transform.parent; (Object) parent != (Object) null; parent = parent.parent)
    {
      T component = parent.GetComponent<T>();
      if ((Object) component != (Object) null)
        return component;
    }
    return default (T);
  }
}
