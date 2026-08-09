

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BiomekControlLib
{
  [CompilerGenerated]
  [ComEventInterface(typeof (IBiomekControlEvents), typeof (IBiomekControlEvents))]
  [TypeIdentifier("01f0ab59-0215-45d6-97ca-126eca3f3b65", "BiomekControlLib.IBiomekControlEvents_Event")]
  //[ComImport]
  public interface IBiomekControlEvents_Event
  {
    [SpecialName]
    [MethodImpl(MethodCodeType = MethodCodeType.Runtime)]
    sealed extern void _VtblGap1_2();

    //event IBiomekControlEvents_OnErrorEventHandler OnError;

    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void add_OnError([In] IBiomekControlEvents_OnErrorEventHandler obj0);

    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void remove_OnError([In] IBiomekControlEvents_OnErrorEventHandler obj0);

    //event IBiomekControlEvents_OnDialogEventHandler OnDialog;

    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void add_OnDialog([In] IBiomekControlEvents_OnDialogEventHandler obj0);

    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void remove_OnDialog([In] IBiomekControlEvents_OnDialogEventHandler obj0);

    [SpecialName]
    [MethodImpl(MethodCodeType = MethodCodeType.Runtime)]
    sealed extern void _VtblGap2_2();

    //event IBiomekControlEvents_OnExecutionCompletedEventHandler OnExecutionCompleted;

    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void add_OnExecutionCompleted(
      [In] IBiomekControlEvents_OnExecutionCompletedEventHandler obj0);

    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void remove_OnExecutionCompleted(
      [In] IBiomekControlEvents_OnExecutionCompletedEventHandler obj0);

    //event IBiomekControlEvents_OnAbortEventHandler OnAbort;

    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void add_OnAbort([In] IBiomekControlEvents_OnAbortEventHandler obj0);

    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void remove_OnAbort([In] IBiomekControlEvents_OnAbortEventHandler obj0);
  }
}
