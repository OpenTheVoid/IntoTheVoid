// Decompiled with JetBrains decompiler
// Type: Protos.ProductionItemChangeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ProductionItemChangeRequest : 
  IMessage<ProductionItemChangeRequest>,
  IMessage,
  IEquatable<ProductionItemChangeRequest>,
  IDeepCloneable<ProductionItemChangeRequest>
{
  private static readonly MessageParser<ProductionItemChangeRequest> _parser = new MessageParser<ProductionItemChangeRequest>((Func<ProductionItemChangeRequest>) (() => new ProductionItemChangeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private long id_;
  public const int ResIdFieldNumber = 2;
  private int resId_;

  [DebuggerNonUserCode]
  public static MessageParser<ProductionItemChangeRequest> Parser
  {
    get => ProductionItemChangeRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProductionReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ProductionItemChangeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ProductionItemChangeRequest()
  {
  }

  [DebuggerNonUserCode]
  public ProductionItemChangeRequest(ProductionItemChangeRequest other)
    : this()
  {
    this.id_ = other.id_;
    this.resId_ = other.resId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ProductionItemChangeRequest Clone() => new ProductionItemChangeRequest(this);

  [DebuggerNonUserCode]
  public long Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public int ResId
  {
    get => this.resId_;
    set => this.resId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ProductionItemChangeRequest);

  [DebuggerNonUserCode]
  public bool Equals(ProductionItemChangeRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Id == other.Id && this.ResId == other.ResId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Id != 0L)
      hashCode ^= this.Id.GetHashCode();
    if (this.ResId != 0)
      hashCode ^= this.ResId.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Id != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.Id);
    }
    if (this.ResId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ResId);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Id != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Id);
    if (this.ResId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ResId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ProductionItemChangeRequest other)
  {
    if (other == null)
      return;
    if (other.Id != 0L)
      this.Id = other.Id;
    if (other.ResId != 0)
      this.ResId = other.ResId;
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
        case 8:
          this.Id = input.ReadInt64();
          continue;
        case 16 /*0x10*/:
          this.ResId = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
