// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.Optimizers_CullingContainersList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace FIMSpace.FOptimizing;

public class Optimizers_CullingContainersList : List<Optimizers_CullingContainer>
{
  public int ID { get; private set; }

  public Optimizers_CullingContainersList(int id) => this.ID = id;

  public void Dispose()
  {
    for (int index = 0; index < this.Count; ++index)
      this[index].Dispose();
    this.Clear();
  }
}
