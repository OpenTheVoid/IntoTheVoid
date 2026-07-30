// Decompiled with JetBrains decompiler
// Type: Protos.SetUserIconFrameRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetUserIconFrameRequest : 
  IMessage<SetUserIconFrameRequest>,
  IMessage,
  IEquatable<SetUserIconFrameRequest>,
  IDeepCloneable<SetUserIconFrameRequest>
{
  private static readonly MessageParser<SetUserIconFrameRequest> _parser = new MessageParser<SetUserIconFrameRequest>((Func<SetUserIconFrameRequest>) (() => new SetUserIconFrameRequest()));
  private UnknownFieldSet _unknownFields;
  public const int IconFrameFieldNumber = 1;
  private string iconFrame_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<SetUserIconFrameRequest> Parser => SetUserIconFrameRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[11];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetUserIconFrameRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetUserIconFrameRequest()
  {
  }

  [DebuggerNonUserCode]
  public SetUserIconFrameRequest(SetUserIconFrameRequest other)
    : this()
  {
    this.iconFrame_ = other.iconFrame_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetUserIconFrameRequest Clone() => new SetUserIconFrameRequest(this);

  [DebuggerNonUserCode]
  public string IconFrame
  {
    get => this.iconFrame_;
    set => this.iconFrame_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetUserIconFrameRequest);

  [DebuggerNonUserCode]
  public bool Equals(SetUserIconFrameRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.IconFrame != other.IconFrame) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.IconFrame.Length != 0)
      hashCode ^= this.IconFrame.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.IconFrame.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.IconFrame);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.IconFrame.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.IconFrame);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetUserIconFrameRequest other)
  {
    if (other == null)
      return;
    if (other.IconFrame.Length != 0)
      this.IconFrame = other.IconFrame;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.IconFrame = input.ReadString();
    }
  }
}
