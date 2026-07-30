// Decompiled with JetBrains decompiler
// Type: Protos.SetFriendNotesResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetFriendNotesResponse : 
  IMessage<SetFriendNotesResponse>,
  IMessage,
  IEquatable<SetFriendNotesResponse>,
  IDeepCloneable<SetFriendNotesResponse>
{
  private static readonly MessageParser<SetFriendNotesResponse> _parser = new MessageParser<SetFriendNotesResponse>((Func<SetFriendNotesResponse>) (() => new SetFriendNotesResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TargetFieldNumber = 1;
  private string target_ = "";
  public const int NotesFieldNumber = 2;
  private string notes_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<SetFriendNotesResponse> Parser => SetFriendNotesResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes[20];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetFriendNotesResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetFriendNotesResponse()
  {
  }

  [DebuggerNonUserCode]
  public SetFriendNotesResponse(SetFriendNotesResponse other)
    : this()
  {
    this.target_ = other.target_;
    this.notes_ = other.notes_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetFriendNotesResponse Clone() => new SetFriendNotesResponse(this);

  [DebuggerNonUserCode]
  public string Target
  {
    get => this.target_;
    set => this.target_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Notes
  {
    get => this.notes_;
    set => this.notes_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetFriendNotesResponse);

  [DebuggerNonUserCode]
  public bool Equals(SetFriendNotesResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Target != other.Target) && !(this.Notes != other.Notes) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Target.Length != 0)
      hashCode ^= this.Target.GetHashCode();
    if (this.Notes.Length != 0)
      hashCode ^= this.Notes.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Target.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Target);
    }
    if (this.Notes.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Notes);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Target.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Target);
    if (this.Notes.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Notes);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetFriendNotesResponse other)
  {
    if (other == null)
      return;
    if (other.Target.Length != 0)
      this.Target = other.Target;
    if (other.Notes.Length != 0)
      this.Notes = other.Notes;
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
          this.Target = input.ReadString();
          continue;
        case 18:
          this.Notes = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
