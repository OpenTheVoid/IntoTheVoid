// Decompiled with JetBrains decompiler
// Type: ME_FixParticlesAligment
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class ME_FixParticlesAligment : MonoBehaviour
{
  private void Start()
  {
    ((Component) this.GetComponent<ParticleSystem>()).GetComponent<ParticleSystemRenderer>().alignment = (ParticleSystemRenderSpace) 1;
  }
}
