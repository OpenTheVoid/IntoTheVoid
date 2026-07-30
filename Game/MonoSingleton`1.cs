// Decompiled with JetBrains decompiler
// Type: MonoSingleton`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
  private static T mInstance;

  public static T Instance
  {
    get
    {
      if ((Object) MonoSingleton<T>.mInstance == (Object) null)
      {
        string name = $"[{typeof (T).Name}]";
        GameObject gameObject = (GameObject) null;
        if (!Application.isPlaying)
        {
          gameObject = GameObject.Find(name);
          if ((bool) (Object) gameObject)
            MonoSingleton<T>.mInstance = gameObject.GetComponent<T>();
        }
        if ((Object) gameObject == (Object) null)
          gameObject = new GameObject(name);
        if ((Object) MonoSingleton<T>.mInstance == (Object) null)
          MonoSingleton<T>.mInstance = gameObject.AddComponent<T>();
        MonoSingleton<T>.mInstance.Init();
      }
      return MonoSingleton<T>.mInstance;
    }
  }

  public static T GetInstance() => MonoSingleton<T>.Instance;

  protected virtual void Init()
  {
  }

  protected virtual void OnAwake()
  {
  }

  protected virtual void OnStart()
  {
  }

  protected virtual void Update()
  {
  }

  private void Awake()
  {
    if ((Object) MonoSingleton<T>.mInstance == (Object) null && (Object) this.gameObject != (Object) null)
    {
      this.gameObject.name = $"[{typeof (T).Name}]";
      MonoSingleton<T>.mInstance = this.GetComponent<T>();
    }
    this.OnAwake();
  }

  private void Start() => this.OnStart();

  public void DestroyThis() => Object.Destroy((Object) this.gameObject);

  protected virtual void OnDestroy() => MonoSingleton<T>.mInstance = default (T);
}
