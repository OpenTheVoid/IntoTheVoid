// Decompiled with JetBrains decompiler
// Type: Protos.ProductionClaimRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ProductionClaimRequest : 
  IMessage<ProductionClaimRequest>,
  IMessage,
  IEquatable<ProductionClaimRequest>,
  IDeepCloneable<ProductionClaimRequest>
{
  private static readonly MessageParser<ProductionClaimRequest> _parser = new MessageParser<ProductionClaimRequest>((Func<ProductionClaimRequest>) (() => new ProductionClaimRequest()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private long id_;

  [DebuggerNonUserCode]
  public static MessageParser<ProductionClaimRequest> Parser => ProductionClaimRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProductionReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ProductionClaimRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ProductionClaimRequest()
  {
  }

  [DebuggerNonUserCode]
  public ProductionClaimRequest(ProductionClaimRequest other)
    : this()
  {
    this.id_ = other.id_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ProductionClaimRequest Clone() => new ProductionClaimRequest(this);

  [DebuggerNonUserCode]
  public long Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ProductionClaimRequest);

  [DebuggerNonUserCode]
  public bool Equals(ProductionClaimRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Id == other.Id && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Id != 0L)
      hashCode ^= this.Id.GetHashCode();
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ProductionClaimRequest other)
  {
    if (other == null)
      return;
    if (other.Id != 0L)
      this.Id = other.Id;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Id = input.ReadInt64();
    }
  }
}
