// Decompiled with JetBrains decompiler
// Type: Protos.ModChangeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ModChangeRequest : 
  IMessage<ModChangeRequest>,
  IMessage,
  IEquatable<ModChangeRequest>,
  IDeepCloneable<ModChangeRequest>
{
  private static readonly MessageParser<ModChangeRequest> _parser = new MessageParser<ModChangeRequest>((Func<ModChangeRequest>) (() => new ModChangeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ModInfoFromFieldNumber = 1;
  private ModChangeInfo modInfoFrom_;
  public const int ModInfoToFieldNumber = 2;
  private ModChangeInfo modInfoTo_;

  [DebuggerNonUserCode]
  public static MessageParser<ModChangeRequest> Parser => ModChangeRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModChangeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModChangeRequest()
  {
  }

  [DebuggerNonUserCode]
  public ModChangeRequest(ModChangeRequest other)
    : this()
  {
    this.modInfoFrom_ = other.modInfoFrom_ != null ? other.modInfoFrom_.Clone() : (ModChangeInfo) null;
    this.modInfoTo_ = other.modInfoTo_ != null ? other.modInfoTo_.Clone() : (ModChangeInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModChangeRequest Clone() => new ModChangeRequest(this);

  [DebuggerNonUserCode]
  public ModChangeInfo ModInfoFrom
  {
    get => this.modInfoFrom_;
    set => this.modInfoFrom_ = value;
  }

  [DebuggerNonUserCode]
  public ModChangeInfo ModInfoTo
  {
    get => this.modInfoTo_;
    set => this.modInfoTo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModChangeRequest);

  [DebuggerNonUserCode]
  public bool Equals(ModChangeRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.ModInfoFrom, (object) other.ModInfoFrom) && object.Equals((object) this.ModInfoTo, (object) other.ModInfoTo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.modInfoFrom_ != null)
      hashCode ^= this.ModInfoFrom.GetHashCode();
    if (this.modInfoTo_ != null)
      hashCode ^= this.ModInfoTo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.modInfoFrom_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.ModInfoFrom);
    }
    if (this.modInfoTo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.ModInfoTo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.modInfoFrom_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.ModInfoFrom);
    if (this.modInfoTo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.ModInfoTo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModChangeRequest other)
  {
    if (other == null)
      return;
    if (other.modInfoFrom_ != null)
    {
      if (this.modInfoFrom_ == null)
        this.ModInfoFrom = new ModChangeInfo();
      this.ModInfoFrom.MergeFrom(other.ModInfoFrom);
    }
    if (other.modInfoTo_ != null)
    {
      if (this.modInfoTo_ == null)
        this.ModInfoTo = new ModChangeInfo();
      this.ModInfoTo.MergeFrom(other.ModInfoTo);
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
          if (this.modInfoFrom_ == null)
            this.ModInfoFrom = new ModChangeInfo();
          input.ReadMessage((IMessage) this.ModInfoFrom);
          continue;
        case 18:
          if (this.modInfoTo_ == null)
            this.ModInfoTo = new ModChangeInfo();
          input.ReadMessage((IMessage) this.ModInfoTo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
