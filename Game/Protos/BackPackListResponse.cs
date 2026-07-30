// Decompiled with JetBrains decompiler
// Type: Protos.BackPackListResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BackPackListResponse : 
  IMessage<BackPackListResponse>,
  IMessage,
  IEquatable<BackPackListResponse>,
  IDeepCloneable<BackPackListResponse>
{
  private static readonly MessageParser<BackPackListResponse> _parser = new MessageParser<BackPackListResponse>((Func<BackPackListResponse>) (() => new BackPackListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ItemsFieldNumber = 1;
  private ItemList items_;

  [DebuggerNonUserCode]
  public static MessageParser<BackPackListResponse> Parser => BackPackListResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[78];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BackPackListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BackPackListResponse()
  {
  }

  [DebuggerNonUserCode]
  public BackPackListResponse(BackPackListResponse other)
    : this()
  {
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BackPackListResponse Clone() => new BackPackListResponse(this);

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BackPackListResponse);

  [DebuggerNonUserCode]
  public bool Equals(BackPackListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.items_ != null)
      hashCode ^= this.Items.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.items_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BackPackListResponse other)
  {
    if (other == null)
      return;
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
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
        if (this.items_ == null)
          this.Items = new ItemList();
        input.ReadMessage((IMessage) this.Items);
      }
    }
  }
}
