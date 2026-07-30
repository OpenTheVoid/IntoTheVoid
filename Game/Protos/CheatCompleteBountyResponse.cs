// Decompiled with JetBrains decompiler
// Type: Protos.CheatCompleteBountyResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatCompleteBountyResponse : 
  IMessage<CheatCompleteBountyResponse>,
  IMessage,
  IEquatable<CheatCompleteBountyResponse>,
  IDeepCloneable<CheatCompleteBountyResponse>
{
  private static readonly MessageParser<CheatCompleteBountyResponse> _parser = new MessageParser<CheatCompleteBountyResponse>((Func<CheatCompleteBountyResponse>) (() => new CheatCompleteBountyResponse()));
  private UnknownFieldSet _unknownFields;
  public const int BountyInfoFieldNumber = 1;
  private BountyInEvent bountyInfo_;
  public const int ItemsFieldNumber = 2;
  private ItemList items_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatCompleteBountyResponse> Parser
  {
    get => CheatCompleteBountyResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[66];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatCompleteBountyResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatCompleteBountyResponse()
  {
  }

  [DebuggerNonUserCode]
  public CheatCompleteBountyResponse(CheatCompleteBountyResponse other)
    : this()
  {
    this.bountyInfo_ = other.bountyInfo_ != null ? other.bountyInfo_.Clone() : (BountyInEvent) null;
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatCompleteBountyResponse Clone() => new CheatCompleteBountyResponse(this);

  [DebuggerNonUserCode]
  public BountyInEvent BountyInfo
  {
    get => this.bountyInfo_;
    set => this.bountyInfo_ = value;
  }

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatCompleteBountyResponse);

  [DebuggerNonUserCode]
  public bool Equals(CheatCompleteBountyResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.BountyInfo, (object) other.BountyInfo) && object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.bountyInfo_ != null)
      hashCode ^= this.BountyInfo.GetHashCode();
    if (this.items_ != null)
      hashCode ^= this.Items.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.bountyInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.BountyInfo);
    }
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.bountyInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BountyInfo);
    if (this.items_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatCompleteBountyResponse other)
  {
    if (other == null)
      return;
    if (other.bountyInfo_ != null)
    {
      if (this.bountyInfo_ == null)
        this.BountyInfo = new BountyInEvent();
      this.BountyInfo.MergeFrom(other.BountyInfo);
    }
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 10:
          if (this.bountyInfo_ == null)
            this.BountyInfo = new BountyInEvent();
          input.ReadMessage((IMessage) this.BountyInfo);
          continue;
        case 18:
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
