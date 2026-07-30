// Decompiled with JetBrains decompiler
// Type: EasyGameStudio.Jeremy.Test
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace EasyGameStudio.Jeremy;

public class Test : MonoBehaviour
{
  public Mesh_explosion mesh_explosion;

  private void OnEnable() => this.reset();

  private void OnDisable() => this.mesh_explosion.destory_all_pieces();

  private void Update()
  {
    RaycastHit hitInfo;
    if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hitInfo) && hitInfo.transform.name == this.gameObject.name && Input.GetMouseButtonDown(0))
    {
      this.GetComponent<Collider>().enabled = false;
      this.StartCoroutine(this.mesh_explosion.split_mesh(false));
    }
    if (!Input.GetKeyDown(KeyCode.Space))
      return;
    this.reset();
  }

  public void reset()
  {
    if (!this.gameObject.activeSelf)
      return;
    this.mesh_explosion.destory_all_pieces();
    this.GetComponent<Collider>().enabled = true;
    this.GetComponent<Renderer>().enabled = true;
  }
}
