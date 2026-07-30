// Decompiled with JetBrains decompiler
// Type: Protos.CheatAddBountyResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatAddBountyResponse : 
  IMessage<CheatAddBountyResponse>,
  IMessage,
  IEquatable<CheatAddBountyResponse>,
  IDeepCloneable<CheatAddBountyResponse>
{
  private static readonly MessageParser<CheatAddBountyResponse> _parser = new MessageParser<CheatAddBountyResponse>((Func<CheatAddBountyResponse>) (() => new CheatAddBountyResponse()));
  private UnknownFieldSet _unknownFields;
  public const int BountyInfoFieldNumber = 1;
  private BountyInEvent bountyInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatAddBountyResponse> Parser => CheatAddBountyResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[88];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatAddBountyResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatAddBountyResponse()
  {
  }

  [DebuggerNonUserCode]
  public CheatAddBountyResponse(CheatAddBountyResponse other)
    : this()
  {
    this.bountyInfo_ = other.bountyInfo_ != null ? other.bountyInfo_.Clone() : (BountyInEvent) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatAddBountyResponse Clone() => new CheatAddBountyResponse(this);

  [DebuggerNonUserCode]
  public BountyInEvent BountyInfo
  {
    get => this.bountyInfo_;
    set => this.bountyInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatAddBountyResponse);

  [DebuggerNonUserCode]
  public bool Equals(CheatAddBountyResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.BountyInfo, (object) other.BountyInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.bountyInfo_ != null)
      hashCode ^= this.BountyInfo.GetHashCode();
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatAddBountyResponse other)
  {
    if (other == null)
      return;
    if (other.bountyInfo_ != null)
    {
      if (this.bountyInfo_ == null)
        this.BountyInfo = new BountyInEvent();
      this.BountyInfo.MergeFrom(other.BountyInfo);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.bountyInfo_ == null)
          this.BountyInfo = new BountyInEvent();
        input.ReadMessage((IMessage) this.BountyInfo);
      }
    }
  }
}
