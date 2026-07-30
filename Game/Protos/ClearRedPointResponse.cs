// Decompiled with JetBrains decompiler
// Type: Protos.ClearRedPointResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ClearRedPointResponse : 
  IMessage<ClearRedPointResponse>,
  IMessage,
  IEquatable<ClearRedPointResponse>,
  IDeepCloneable<ClearRedPointResponse>
{
  private static readonly MessageParser<ClearRedPointResponse> _parser = new MessageParser<ClearRedPointResponse>((Func<ClearRedPointResponse>) (() => new ClearRedPointResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CategoryFieldNumber = 1;
  private RedPointCategory category_;

  [DebuggerNonUserCode]
  public static MessageParser<ClearRedPointResponse> Parser => ClearRedPointResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RedPointReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ClearRedPointResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ClearRedPointResponse()
  {
  }

  [DebuggerNonUserCode]
  public ClearRedPointResponse(ClearRedPointResponse other)
    : this()
  {
    this.category_ = other.category_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ClearRedPointResponse Clone() => new ClearRedPointResponse(this);

  [DebuggerNonUserCode]
  public RedPointCategory Category
  {
    get => this.category_;
    set => this.category_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ClearRedPointResponse);

  [DebuggerNonUserCode]
  public bool Equals(ClearRedPointResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Category == other.Category && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Category != RedPointCategory.InvalidRedPoint)
      hashCode ^= this.Category.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Category != RedPointCategory.InvalidRedPoint)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.Category);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Category != RedPointCategory.InvalidRedPoint)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Category);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ClearRedPointResponse other)
  {
    if (other == null)
      return;
    if (other.Category != RedPointCategory.InvalidRedPoint)
      this.Category = other.Category;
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
        this.Category = (RedPointCategory) input.ReadEnum();
    }
  }
}
