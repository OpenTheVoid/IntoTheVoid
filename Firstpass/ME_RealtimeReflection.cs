// Decompiled with JetBrains decompiler
// Type: ME_RealtimeReflection
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class ME_RealtimeReflection : MonoBehaviour
{
  private ReflectionProbe probe;
  private Transform camT;
  public bool CanUpdate = true;

  private void Awake()
  {
    this.probe = this.GetComponent<ReflectionProbe>();
    this.camT = Camera.main.transform;
  }

  private void Update()
  {
    Vector3 position = this.camT.position;
    this.probe.transform.position = new Vector3(position.x, position.y * -1f, position.z);
    if (!this.CanUpdate)
      return;
    this.probe.RenderProbe();
  }
}
