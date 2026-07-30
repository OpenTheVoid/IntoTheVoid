// Decompiled with JetBrains decompiler
// Type: Exploder.Singleton`1
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Exploder;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
  private static T instance;
  private static bool isQuitting;

  public static T Instance
  {
    get
    {
      if (Singleton<T>.isQuitting)
        return default (T);
      if ((Object) Singleton<T>.instance == (Object) null)
      {
        Singleton<T>.instance = (T) Object.FindObjectOfType(typeof (T));
        if (Object.FindObjectsOfType(typeof (T)).Length > 1)
        {
          Debug.LogWarning((object) "More than 1 singleton opened!");
          return Singleton<T>.instance;
        }
        if ((Object) Singleton<T>.instance == (Object) null)
        {
          GameObject target = new GameObject("ExploderCore");
          Singleton<T>.instance = target.AddComponent<T>();
          Object.DontDestroyOnLoad((Object) target);
        }
      }
      return Singleton<T>.instance;
    }
  }

  public virtual void OnDestroy() => Singleton<T>.isQuitting = true;
}
