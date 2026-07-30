// Decompiled with JetBrains decompiler
// Type: Exploder.FragmentPool
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Exploder;

public class FragmentPool : MonoBehaviour
{
  private static FragmentPool instance;
  private Fragment[] pool;
  private bool meshColliders;

  public static FragmentPool Instance
  {
    get
    {
      if ((Object) FragmentPool.instance == (Object) null)
        FragmentPool.instance = new GameObject("FragmentRoot").AddComponent<FragmentPool>();
      return FragmentPool.instance;
    }
  }

  private void Awake()
  {
    Object.DontDestroyOnLoad((Object) this.gameObject);
    FragmentPool.instance = this;
  }

  private void OnDestroy()
  {
    this.DestroyFragments();
    FragmentPool.instance = (FragmentPool) null;
  }

  public int PoolSize => this.pool.Length;

  public Fragment[] Pool => this.pool;

  public List<Fragment> GetAvailableFragments(int size)
  {
    if (size > this.pool.Length)
    {
      Debug.LogError((object) ("Requesting pool size higher than allocated! Please call Allocate first! " + size.ToString()));
      return (List<Fragment>) null;
    }
    if (size == this.pool.Length)
      return new List<Fragment>((IEnumerable<Fragment>) this.pool);
    List<Fragment> availableFragments = new List<Fragment>();
    int num = 0;
    foreach (Fragment fragment in this.pool)
    {
      if (!fragment.IsActive && !fragment.Cracked)
      {
        availableFragments.Add(fragment);
        ++num;
      }
      if (num == size)
        return availableFragments;
    }
    foreach (Fragment fragment in this.pool)
    {
      if (!fragment.Visible && !fragment.Cracked)
      {
        availableFragments.Add(fragment);
        ++num;
      }
      if (num == size)
        return availableFragments;
    }
    if (num < size)
    {
      foreach (Fragment fragment in this.pool)
      {
        if (fragment.IsSleeping() && fragment.Visible && !fragment.Cracked)
        {
          availableFragments.Add(fragment);
          ++num;
        }
        if (num == size)
          return availableFragments;
      }
    }
    if (num < size)
    {
      foreach (Fragment fragment in this.pool)
      {
        if (!fragment.IsSleeping() && fragment.Visible && !fragment.Cracked)
        {
          availableFragments.Add(fragment);
          ++num;
        }
        if (num == size)
          return availableFragments;
      }
    }
    Debug.LogWarning((object) "Not enough fragments in the pool, increase pool size!");
    return availableFragments;
  }

  public int GetAvailableCrackFragmentsCount()
  {
    int crackFragmentsCount = 0;
    foreach (Fragment fragment in this.pool)
    {
      if (!fragment.Cracked)
        ++crackFragmentsCount;
    }
    return crackFragmentsCount;
  }

  public void Reset(ExploderParams parameters)
  {
    this.Allocate(parameters.FragmentPoolSize, parameters.FragmentOptions.MeshColliders, parameters.Use2DCollision);
    this.SetExplodableFragments(parameters.FragmentOptions.ExplodeFragments, parameters.DontUseTag);
    this.SetFragmentPhysicsOptions(parameters.FragmentOptions, parameters.Use2DCollision);
    this.SetSFXOptions(parameters.FragmentSFX);
  }

  public void Allocate(int poolSize, bool useMeshColliders, bool use2dCollision)
  {
    if (this.pool != null && this.pool.Length >= poolSize && useMeshColliders == this.meshColliders)
      return;
    this.DestroyFragments();
    this.pool = new Fragment[poolSize];
    this.meshColliders = useMeshColliders;
    GameObject original1 = (GameObject) null;
    Fragment objectOfType = Object.FindObjectOfType<Fragment>();
    if ((bool) (Object) objectOfType)
    {
      original1 = objectOfType.gameObject;
    }
    else
    {
      Object original2 = Resources.Load("ExploderFragment");
      if ((bool) original2)
        original1 = Object.Instantiate(original2) as GameObject;
    }
    for (int index = 0; index < poolSize; ++index)
    {
      GameObject gameObject;
      if ((bool) (Object) original1)
      {
        gameObject = Object.Instantiate<GameObject>(original1);
        gameObject.name = "fragment_" + index.ToString();
      }
      else
        gameObject = new GameObject("fragment_" + index.ToString());
      gameObject.AddComponent<MeshFilter>();
      gameObject.AddComponent<MeshRenderer>();
      if (use2dCollision)
      {
        gameObject.AddComponent<PolygonCollider2D>();
        gameObject.AddComponent<Rigidbody2D>();
      }
      else
      {
        if (useMeshColliders)
          gameObject.AddComponent<MeshCollider>().convex = true;
        else
          gameObject.AddComponent<BoxCollider>();
        gameObject.AddComponent<Rigidbody>();
      }
      gameObject.AddComponent<ExploderOption>();
      Fragment fragment = gameObject.GetComponent<Fragment>();
      if (!(bool) (Object) fragment)
        fragment = gameObject.AddComponent<Fragment>();
      gameObject.transform.parent = this.gameObject.transform;
      this.pool[index] = fragment;
      ExploderUtils.SetActiveRecursively(gameObject.gameObject, false);
      fragment.RefreshComponentsCache();
      fragment.Sleep();
    }
  }

