// Decompiled with JetBrains decompiler
// Type: RootMotion.Singleton`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion;

public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
  private static T sInstance;

  public static T instance => Singleton<T>.sInstance;

  protected virtual void Awake()
  {
    if ((Object) Singleton<T>.sInstance != (Object) null)
      Debug.LogError((object) (this.name + "error: already initialized"), (Object) this);
    Singleton<T>.sInstance = (T) this;
  }
}
