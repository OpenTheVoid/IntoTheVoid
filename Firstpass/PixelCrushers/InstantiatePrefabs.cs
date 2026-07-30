// Decompiled with JetBrains decompiler
// Type: PixelCrushers.InstantiatePrefabs
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class InstantiatePrefabs : MonoBehaviour
{
  [Tooltip("Make instances children of this parent. If unassigned, use this GameObject.")]
  [SerializeField]
  private Transform m_parent;
  [Tooltip("Prefabs to instantiate.")]
  [SerializeField]
  private GameObject[] m_prefabs = new GameObject[0];
  [Tooltip("Untick for screen-space GameObjects such as UI elements; tick for world-space GameObjects.")]
  [SerializeField]
  private InstantiatePrefabs.Position m_position;

  private void OnEnable()
  {
    if ((Object) this.m_parent == (Object) null)
      this.m_parent = this.transform;
    for (int index = 0; index < this.m_prefabs.Length; ++index)
    {
      GameObject prefab = this.m_prefabs[index];
      if ((Object) prefab != (Object) null)
      {
        GameObject gameObject = this.m_position == InstantiatePrefabs.Position.ParentPosition ? Object.Instantiate<GameObject>(prefab, this.m_parent.position, this.m_parent.rotation) : Object.Instantiate<GameObject>(prefab);
        if ((Object) gameObject == (Object) null)
        {
          Debug.LogWarning((object) ("Instantiate Prefabs was unable to instantiate " + prefab?.ToString()), (Object) this);
        }
        else
        {
          gameObject.transform.SetParent(this.m_parent, this.m_position != 0);
          gameObject.name = prefab.name;
        }
      }
    }
    Object.Destroy((Object) this);
  }

  public enum Position
  {
    ScreenSpaceUI,
    OriginalPosition,
    ParentPosition,
  }
}
