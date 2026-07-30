// Decompiled with JetBrains decompiler
// Type: CommonGetCardInfoComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;

#nullable disable
public class CommonGetCardInfoComponent : CommonComponentBase
{
  public CommonGetCardInfoComponent.ICardInfo CardInfo;

  public override void OnAwake(int uid) => this.CardInfo?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonGetCardInfoComponent cardInfoComponent = ReferencePool.Acquire<CommonGetCardInfoComponent>();
    cardInfoComponent.CardInfo = this.CardInfo?.Copy();
    return (IComponent) cardInfoComponent;
  }

  public override void Clear()
  {
    CommonGetCardInfoComponent.ICardInfo cardInfo = this.CardInfo;
    if (cardInfo == null)
      return;
    ((IReference) cardInfo).Release();
  }

  public override bool OnEnter()
  {
    this.CardInfo?.Invoke();
    return true;
  }

  public override bool OnExit()
  {
    this.CardInfo = (CommonGetCardInfoComponent.ICardInfo) null;
    return true;
  }

  public interface ICardInfo : 
    IDynamicReference,
    IDynamicCopy<CommonGetCardInfoComponent.ICardInfo>,
    IReference
  {
    void Invoke();
  }

  public abstract class GetCardsNumberAbstract : 
    CommonGetCardInfoComponent.ICardInfo,
    IDynamicReference,
    IDynamicCopy<CommonGetCardInfoComponent.ICardInfo>,
    IReference
  {
    public SharedPFloat CardNumber;
    public CommonGetCardInfoComponent.GetCardsNumberAbstract.CardGroupType CardType;

    public void SafeSetReferenceID(int uid) => this.CardNumber?.SafeSetReferenceID(uid);

    public abstract CommonGetCardInfoComponent.ICardInfo Copy();

    public abstract void Invoke();

    public virtual void Clear()
    {
      SharedPFloat cardNumber = this.CardNumber;
      if (cardNumber == null)
        return;
      ((IReference) cardNumber).Release();
    }

    [Flags]
    public enum CardGroupType : byte
    {
      CharCard = 1,
      DroneCard = 2,
      CommonCard = 4,
      All = CommonCard | DroneCard | CharCard, // 0x07
    }
  }

  public class GetCardsNumberRepeat : CommonGetCardInfoComponent.GetCardsNumberAbstract
  {
    public override CommonGetCardInfoComponent.ICardInfo Copy()
    {
      CommonGetCardInfoComponent.GetCardsNumberRepeat cardsNumberRepeat = new CommonGetCardInfoComponent.GetCardsNumberRepeat();
      cardsNumberRepeat.CardNumber = this.CardNumber?.Copy();
      cardsNumberRepeat.CardType = this.CardType;
      return (CommonGetCardInfoComponent.ICardInfo) cardsNumberRepeat;
    }

    public override void Invoke()
    {
    }
  }

  public class GetCardsNumberNoRepeat : CommonGetCardInfoComponent.GetCardsNumberAbstract
  {
    public override CommonGetCardInfoComponent.ICardInfo Copy()
    {
      CommonGetCardInfoComponent.GetCardsNumberNoRepeat cardsNumberNoRepeat = new CommonGetCardInfoComponent.GetCardsNumberNoRepeat();
      cardsNumberNoRepeat.CardNumber = this.CardNumber?.Copy();
      cardsNumberNoRepeat.CardType = this.CardType;
      return (CommonGetCardInfoComponent.ICardInfo) cardsNumberNoRepeat;
    }

    public override void Invoke()
    {
    }
  }
}
