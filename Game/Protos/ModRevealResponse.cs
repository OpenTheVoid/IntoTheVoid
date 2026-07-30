// Decompiled with JetBrains decompiler
// Type: Protos.ModRevealResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ModRevealResponse : 
  IMessage<ModRevealResponse>,
  IMessage,
  IEquatable<ModRevealResponse>,
  IDeepCloneable<ModRevealResponse>
{
  private static readonly MessageParser<ModRevealResponse> _parser = new MessageParser<ModRevealResponse>((Func<ModRevealResponse>) (() => new ModRevealResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ListFieldNumber = 1;
  private ItemList list_;

  [DebuggerNonUserCode]
  public static MessageParser<ModRevealResponse> Parser => ModRevealResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModRevealResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModRevealResponse()
  {
  }

  [DebuggerNonUserCode]
  public ModRevealResponse(ModRevealResponse other)
    : this()
  {
    this.list_ = other.list_ != null ? other.list_.Clone() : (ItemList) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModRevealResponse Clone() => new ModRevealResponse(this);

  [DebuggerNonUserCode]
  public ItemList List
  {
    get => this.list_;
    set => this.list_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModRevealResponse);

  [DebuggerNonUserCode]
  public bool Equals(ModRevealResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.List, (object) other.List) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.list_ != null)
      hashCode ^= this.List.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.list_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.List);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.list_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.List);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModRevealResponse other)
  {
    if (other == null)
      return;
    if (other.list_ != null)
    {
      if (this.list_ == null)
        this.List = new ItemList();
      this.List.MergeFrom(other.List);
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
        if (this.list_ == null)
          this.List = new ItemList();
        input.ReadMessage((IMessage) this.List);
      }
    }
  }
}