  public void ResetTransform()
  {
    this.gameObject.transform.position = Vector3.zero;
    this.gameObject.transform.rotation = Quaternion.identity;
  }

  public void WakeUp()
  {
    foreach (Fragment fragment in this.pool)
      fragment.WakeUp();
  }

  public void Sleep()
  {
    foreach (Fragment fragment in this.pool)
      fragment.Sleep();
  }

  public void DestroyFragments()
  {
    if (this.pool == null)
      return;
    foreach (Fragment fragment in this.pool)
    {
      if ((bool) (Object) fragment)
        Object.Destroy((Object) fragment.gameObject);
    }
    this.pool = (Fragment[]) null;
  }

  public void DeactivateFragments()
  {
    if (this.pool == null)
      return;
    foreach (Fragment fragment in this.pool)
    {
      if ((bool) (Object) fragment)
        fragment.Deactivate();
    }
  }

  public void SetExplodableFragments(bool explodable, bool dontUseTag)
  {
    if (this.pool == null)
      return;
    if (dontUseTag)
    {
      foreach (Fragment fragment in this.pool)
      {
        if ((bool) (Object) fragment.gameObject && !(bool) (Object) fragment.gameObject.GetComponent<Explodable>())
          fragment.gameObject.AddComponent<Explodable>();
      }
    }
    else
    {
      if (!explodable)
        return;
      foreach (Component component in this.pool)
        component.tag = ExploderObject.Tag;
    }
  }

  public void SetFragmentPhysicsOptions(FragmentOption options, bool physics2d)
  {
    if (this.pool == null)
      return;
    RigidbodyConstraints constraints = RigidbodyConstraints.None;
    if (options.FreezePositionX)
      constraints |= RigidbodyConstraints.FreezePositionX;
    if (options.FreezePositionY)
      constraints |= RigidbodyConstraints.FreezePositionY;
    if (options.FreezePositionZ)
      constraints |= RigidbodyConstraints.FreezePositionZ;
    if (options.FreezeRotationX)
      constraints |= RigidbodyConstraints.FreezeRotationX;
    if (options.FreezeRotationY)
      constraints |= RigidbodyConstraints.FreezeRotationY;
    if (options.FreezeRotationZ)
      constraints |= RigidbodyConstraints.FreezeRotationZ;
    foreach (Fragment fragment in this.pool)
    {
      if ((bool) (Object) fragment.gameObject)
        fragment.gameObject.layer = LayerMask.NameToLayer(options.Layer);
      fragment.SetConstraints(constraints);
      fragment.DisableColliders(options.DisableColliders, this.meshColliders, physics2d);
    }
  }

  public void SetSFXOptions(FragmentSFX sfx)
  {
    if (this.pool == null)
      return;
    int num = 0;
    foreach (Fragment fragment in this.pool)
    {
      if (!fragment.IsActive && num++ <= sfx.EmitersMax)
        fragment.InitSFX(sfx);
    }
  }

  public List<Fragment> GetActiveFragments()
  {
    if (this.pool == null)
      return (List<Fragment>) null;
    List<Fragment> activeFragments = new List<Fragment>(this.pool.Length);
    foreach (Fragment fragment in this.pool)
    {
      if (ExploderUtils.IsActive(fragment.gameObject))
        activeFragments.Add(fragment);
    }
    return activeFragments;
  }
}
