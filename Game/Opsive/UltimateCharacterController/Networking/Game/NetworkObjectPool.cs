// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Networking.Game.NetworkObjectPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace Opsive.UltimateCharacterController.Networking.Game;

public abstract class NetworkObjectPool : MonoBehaviour
{
  private static NetworkObjectPool s_Instance;

  private static NetworkObjectPool Instance => NetworkObjectPool.s_Instance;

  public static bool IsNetworkActive() => (Object) NetworkObjectPool.s_Instance != (Object) null;

  protected virtual void OnEnable()
  {
    if (!((Object) NetworkObjectPool.s_Instance == (Object) null))
      return;
    NetworkObjectPool.s_Instance = this;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  public static void NetworkSpawn(GameObject original, GameObject instanceObject, bool sceneObject)
  {
    if ((Object) NetworkObjectPool.s_Instance == (Object) null)
      Debug.LogError((object) "Error: Unable to spawn object - the Network Object Pool doesn't exist.");
    else
      NetworkObjectPool.s_Instance.NetworkSpawnInternal(original, instanceObject, sceneObject);
  }

  protected abstract void NetworkSpawnInternal(
    GameObject original,
    GameObject instanceObject,
    bool sceneObject);

  public static void Destroy(GameObject obj)
  {
    if ((Object) NetworkObjectPool.s_Instance == (Object) null)
      Debug.LogError((object) "Error: Unable to destroy object - the Network Object Pool doesn't exist.");
    else
      NetworkObjectPool.s_Instance.DestroyInternal(obj);
  }

  protected abstract void DestroyInternal(GameObject obj);

  public static bool SpawnedWithPool(GameObject obj)
  {
    return !((Object) NetworkObjectPool.s_Instance == (Object) null) && NetworkObjectPool.s_Instance.SpawnedWithPoolInternal(obj);
  }

  protected abstract bool SpawnedWithPoolInternal(GameObject obj);

  private void SceneUnloaded(Scene scene)
  {
    NetworkObjectPool.s_Instance = (NetworkObjectPool) null;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  protected virtual void OnDisable()
  {
    SceneManager.sceneUnloaded += new UnityAction<Scene>(this.SceneUnloaded);
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void DomainReset() => NetworkObjectPool.s_Instance = (NetworkObjectPool) null;
}
