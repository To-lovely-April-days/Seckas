
// Type: Sagian.Controls.NativeMethods




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class NativeMethods
  {
    public const int HH_DISPLAY_TOPIC = 0;
    public const int HH_DISPLAY_TOC = 1;
    public const int HH_DISPLAY_INDEX = 2;
    public const int HH_DISPLAY_SEARCH = 3;
    public const int HH_HELP_CONTEXT = 15;
    public const int HH_CLOSE_ALL = 18;
    public const int WM_NULL = 0;
    public const int WM_CREATE = 1;
    public const int WM_DESTROY = 2;
    public const int WM_MOVE = 3;
    public const int WM_SIZE = 5;
    public const int WM_ACTIVATE = 6;
    public const int WM_SETFOCUS = 7;
    public const int WM_KILLFOCUS = 8;
    public const int WM_ENABLE = 10;
    public const int WM_SETREDRAW = 11;
    public const int WM_SETTEXT = 12;
    public const int WM_GETTEXT = 13;
    public const int WM_GETTEXTLENGTH = 14;
    public const int WM_PAINT = 15;
    public const int WM_CLOSE = 16;
    public const int WM_QUERYENDSESSION = 17;
    public const int WM_QUIT = 18;
    public const int WM_ERASEBKGND = 20;
    public const int WM_SYSCOLORCHANGE = 21;
    public const int WM_ENDSESSION = 22;
    public const int WM_SHOWWINDOW = 24;
    public const int WM_WININICHANGE = 26;
    public const int WM_SETTINGCHANGE = 26;
    public const int WM_DEVMODECHANGE = 27;
    public const int WM_ACTIVATEAPP = 28;
    public const int WM_FONTCHANGE = 29;
    public const int WM_TIMECHANGE = 30;
    public const int WM_CANCELMODE = 31;
    public const int WM_SETCURSOR = 32;
    public const int WM_MOUSEACTIVATE = 33;
    public const int WM_CHILDACTIVATE = 34;
    public const int WM_QUEUESYNC = 35;
    public const int WM_GETMINMAXINFO = 36;
    public const int WM_PAINTICON = 38;
    public const int WM_ICONERASEBKGND = 39;
    public const int WM_NEXTDLGCTL = 40;
    public const int WM_SPOOLERSTATUS = 42;
    public const int WM_DRAWITEM = 43;
    public const int WM_MEASUREITEM = 44;
    public const int WM_DELETEITEM = 45;
    public const int WM_VKEYTOITEM = 46;
    public const int WM_CHARTOITEM = 47;
    public const int WM_SETFONT = 48;
    public const int WM_GETFONT = 49;
    public const int WM_SETHOTKEY = 50;
    public const int WM_GETHOTKEY = 51;
    public const int WM_QUERYDRAGICON = 55;
    public const int WM_COMPAREITEM = 57;
    public const int WM_GETOBJECT = 61;
    public const int WM_COMPACTING = 65;
    public const int WM_WINDOWPOSCHANGING = 70;
    public const int WM_WINDOWPOSCHANGED = 71;
    public const int WM_NOTIFY = 78;
    public const int WM_CONTEXTMENU = 123;
    public const int WM_STYLECHANGING = 124;
    public const int WM_STYLECHANGED = 125;
    public const int WM_DISPLAYCHANGE = 126;
    public const int WM_SETICON = 128;
    public const int WM_NCCREATE = 129;
    public const int WM_NCDESTROY = 130;
    public const int WM_NCCALCSIZE = 131;
    public const int WM_NCHITTEST = 132;
    public const int WM_NCPAINT = 133;
    public const int WM_NCACTIVATE = 134;
    public const int WM_GETDLGCODE = 135;
    public const int WM_NCMOUSEMOVE = 160;
    public const int WM_NCLBUTTONDOWN = 161;
    public const int WM_NCLBUTTONUP = 162;
    public const int WM_NCLBUTTONDBLCLK = 163;
    public const int WM_NCRBUTTONDOWN = 164;
    public const int WM_NCRBUTTONUP = 165;
    public const int WM_NCRBUTTONDBLCLK = 166;
    public const int WM_NCMBUTTONDOWN = 167;
    public const int WM_NCMBUTTONUP = 168;
    public const int WM_NCMBUTTONDBLCLK = 169;
    public const int WM_KEYFIRST = 256;
    public const int WM_KEYDOWN = 256;
    public const int WM_KEYUP = 257;
    public const int WM_CHAR = 258;
    public const int WM_DEADCHAR = 259;
    public const int WM_SYSKEYDOWN = 260;
    public const int WM_SYSKEYUP = 261;
    public const int WM_SYSCHAR = 262;
    public const int WM_SYSDEADCHAR = 263;
    public const int WM_UNICHAR = 265;
    public const int WM_KEYLAST = 265;
    public const int WM_INITDIALOG = 272;
    public const int WM_COMMAND = 273;
    public const int WM_SYSCOMMAND = 274;
    public const int WM_TIMER = 275;
    public const int WM_HSCROLL = 276;
    public const int WM_VSCROLL = 277;
    public const int WM_MOUSEFIRST = 512;
    public const int WM_MOUSEMOVE = 512;
    public const int WM_LBUTTONDOWN = 513;
    public const int WM_LBUTTONUP = 514;
    public const int WM_LBUTTONDBLCLK = 515;
    public const int WM_RBUTTONDOWN = 516;
    public const int WM_RBUTTONUP = 517;
    public const int WM_RBUTTONDBLCLK = 518;
    public const int WM_MBUTTONDOWN = 519;
    public const int WM_MBUTTONUP = 520;
    public const int WM_MBUTTONDBLCLK = 521;
    public const int WM_MOUSEWHEEL = 522;
    public const int WM_XBUTTONDOWN = 523;
    public const int WM_XBUTTONUP = 524;
    public const int WM_XBUTTONDBLCLK = 525;
    public const int WM_MOUSELAST = 525;
    public const int WM_PARENTNOTIFY = 528;
    public const int WM_ENTERMENULOOP = 529;
    public const int WM_EXITMENULOOP = 530;
    public const int WM_NEXTMENU = 531;
    public const int WM_SIZING = 532;
    public const int WM_CAPTURECHANGED = 533;
    public const int WM_MOVING = 534;
    public const int WM_MOUSEHOVER = 673;
    public const int WM_MOUSELEAVE = 675;
    public const int WM_NCMOUSEHOVER = 672;
    public const int WM_NCMOUSELEAVE = 674;
    public const int WM_CUT = 768;
    public const int WM_COPY = 769;
    public const int WM_PASTE = 770;
    public const int WM_CLEAR = 771;
    public const int WM_UNDO = 772;
    public const int WM_RENDERFORMAT = 773;
    public const int WM_RENDERALLFORMATS = 774;
    public const int WM_DESTROYCLIPBOARD = 775;
    public const int WM_DRAWCLIPBOARD = 776;
    public const int WM_PAINTCLIPBOARD = 777;
    public const int WM_VSCROLLCLIPBOARD = 778;
    public const int WM_SIZECLIPBOARD = 779;
    public const int WM_ASKCBFORMATNAME = 780;
    public const int WM_CHANGECBCHAIN = 781;
    public const int WM_HSCROLLCLIPBOARD = 782;
    public const int WM_QUERYNEWPALETTE = 783;
    public const int WM_PALETTEISCHANGING = 784;
    public const int WM_PALETTECHANGED = 785;
    public const int WM_HOTKEY = 786;
    public const int WM_PRINT = 791;
    public const int WM_PRINTCLIENT = 792;
    public const int WM_APPCOMMAND = 793;
    public const int WM_THEMECHANGED = 794;
    public const int WM_USER = 1024;
    public const int PRF_CHECKVISIBLE = 1;
    public const int PRF_NONCLIENT = 2;
    public const int PRF_CLIENT = 4;
    public const int PRF_ERASEBKGND = 8;
    public const int PRF_CHILDREN = 16;
    public const int PRF_OWNED = 32;
    public const int TB_ADDBUTTONS = 1092;
    public const int TB_GETITEMRECT = 1053;
    public const int TB_GETEXTENDEDSTYLE = 1109;
    public const int TB_SETEXTENDEDSTYLE = 1108;
    public const int TB_GETBUTTONINFO = 1087;
    public const int TB_SETBUTTONINFO = 1088;
    public const int TB_GETBUTTONSIZE = 1082;
    public const int TB_SETSTYLE = 1080;
    public const int TB_GETSTYLE = 1081;
    public const int TBSTYLE_CUSTOMERASE = 8192;
    public const int TBSTYLE_TRANSPARENT = 32768;
    public const int TBSTYLE_EX_DRAWDDARROWS = 1;
    public const int TBSTYLE_EX_MIXEDBUTTONS = 8;
    public const int TBSTYLE_EX_HIDECLIPPEDBUTTONS = 16;
    public const int TBSTYLE_EX_DOUBLEBUFFER = 128;
    public const int TBIF_IMAGE = 1;
    public const int TBIF_STYLE = 8;
    public const int TBIF_SIZE = 64;
    public const int I_IMAGECALLBACK = -1;
    public const int I_IMAGENONE = -2;
    public const byte TBSTYLE_BUTTON = 0;
    public const byte TBSTYLE_SEP = 1;
    public const byte TBSTYLE_CHECK = 2;
    public const byte TBSTYLE_GROUP = 4;
    public const byte TBSTYLE_CHECKGROUP = 6;
    public const byte TBSTYLE_DROPDOWN = 8;
    public const byte TBSTYLE_AUTOSIZE = 16;
    public const byte TBSTYLE_NOPREFIX = 32;
    public const byte BTNS_BUTTON = 0;
    public const byte BTNS_SEP = 1;
    public const byte BTNS_CHECK = 2;
    public const byte BTNS_GROUP = 4;
    public const byte BTNS_CHECKGROUP = 6;
    public const byte BTNS_DROPDOWN = 8;
    public const byte BTNS_AUTOSIZE = 16;
    public const byte BTNS_NOPREFIX = 32;
    public const byte BTNS_SHOWTEXT = 64;
    public const byte BTNS_WHOLEDROPDOWN = 128;
    public const int LVM_FIRST = 4096;
    public const int LVM_INSERTITEMA = 4103;
    public const int LVM_DELETEITEM = 4104;
    public const int LVM_DELETEALLITEMS = 4105;
    public const int LVM_SETCOLUMN = 4122;
    public const int LVM_INSERTCOLUMN = 4123;
    public const int LVM_DELETECOLUMN = 4124;
    public const int LVM_SETCOLUMNWIDTH = 4126;
    public const int LVM_GETHEADER = 4127;
    public const int LVM_SETCOLUMNORDERARRAY = 4154;
    public const int LVM_INSERTITEMW = 4173;
    public const int LVM_SETCOLUMNW = 4192;
    public const int LVM_INSERTCOLUMNW = 4193;
    public const int LVM_EDITLABEL = 4214;
    public const int LVM_CANCELEDITLABEL = 4275;
    public const int LVCF_FMT = 1;
    public const int LVCF_WIDTH = 2;
    public const int LVCF_TEXT = 4;
    public const int LVCF_SUBITEM = 8;
    public const int LVCF_IMAGE = 16;
    public const int LVCF_ORDER = 32;
    public const int LVCFMT_LEFT = 0;
    public const int LVCFMT_RIGHT = 1;
    public const int LVCFMT_CENTER = 2;
    public const int LVCFMT_JUSTIFYMASK = 3;
    public const int LVCFMT_IMAGE = 2048;
    public const int LVCFMT_BITMAP_ON_RIGHT = 4096;
    public const int LVCFMT_COL_HAS_IMAGES = 32768;
    public const int HDI_WIDTH = 1;
    public const int HDI_HEIGHT = 1;
    public const int HDI_TEXT = 2;
    public const int HDI_FORMAT = 4;
    public const int HDI_LPARAM = 8;
    public const int HDI_BITMAP = 16;
    public const int HDI_IMAGE = 32;
    public const int HDI_DI_SETITEM = 64;
    public const int HDI_ORDER = 128;
    public const int HDI_FILTER = 256;
    public const int HDF_LEFT = 0;
    public const int HDF_RIGHT = 1;
    public const int HDF_CENTER = 2;
    public const int HDF_JUSTIFYMASK = 3;
    public const int HDF_RTLREADING = 4;
    public const int HDF_OWNERDRAW = 32768;
    public const int HDF_STRING = 16384;
    public const int HDF_BITMAP = 8192;
    public const int HDF_BITMAP_ON_RIGHT = 4096;
    public const int HDF_IMAGE = 2048;
    public const int HDF_SORTUP = 1024;
    public const int HDF_SORTDOWN = 512;
    public const int HDS_HORZ = 0;
    public const int HDS_BUTTONS = 2;
    public const int HDS_HOTTRACK = 4;
    public const int HDS_HIDDEN = 8;
    public const int HDS_DRAGDROP = 64;
    public const int HDS_FULLDRAG = 128;
    public const int HDS_FILTERBAR = 256;
    public const int HDS_FLAT = 512;
    public const uint HDN_FIRST = 4294966996;
    public const uint HDM_INSERTITEMA = 4609;
    public const uint HDM_INSERTITEMW = 4618;
    public const uint HDN_ITEMCHANGINGA = 4294966996;
    public const uint HDN_ITEMCHANGINGW = 4294966976;
    public const uint HDN_ITEMCHANGEDA = 4294966995;
    public const uint HDN_ITEMCHANGEDW = 4294966975;
    public const uint HDN_BEGINTRACKA = 4294966990;
    public const uint HDN_BEGINTRACKW = 4294966970;
    public const uint HDN_ENDTRACKA = 4294966989;
    public const uint HDN_ENDTRACKW = 4294966969;
    public const uint HDN_TRACKA = 4294966988;
    public const uint HDN_TRACKW = 4294966968;
    public const uint HDN_BEGINDRAG = 4294966986;
    public const uint HDN_ENDDRAG = 4294966985;
    public const uint HDN_DIVIDERDBLCLICKA = 4294966991;
    public const uint HDN_DIVIDERDBLCLICKW = 4294966971;
    public const int HDM_FIRST = 4608;
    public const int HDM_GETITEMA = 4611;
    public const int HDM_GETITEMRECT = 4615;
    public const int HDM_GETITEMW = 4619;
    public const int HDM_ORDERTOINDEX = 4623;
    public const int HDM_LAYOUT = 4613;
    public const uint RDW_INVALIDATE = 1;
    public const uint RDW_INTERNALPAINT = 2;
    public const uint RDW_ERASE = 4;
    public const uint RDW_VALIDATE = 8;
    public const uint RDW_NOINTERNALPAINT = 16;
    public const uint RDW_NOERASE = 32;
    public const uint RDW_NOCHILDREN = 64;
    public const uint RDW_ALLCHILDREN = 128;
    public const uint RDW_UPDATENOW = 256;
    public const uint RDW_ERASENOW = 512;
    public const uint RDW_FRAME = 1024;
    public const uint RDW_NOFRAME = 2048;
    public const uint SWP_NOSIZE = 1;
    public const uint SWP_NOMOVE = 2;
    public const uint SWP_NOZORDER = 4;
    public const uint SWP_NOREDRAW = 8;
    public const uint SWP_NOACTIVATE = 16;
    public const uint SWP_FRAMECHANGED = 32;
    public const uint SWP_SHOWWINDOW = 64;
    public const uint SWP_HIDEWINDOW = 128;
    public const uint SWP_NOCOPYBITS = 256;
    public const uint SWP_NOOWNERZORDER = 512;
    public const uint SWP_NOSENDCHANGING = 1024;
    public const uint SWP_DRAWFRAME = 32;
    public const uint SWP_NOREPOSITION = 512;
    public const uint SWP_DEFERERASE = 8192;
    public const uint SWP_ASYNCWINDOWPOS = 16384;
    public const int HWND_TOP = 0;
    public const int HWND_BOTTOM = 1;
    public const int HWND_TOPMOST = -1;
    public const int HWND_NOTOPMOST = -2;
    public const int FLASHW_STOP = 0;
    public const int FLASHW_CAPTION = 1;
    public const int FLASHW_TRAY = 2;
    public const int FLASHW_ALL = 3;
    public const int FLASHW_TIMER = 4;
    public const int FLASHW_TIMERNOFG = 12;
    public const int AW_HOR_POSITIVE = 1;
    public const int AW_HOR_NEGATIVE = 2;
    public const int AW_VER_POSITIVE = 4;
    public const int AW_VER_NEGATIVE = 8;
    public const int AW_CENTER = 16;
    public const int AW_HIDE = 65536;
    public const int AW_ACTIVATE = 131072;
    public const int AW_SLIDE = 262144;
    public const int AW_BLEND = 524288;
    public const int IMAGE_BITMAP = 0;
    public const int IMAGE_ICON = 1;
    public const int IMAGE_CURSOR = 2;
    public const int IMAGE_ENHMETAFILE = 3;
    public const int LR_DEFAULTCOLOR = 0;
    public const int LR_MONOCHROME = 1;
    public const int LR_COLOR = 2;
    public const int LR_COPYRETURNORG = 4;
    public const int LR_COPYDELETEORG = 8;
    public const int LR_LOADFROMFILE = 16;
    public const int LR_LOADTRANSPARENT = 32;
    public const int LR_DEFAULTSIZE = 64;
    public const int LR_VGACOLOR = 128;
    public const int LR_LOADMAP3DCOLORS = 4096;
    public const int LR_CREATEDIBSECTION = 8192;
    public const int LR_COPYFROMRESOURCE = 16384;
    public const int LR_SHARED = 32768;
    public const int OBM_CLOSE = 32754;
    public const int OBM_UPARROW = 32753;
    public const int OBM_DNARROW = 32752;
    public const int OBM_RGARROW = 32751;
    public const int OBM_LFARROW = 32750;
    public const int OBM_REDUCE = 32749;
    public const int OBM_ZOOM = 32748;
    public const int OBM_RESTORE = 32747;
    public const int OBM_REDUCED = 32746;
    public const int OBM_ZOOMD = 32745;
    public const int OBM_RESTORED = 32744;
    public const int OBM_UPARROWD = 32743;
    public const int OBM_DNARROWD = 32742;
    public const int OBM_RGARROWD = 32741;
    public const int OBM_LFARROWD = 32740;
    public const int OBM_MNARROW = 32739;
    public const int OBM_COMBO = 32738;
    public const int OBM_UPARROWI = 32737;
    public const int OBM_DNARROWI = 32736;
    public const int OBM_RGARROWI = 32735;
    public const int OBM_LFARROWI = 32734;
    public const int OBM_OLD_CLOSE = 32767;
    public const int OBM_SIZE = 32766;
    public const int OBM_OLD_UPARROW = 32765;
    public const int OBM_OLD_DNARROW = 32764;
    public const int OBM_OLD_RGARROW = 32763;
    public const int OBM_OLD_LFARROW = 32762;
    public const int OBM_BTSIZE = 32761;
    public const int OBM_CHECK = 32760;
    public const int OBM_CHECKBOXES = 32759;
    public const int OBM_BTNCORNERS = 32758;
    public const int OBM_OLD_REDUCE = 32757;
    public const int OBM_OLD_ZOOM = 32756;
    public const int OBM_OLD_RESTORE = 32755;
    public const int NIIF_NONE = 0;
    public const int NIIF_INFO = 1;
    public const int NIIF_WARNING = 2;
    public const int NIIF_ERROR = 3;
    public const int NIIF_ICON_MASK = 15;
    public const int NIIF_NOSOUND = 16;
    public const int NIN_SELECT = 1024;
    public const int NINF_KEY = 1;
    public const int NIN_KEYSELECT = 1025;
    public const int NIN_BALLOONSHOW = 1026;
    public const int NIN_BALLOONHIDE = 1027;
    public const int NIN_BALLOONTIMEOUT = 1028;
    public const int NIN_BALLOONUSERCLICK = 1029;
    public const int NOTIFYICON_VERSION = 3;
    public const int TPM_LEFTBUTTON = 0;
    public const int TPM_RIGHTBUTTON = 2;
    public const int TPM_LEFTALIGN = 0;
    public const int TPM_CENTERALIGN = 4;
    public const int TPM_RIGHTALIGN = 8;
    public const int TPM_TOPALIGN = 0;
    public const int TPM_VCENTERALIGN = 16;
    public const int TPM_BOTTOMALIGN = 32;
    public const int TPM_HORIZONTAL = 0;
    public const int TPM_VERTICAL = 64;
    public const int TPM_NONOTIFY = 128;
    public const int TPM_RETURNCMD = 256;
    public const int TPM_RECURSE = 1;
    public const int TPM_HORPOSANIMATION = 1024;
    public const int TPM_HORNEGANIMATION = 2048;
    public const int TPM_VERPOSANIMATION = 4096;
    public const int TPM_VERNEGANIMATION = 8192;
    public const int TPM_NOANIMATION = 16384;
    public const int TPM_LAYOUTRTL = 32768;
    public const int GWL_WNDPROC = -4;
    public const int GWL_HINSTANCE = -6;
    public const int GWL_HWNDPARENT = -8;
    public const int GWL_STYLE = -16;
    public const int GWL_EXSTYLE = -20;
    public const int GWL_USERDATA = -21;
    public const int GWL_ID = -12;
    public const int WS_OVERLAPPED = 0;
    public const int WS_POPUP = -2147483648;
    public const int WS_CHILD = 1073741824;
    public const int WS_MINIMIZE = 536870912;
    public const int WS_VISIBLE = 268435456;
    public const int WS_DISABLED = 134217728;
    public const int WS_CLIPSIBLINGS = 67108864;
    public const int WS_CLIPCHILDREN = 33554432;
    public const int WS_MAXIMIZE = 16777216;
    public const int WS_CAPTION = 12582912;
    public const int WS_BORDER = 8388608;
    public const int WS_DLGFRAME = 4194304;
    public const int WS_VSCROLL = 2097152;
    public const int WS_HSCROLL = 1048576;
    public const int WS_SYSMENU = 524288;
    public const int WS_THICKFRAME = 262144;
    public const int WS_GROUP = 131072;
    public const int WS_TABSTOP = 65536;
    public const int WS_MINIMIZEBOX = 131072;
    public const int WS_MAXIMIZEBOX = 65536;
    public const int WS_TILED = 0;
    public const int WS_ICONIC = 536870912;
    public const int WS_SIZEBOX = 262144;
    public const int WS_TILEDWINDOW = 13565952;
    public const int WS_OVERLAPPEDWINDOW = 13565952;
    public const int WS_POPUPWINDOW = -2138570752;
    public const int WS_CHILDWINDOW = 1073741824;
    public const int WS_EX_DLGMODALFRAME = 1;
    public const int WS_EX_NOPARENTNOTIFY = 4;
    public const int WS_EX_TOPMOST = 8;
    public const int WS_EX_ACCEPTFILES = 16;
    public const int WS_EX_TRANSPARENT = 32;
    public const int WS_EX_MDICHILD = 64;
    public const int WS_EX_TOOLWINDOW = 128;
    public const int WS_EX_WINDOWEDGE = 256;
    public const int WS_EX_CLIENTEDGE = 512;
    public const int WS_EX_CONTEXTHELP = 1024;
    public const int WS_EX_RIGHT = 4096;
    public const int WS_EX_LEFT = 0;
    public const int WS_EX_RTLREADING = 8192;
    public const int WS_EX_LTRREADING = 0;
    public const int WS_EX_LEFTSCROLLBAR = 16384;
    public const int WS_EX_RIGHTSCROLLBAR = 0;
    public const int WS_EX_CONTROLPARENT = 65536;
    public const int WS_EX_STATICEDGE = 131072;
    public const int WS_EX_APPWINDOW = 262144;
    public const int WS_EX_OVERLAPPEDWINDOW = 768;
    public const int WS_EX_PALETTEWINDOW = 392;
    public const int WS_EX_LAYERED = 524288;
    public const int WS_EX_NOINHERITLAYOUT = 1048576;
    public const int WS_EX_LAYOUTRTL = 4194304;
    public const int WS_EX_COMPOSITED = 33554432;
    public const int WS_EX_NOACTIVATE = 134217728;
    public const int SB_HORZ = 0;
    public const int SB_VERT = 1;
    public const int SB_CTL = 2;
    public const int SB_BOTH = 3;
    public const int SB_LINEUP = 0;
    public const int SB_LINELEFT = 0;
    public const int SB_LINEDOWN = 1;
    public const int SB_LINERIGHT = 1;
    public const int SB_PAGEUP = 2;
    public const int SB_PAGELEFT = 2;
    public const int SB_PAGEDOWN = 3;
    public const int SB_PAGERIGHT = 3;
    public const int SB_THUMBPOSITION = 4;
    public const int SB_THUMBTRACK = 5;
    public const int SB_TOP = 6;
    public const int SB_LEFT = 6;
    public const int SB_BOTTOM = 7;
    public const int SB_RIGHT = 7;
    public const int SB_ENDSCROLL = 8;
    public const int SIF_RANGE = 1;
    public const int SIF_PAGE = 2;
    public const int SIF_POS = 4;
    public const int SIF_DISABLENOSCROLL = 8;
    public const int SIF_TRACKPOS = 16;
    public const int SIF_ALL = 23;
    public const int SW_SCROLLCHILDREN = 1;
    public const int SW_INVALIDATE = 2;
    public const int SW_ERASE = 4;
    public const int SW_SMOOTHSCROLL = 16;
    public const uint CLR_NONE = 4294967295;
    public const uint CLR_DEFAULT = 4278190080;
    public const uint ILD_NORMAL = 0;
    public const uint ILD_TRANSPARENT = 1;
    public const uint ILD_MASK = 16;
    public const uint ILD_IMAGE = 32;
    public const uint ILD_ROP = 64;
    public const uint ILD_BLEND25 = 2;
    public const uint ILD_BLEND50 = 4;
    public const uint ILD_OVERLAYMASK = 3840;
    public const uint ILD_PRESERVEALPHA = 4096;
    public const uint ILD_SCALE = 8192;
    public const uint ILD_DPISCALE = 16384;
    public const uint ILD_SELECTED = 4;
    public const uint ILD_FOCUS = 2;
    public const uint ILD_BLEND = 4;
    public const uint CLR_HILIGHT = 4278190080;
    public const uint SRCCOPY = 13369376;
    public const uint SRCPAINT = 15597702;
    public const uint SRCAND = 8913094;
    public const uint SRCINVERT = 6684742;
    public const uint SRCERASE = 4457256;
    public const uint NOTSRCCOPY = 3342344;
    public const uint NOTSRCERASE = 1114278;
    public const uint MERGECOPY = 12583114;
    public const uint MERGEPAINT = 12255782;
    public const uint PATCOPY = 15728673;
    public const uint PATPAINT = 16452105;
    public const uint PATINVERT = 5898313;
    public const uint DSTINVERT = 5570569;
    public const uint BLACKNESS = 66;
    public const uint WHITENESS = 16711778;
    public const uint NOMIRRORBITMAP = 2147483648;
    public const uint CAPTUREBLT = 1073741824;
    public const int GW_HWNDFIRST = 0;
    public const int GW_HWNDLAST = 1;
    public const int GW_HWNDNEXT = 2;
    public const int GW_HWNDPREV = 3;
    public const int GW_OWNER = 4;
    public const int GW_CHILD = 5;
    public const int GW_ENABLEDPOPUP = 6;
    public const int GW_MAX = 6;
    public const int QS_KEY = 1;
    public const int QS_MOUSEMOVE = 2;
    public const int QS_MOUSEBUTTON = 4;
    public const int QS_POSTMESSAGE = 8;
    public const int QS_TIMER = 16;
    public const int QS_PAINT = 32;
    public const int QS_SENDMESSAGE = 64;
    public const int QS_HOTKEY = 128;
    public const int QS_ALLPOSTMESSAGE = 256;
    public const int QS_RAWINPUT = 1024;
    public const int QS_MOUSE = 6;
    public const int QS_INPUT = 1031;
    public const int QS_ALLEVENTS = 1215;
    public const int QS_ALLINPUT = 1279;
    public const int WAIT_OBJECT_0 = 0;
    public const uint INFINITE = 4294967295;
    public const int CFM_ANIMATION = 262144;
    public const int CFM_BACKCOLOR = 67108864;
    public const int CFM_CHARSET = 134217728;
    public const int CFM_COLOR = 1073741824;
    public const int CFM_FACE = 536870912;
    public const int CFM_KERNING = 1048576;
    public const int CFM_LCID = 33554432;
    public const int CFM_OFFSET = 268435456;
    public const int CFM_REVAUTHOR = 32768;
    public const uint CFM_SIZE = 2147483648;
    public const int CFM_SPACING = 2097152;
    public const int CFM_STYLE = 524288;
    public const int CFM_UNDERLINETYPE = 8388608;
    public const int CFM_WEIGHT = 4194304;
    public const int CFM_ALLCAPS = 128;
    public const int CFM_BOLD = 1;
    public const int CFM_DISABLED = 8192;
    public const int CFM_EMBOSS = 2048;
    public const int CFM_HIDDEN = 256;
    public const int CFM_IMPRINT = 4096;
    public const int CFM_ITALIC = 2;
    public const int CFM_LINK = 32;
    public const int CFM_OUTLINE = 512;
    public const int CFM_PROTECTED = 16;
    public const int CFM_REVISED = 16384;
    public const int CFM_SHADOW = 1024;
    public const int CFM_SMALLCAPS = 64;
    public const int CFM_STRIKEOUT = 8;
    public const int CFE_SUBSCRIPT = 65536;
    public const int CFE_SUPERSCRIPT = 131072;
    public const int CFM_SUBSCRIPT = 196608;
    public const int CFM_SUPERSCRIPT = 196608;
    public const int CFE_ALLCAPS = 128;
    public const int CFE_AUTOBACKCOLOR = 67108864;
    public const int CFE_AUTOCOLOR = 1073741824;
    public const int CFE_BOLD = 1;
    public const int CFE_DISABLED = 8192;
    public const int CFE_EMBOSS = 2048;
    public const int CFE_HIDDEN = 256;
    public const int CFE_IMPRINT = 4096;
    public const int CFE_ITALIC = 2;
    public const int CFE_LINK = 32;
    public const int CFE_OUTLINE = 512;
    public const int CFE_PROTECTED = 16;
    public const int CFE_REVISED = 16384;
    public const int CFE_SHADOW = 1024;
    public const int CFE_SMALLCAPS = 64;
    public const int CFE_STRIKEOUT = 8;
    public const int CFE_UNDERLINE = 4;
    public const int CFU_CF1UNDERLINE = 255;
    public const int CFU_UNDERLINE = 1;
    public const int CFU_UNDERLINEDOTTED = 4;
    public const int CFU_UNDERLINEDOUBLE = 3;
    public const int CFU_UNDERLINENONE = 0;
    public const int CFU_UNDERLINEWORD = 2;
    public const int SCF_SELECTION = 1;
    public const int SCF_WORD = 2;
    public const int SCF_DEFAULT = 0;
    public const int SCF_ALL = 4;
    public const int SCF_USEUIRULES = 8;
    public const int SCF_ASSOCIATEFONT = 16;
    public const int SCF_NOKBUPDATE = 32;
    public const int EM_SETCHARFORMAT = 1092;
    public const int EN_LINK = 1803;
    public const int EM_GETCHARFORMAT = 1082;
    public const int EM_GETSEL = 176;
    public const int EM_SETSEL = 177;
    public const int TTN_FIRST = -520;
    public const int TTN_LAST = -549;
    public const int TTS_ALWAYSTIP = 1;
    public const int TTS_NOPREFIX = 2;
    public const int TTS_NOANIMATE = 16;
    public const int TTS_NOFADE = 32;
    public const int TTS_BALLOON = 64;
    public const int TTS_CLOSE = 128;
    public const int TTF_IDISHWND = 1;
    public const int TTF_CENTERTIP = 2;
    public const int TTF_RTLREADING = 4;
    public const int TTF_SUBCLASS = 16;
    public const int TTF_TRACK = 32;
    public const int TTF_ABSOLUTE = 128;
    public const int TTF_TRANSPARENT = 256;
    public const int TTF_PARSELINKS = 4096;
    public const int TTF_DI_SETITEM = 32768;
    public const int TTDT_AUTOMATIC = 0;
    public const int TTDT_RESHOW = 1;
    public const int TTDT_AUTOPOP = 2;
    public const int TTDT_INITIAL = 3;
    public const int TTI_NONE = 0;
    public const int TTI_INFO = 1;
    public const int TTI_WARNING = 2;
    public const int TTI_ERROR = 3;
    public const int TTM_ACTIVATE = 1025;
    public const int TTM_SETDELAYTIME = 1027;
    public const int TTM_ADDTOOLA = 1028;
    public const int TTM_ADDTOOLW = 1074;
    public const int TTM_DELTOOLA = 1029;
    public const int TTM_DELTOOLW = 1075;
    public const int TTM_NEWTOOLRECTA = 1030;
    public const int TTM_NEWTOOLRECTW = 1076;
    public const int TTM_RELAYEVENT = 1031;
    public const int TTM_GETTOOLINFOA = 1032;
    public const int TTM_GETTOOLINFOW = 1077;
    public const int TTM_SETTOOLINFOA = 1033;
    public const int TTM_SETTOOLINFOW = 1078;
    public const int TTM_HITTESTA = 1034;
    public const int TTM_HITTESTW = 1079;
    public const int TTM_GETTEXTA = 1035;
    public const int TTM_GETTEXTW = 1080;
    public const int TTM_UPDATETIPTEXTA = 1036;
    public const int TTM_UPDATETIPTEXTW = 1081;
    public const int TTM_GETTOOLCOUNT = 1037;
    public const int TTM_ENUMTOOLSA = 1038;
    public const int TTM_ENUMTOOLSW = 1082;
    public const int TTM_GETCURRENTTOOLA = 1039;
    public const int TTM_GETCURRENTTOOLW = 1083;
    public const int TTM_WINDOWFROMPOINT = 1040;
    public const int TTM_TRACKACTIVATE = 1041;
    public const int TTM_TRACKPOSITION = 1042;
    public const int TTM_SETTIPBKCOLOR = 1043;
    public const int TTM_SETTIPTEXTCOLOR = 1044;
    public const int TTM_GETDELAYTIME = 1045;
    public const int TTM_GETTIPBKCOLOR = 1046;
    public const int TTM_GETTIPTEXTCOLOR = 1047;
    public const int TTM_SETMAXTIPWIDTH = 1048;
    public const int TTM_GETMAXTIPWIDTH = 1049;
    public const int TTM_SETMARGIN = 1050;
    public const int TTM_GETMARGIN = 1051;
    public const int TTM_POP = 1052;
    public const int TTM_UPDATE = 1053;
    public const int TTM_GETBUBBLESIZE = 1054;
    public const int TTM_ADJUSTRECT = 1055;
    public const int TTM_SETTITLEA = 1056;
    public const int TTM_SETTITLEW = 1057;
    public const int TTM_POPUP = 1058;
    public const int TTM_GETTITLE = 1059;
    public const int TTN_GETDISPINFOA = -520;
    public const int TTN_GETDISPINFOW = -530;
    public const int TTN_SHOW = -521;
    public const int TTN_POP = -522;
    public const int TTN_LINKCLICK = -523;
    public const int TTN_NEEDTEXTA = -520;
    public const int TTN_NEEDTEXTW = -530;
    public const int GR_GDIOBJECTS = 0;
    public const int GR_USEROBJECTS = 1;
    public const int HTERROR = -2;
    public const int HTTRANSPARENT = -1;
    public const int HTNOWHERE = 0;
    public const int HTCLIENT = 1;
    public const int HTCAPTION = 2;
    public const int HTSYSMENU = 3;
    public const int HTGROWBOX = 4;
    public const int HTSIZE = 4;
    public const int HTMENU = 5;
    public const int HTHSCROLL = 6;
    public const int HTVSCROLL = 7;
    public const int HTMINBUTTON = 8;
    public const int HTMAXBUTTON = 9;
    public const int HTLEFT = 10;
    public const int HTRIGHT = 11;
    public const int HTTOP = 12;
    public const int HTTOPLEFT = 13;
    public const int HTTOPRIGHT = 14;
    public const int HTBOTTOM = 15;
    public const int HTBOTTOMLEFT = 16;
    public const int HTBOTTOMRIGHT = 17;
    public const int HTBORDER = 18;
    public const int HTREDUCE = 8;
    public const int HTZOOM = 9;
    public const int HTSIZEFIRST = 10;
    public const int HTSIZELAST = 17;
    public const int HTOBJECT = 19;
    public const int HTCLOSE = 20;
    public const int HTHELP = 21;
    public const int WA_INACTIVE = 0;
    public const int WA_ACTIVE = 1;
    public const int WA_CLICKACTIVE = 2;
    public const int MA_ACTIVATE = 1;
    public const int MA_ACTIVATEANDEAT = 2;
    public const int MA_NOACTIVATE = 3;
    public const int MA_NOACTIVATEANDEAT = 4;
    public const int SW_HIDE = 0;
    public const int SW_SHOWNORMAL = 1;
    public const int SW_NORMAL = 1;
    public const int SW_SHOWMINIMIZED = 2;
    public const int SW_SHOWMAXIMIZED = 3;
    public const int SW_MAXIMIZE = 3;
    public const int SW_SHOWNOACTIVATE = 4;
    public const int SW_SHOW = 5;
    public const int SW_MINIMIZE = 6;
    public const int SW_SHOWMINNOACTIVE = 7;
    public const int SW_SHOWNA = 8;
    public const int SW_RESTORE = 9;
    public const int SW_SHOWDEFAULT = 10;
    public const int SW_FORCEMINIMIZE = 11;
    public const int CS_VREDRAW = 1;
    public const int CS_HREDRAW = 2;
    public const int CS_DBLCLKS = 8;
    public const int CS_OWNDC = 32;
    public const int CS_CLASSDC = 64;
    public const int CS_PARENTDC = 128;
    public const int CS_NOCLOSE = 512;
    public const int CS_SAVEBITS = 2048;
    public const int CS_BYTEALIGNCLIENT = 4096;
    public const int CS_BYTEALIGNWINDOW = 8192;
    public const int CS_GLOBALCLASS = 16384;
    public const int CS_IME = 65536;
    public const int CS_DROPSHADOW = 131072;
    public const int SC_SIZE = 61440;
    public const int SC_MOVE = 61456;
    public const int SC_MINIMIZE = 61472;
    public const int SC_MAXIMIZE = 61488;
    public const int SC_NEXTWINDOW = 61504;
    public const int SC_PREVWINDOW = 61520;
    public const int SC_CLOSE = 61536;
    public const int SC_VSCROLL = 61552;
    public const int SC_HSCROLL = 61568;
    public const int SC_MOUSEMENU = 61584;
    public const int SC_KEYMENU = 61696;
    public const int SC_ARRANGE = 61712;
    public const int SC_RESTORE = 61728;
    public const int SC_TASKLIST = 61744;
    public const int SC_SCREENSAVE = 61760;
    public const int SC_HOTKEY = 61776;
    public const int SC_DEFAULT = 61792;
    public const int SC_MONITORPOWER = 61808;
    public const int SC_CONTEXTHELP = 61824;
    public const int SC_SEPARATOR = 61455;
    public const int DCX_WINDOW = 1;
    public const int DCX_CACHE = 2;
    public const int DCX_NORESETATTRS = 4;
    public const int DCX_CLIPCHILDREN = 8;
    public const int DCX_CLIPSIBLINGS = 16;
    public const int DCX_PARENTCLIP = 32;
    public const int DCX_EXCLUDERGN = 64;
    public const int DCX_INTERSECTRGN = 128;
    public const int DCX_EXCLUDEUPDATE = 256;
    public const int DCX_INTERSECTUPDATE = 512;
    public const int DCX_LOCKWINDOWUPDATE = 1024;
    public const int DCX_VALIDATE = 2097152;
    public const uint FILE_SHARE_READ = 1;
    public const uint FILE_SHARE_WRITE = 2;
    public const uint CREATE_NEW = 1;
    public const uint CREATE_ALWAYS = 2;
    public const uint OPEN_EXISTING = 3;
    public const uint OPEN_ALWAYS = 4;
    public const uint TRUNCATE_EXISTING = 5;
    public const uint FILE_FLAG_WRITE_THROUGH = 2147483648;
    public const uint FILE_FLAG_OVERLAPPED = 1073741824;
    public const uint FILE_FLAG_NO_BUFFERING = 536870912;
    public const uint FILE_FLAG_RANDOM_ACCESS = 268435456;
    public const uint FILE_FLAG_SEQUENTIAL_SCAN = 134217728;
    public const uint FILE_FLAG_DELETE_ON_CLOSE = 67108864;
    public const uint FILE_FLAG_BACKUP_SEMANTICS = 33554432;
    public const uint FILE_FLAG_POSIX_SEMANTICS = 16777216;
    public const uint FILE_FLAG_OPEN_REPARSE_POINT = 2097152;
    public const uint FILE_FLAG_OPEN_NO_RECALL = 1048576;
    public const int SPI_GETBEEP = 1;
    public const int SPI_SETBEEP = 2;
    public const int SPI_GETMOUSE = 3;
    public const int SPI_SETMOUSE = 4;
    public const int SPI_GETBORDER = 5;
    public const int SPI_SETBORDER = 6;
    public const int SPI_GETKEYBOARDSPEED = 10;
    public const int SPI_SETKEYBOARDSPEED = 11;
    public const int SPI_LANGDRIVER = 12;
    public const int SPI_ICONHORIZONTALSPACING = 13;
    public const int SPI_GETSCREENSAVETIMEOUT = 14;
    public const int SPI_SETSCREENSAVETIMEOUT = 15;
    public const int SPI_GETSCREENSAVEACTIVE = 16;
    public const int SPI_SETSCREENSAVEACTIVE = 17;
    public const int SPI_GETGRIDGRANULARITY = 18;
    public const int SPI_SETGRIDGRANULARITY = 19;
    public const int SPI_SETDESKWALLPAPER = 20;
    public const int SPI_SETDESKPATTERN = 21;
    public const int SPI_GETKEYBOARDDELAY = 22;
    public const int SPI_SETKEYBOARDDELAY = 23;
    public const int SPI_ICONVERTICALSPACING = 24;
    public const int SPI_GETICONTITLEWRAP = 25;
    public const int SPI_SETICONTITLEWRAP = 26;
    public const int SPI_GETMENUDROPALIGNMENT = 27;
    public const int SPI_SETMENUDROPALIGNMENT = 28;
    public const int SPI_SETDOUBLECLKWIDTH = 29;
    public const int SPI_SETDOUBLECLKHEIGHT = 30;
    public const int SPI_GETICONTITLELOGFONT = 31;
    public const int SPI_SETDOUBLECLICKTIME = 32;
    public const int SPI_SETMOUSEBUTTONSWAP = 33;
    public const int SPI_SETICONTITLELOGFONT = 34;
    public const int SPI_GETFASTTASKSWITCH = 35;
    public const int SPI_SETFASTTASKSWITCH = 36;
    public const int SPI_SETDRAGFULLWINDOWS = 37;
    public const int SPI_GETDRAGFULLWINDOWS = 38;
    public const int SPI_GETNONCLIENTMETRICS = 41;
    public const int SPI_SETNONCLIENTMETRICS = 42;
    public const int SPI_GETMINIMIZEDMETRICS = 43;
    public const int SPI_SETMINIMIZEDMETRICS = 44;
    public const int SPI_GETICONMETRICS = 45;
    public const int SPI_SETICONMETRICS = 46;
    public const int SPI_SETWORKAREA = 47;
    public const int SPI_GETWORKAREA = 48;
    public const int SPI_SETPENWINDOWS = 49;
    public const int SPI_GETHIGHCONTRAST = 66;
    public const int SPI_SETHIGHCONTRAST = 67;
    public const int SPI_GETKEYBOARDPREF = 68;
    public const int SPI_SETKEYBOARDPREF = 69;
    public const int SPI_GETSCREENREADER = 70;
    public const int SPI_SETSCREENREADER = 71;
    public const int SPI_GETANIMATION = 72;
    public const int SPI_SETANIMATION = 73;
    public const int SPI_GETFONTSMOOTHING = 74;
    public const int SPI_SETFONTSMOOTHING = 75;
    public const int SPI_SETDRAGWIDTH = 76;
    public const int SPI_SETDRAGHEIGHT = 77;
    public const int SPI_SETHANDHELD = 78;
    public const int SPI_GETLOWPOWERTIMEOUT = 79;
    public const int SPI_GETPOWEROFFTIMEOUT = 80;
    public const int SPI_SETLOWPOWERTIMEOUT = 81;
    public const int SPI_SETPOWEROFFTIMEOUT = 82;
    public const int SPI_GETLOWPOWERACTIVE = 83;
    public const int SPI_GETPOWEROFFACTIVE = 84;
    public const int SPI_SETLOWPOWERACTIVE = 85;
    public const int SPI_SETPOWEROFFACTIVE = 86;
    public const int SPI_SETCURSORS = 87;
    public const int SPI_SETICONS = 88;
    public const int SPI_GETDEFAULTINPUTLANG = 89;
    public const int SPI_SETDEFAULTINPUTLANG = 90;
    public const int SPI_SETLANGTOGGLE = 91;
    public const int SPI_GETWINDOWSEXTENSION = 92;
    public const int SPI_SETMOUSETRAILS = 93;
    public const int SPI_GETMOUSETRAILS = 94;
    public const int SPI_SETSCREENSAVERRUNNING = 97;
    public const int SPI_SCREENSAVERRUNNING = 97;
    public const int SPI_GETFILTERKEYS = 50;
    public const int SPI_SETFILTERKEYS = 51;
    public const int SPI_GETTOGGLEKEYS = 52;
    public const int SPI_SETTOGGLEKEYS = 53;
    public const int SPI_GETMOUSEKEYS = 54;
    public const int SPI_SETMOUSEKEYS = 55;
    public const int SPI_GETSHOWSOUNDS = 56;
    public const int SPI_SETSHOWSOUNDS = 57;
    public const int SPI_GETSTICKYKEYS = 58;
    public const int SPI_SETSTICKYKEYS = 59;
    public const int SPI_GETACCESSTIMEOUT = 60;
    public const int SPI_SETACCESSTIMEOUT = 61;
    public const int SPI_GETSERIALKEYS = 62;
    public const int SPI_SETSERIALKEYS = 63;
    public const int SPI_GETSOUNDSENTRY = 64;
    public const int SPI_SETSOUNDSENTRY = 65;
    public const int SPI_GETSNAPTODEFBUTTON = 95;
    public const int SPI_SETSNAPTODEFBUTTON = 96;
    public const int SPI_GETMOUSEHOVERWIDTH = 98;
    public const int SPI_SETMOUSEHOVERWIDTH = 99;
    public const int SPI_GETMOUSEHOVERHEIGHT = 100;
    public const int SPI_SETMOUSEHOVERHEIGHT = 101;
    public const int SPI_GETMOUSEHOVERTIME = 102;
    public const int SPI_SETMOUSEHOVERTIME = 103;
    public const int SPI_GETWHEELSCROLLLINES = 104;
    public const int SPI_SETWHEELSCROLLLINES = 105;
    public const int SPI_GETMENUSHOWDELAY = 106;
    public const int SPI_SETMENUSHOWDELAY = 107;
    public const int SPI_GETSHOWIMEUI = 110;
    public const int SPI_SETSHOWIMEUI = 111;
    public const int SPI_GETMOUSESPEED = 112;
    public const int SPI_SETMOUSESPEED = 113;
    public const int SPI_GETSCREENSAVERRUNNING = 114;
    public const int SPI_GETDESKWALLPAPER = 115;
    public const int SPI_GETACTIVEWINDOWTRACKING = 4096;
    public const int SPI_SETACTIVEWINDOWTRACKING = 4097;
    public const int SPI_GETMENUANIMATION = 4098;
    public const int SPI_SETMENUANIMATION = 4099;
    public const int SPI_GETCOMBOBOXANIMATION = 4100;
    public const int SPI_SETCOMBOBOXANIMATION = 4101;
    public const int SPI_GETLISTBOXSMOOTHSCROLLING = 4102;
    public const int SPI_SETLISTBOXSMOOTHSCROLLING = 4103;
    public const int SPI_GETGRADIENTCAPTIONS = 4104;
    public const int SPI_SETGRADIENTCAPTIONS = 4105;
    public const int SPI_GETKEYBOARDCUES = 4106;
    public const int SPI_SETKEYBOARDCUES = 4107;
    public const int SPI_GETMENUUNDERLINES = 4106;
    public const int SPI_SETMENUUNDERLINES = 4107;
    public const int SPI_GETACTIVEWNDTRKZORDER = 4108;
    public const int SPI_SETACTIVEWNDTRKZORDER = 4109;
    public const int SPI_GETHOTTRACKING = 4110;
    public const int SPI_SETHOTTRACKING = 4111;
    public const int SPI_GETMENUFADE = 4114;
    public const int SPI_SETMENUFADE = 4115;
    public const int SPI_GETSELECTIONFADE = 4116;
    public const int SPI_SETSELECTIONFADE = 4117;
    public const int SPI_GETTOOLTIPANIMATION = 4118;
    public const int SPI_SETTOOLTIPANIMATION = 4119;
    public const int SPI_GETTOOLTIPFADE = 4120;
    public const int SPI_SETTOOLTIPFADE = 4121;
    public const int SPI_GETCURSORSHADOW = 4122;
    public const int SPI_SETCURSORSHADOW = 4123;
    public const int SPI_GETMOUSESONAR = 4124;
    public const int SPI_SETMOUSESONAR = 4125;
    public const int SPI_GETMOUSECLICKLOCK = 4126;
    public const int SPI_SETMOUSECLICKLOCK = 4127;
    public const int SPI_GETMOUSEVANISH = 4128;
    public const int SPI_SETMOUSEVANISH = 4129;
    public const int SPI_GETFLATMENU = 4130;
    public const int SPI_SETFLATMENU = 4131;
    public const int SPI_GETDROPSHADOW = 4132;
    public const int SPI_SETDROPSHADOW = 4133;
    public const int SPI_GETUIEFFECTS = 4158;
    public const int SPI_SETUIEFFECTS = 4159;
    public const int SPI_GETFOREGROUNDLOCKTIMEOUT = 8192;
    public const int SPI_SETFOREGROUNDLOCKTIMEOUT = 8193;
    public const int SPI_GETACTIVEWNDTRKTIMEOUT = 8194;
    public const int SPI_SETACTIVEWNDTRKTIMEOUT = 8195;
    public const int SPI_GETFOREGROUNDFLASHCOUNT = 8196;
    public const int SPI_SETFOREGROUNDFLASHCOUNT = 8197;
    public const int SPI_GETCARETWIDTH = 8198;
    public const int SPI_SETCARETWIDTH = 8199;
    public const int SPI_GETMOUSECLICKLOCKTIME = 8200;
    public const int SPI_SETMOUSECLICKLOCKTIME = 8201;
    public const int SPI_GETFONTSMOOTHINGTYPE = 8202;
    public const int SPI_SETFONTSMOOTHINGTYPE = 8203;
    public const int FE_FONTSMOOTHINGSTANDARD = 1;
    public const int FE_FONTSMOOTHINGCLEARTYPE = 2;
    public const int FE_FONTSMOOTHINGDOCKING = 32768;
    public const int SPI_GETFONTSMOOTHINGCONTRAST = 8204;
    public const int SPI_SETFONTSMOOTHINGCONTRAST = 8205;
    public const int SPI_GETFOCUSBORDERWIDTH = 8206;
    public const int SPI_SETFOCUSBORDERWIDTH = 8207;
    public const int SPI_GETFOCUSBORDERHEIGHT = 8208;
    public const int SPI_SETFOCUSBORDERHEIGHT = 8209;
    public const int CWP_ALL = 0;
    public const int CWP_SKIPINVISIBLE = 1;
    public const int CWP_SKIPDISABLED = 2;
    public const int CWP_SKIPTRANSPARENT = 4;
    public const int GA_PARENT = 1;
    public const int GA_ROOT = 2;
    public const int GA_ROOTOWNER = 3;
    public const int ABM_NEW = 0;
    public const int ABM_REMOVE = 1;
    public const int ABM_QUERYPOS = 2;
    public const int ABM_SETPOS = 3;
    public const int ABM_GETSTATE = 4;
    public const int ABM_GETTASKBARPOS = 5;
    public const int ABM_ACTIVATE = 6;
    public const int ABM_GETAUTOHIDEBAR = 7;
    public const int ABM_SETAUTOHIDEBAR = 8;
    public const int ABM_WINDOWPOSCHANGED = 9;
    public const int ABN_STATECHANGE = 0;
    public const int ABN_POSCHANGED = 1;
    public const int ABN_FULLSCREENAPP = 2;
    public const int ABN_WINDOWARRANGE = 3;
    public const int ABS_AUTOHIDE = 1;
    public const int ABS_ALWAYSONTOP = 2;
    public const int ABE_LEFT = 0;
    public const int ABE_TOP = 1;
    public const int ABE_RIGHT = 2;
    public const int ABE_BOTTOM = 3;
    public const int SND_SYNC = 0;
    public const int SND_ASYNC = 1;
    public const int SND_NODEFAULT = 2;
    public const int SND_MEMORY = 4;
    public const int SND_LOOP = 8;
    public const int SND_NOSTOP = 16;
    public const int SND_NOWAIT = 8192;
    public const int SND_ALIAS = 65536;
    public const int SND_ALIAS_ID = 1114112;
    public const int SND_FILENAME = 131072;
    public const int SND_RESOURCE = 262148;
    public const int SND_PURGE = 64;
    public const int SND_APPLICATION = 128;
    public const int MK_LBUTTON = 1;
    public const int MK_RBUTTON = 2;
    public const int MK_SHIFT = 4;
    public const int MK_CONTROL = 8;
    public const int MK_MBUTTON = 16;
    public const int MK_XBUTTON1 = 32;
    public const int MK_XBUTTON2 = 64;
    public const int PM_NOREMOVE = 0;
    public const int PM_REMOVE = 1;
    public const int PM_NOYIELD = 2;
    public const int PM_QS_INPUT = 67567616;
    public const int PM_QS_POSTMESSAGE = 9961472;
    public const int PM_QS_PAINT = 2097152;
    public const int PM_QS_SENDMESSAGE = 4194304;
    public static byte AC_SRC_ALPHA = 1;
    public static byte AC_SRC_OVER = 0;
    public static uint ULW_COLORKEY = 1;
    public static uint ULW_ALPHA = 2;
    public static uint ULW_OPAQUE = 4;
    public static uint LWA_COLORKEY = 0;
    public static uint ES_SYSTEM_REQUIRED = 1;
    public static uint ES_DISPLAY_REQUIRED = 2;
    public static uint ES_USER_PRESENT = 4;
    public static uint ES_CONTINUOUS = 2147483648;

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(
      IntPtr hWnd,
      int msg,
      int wParam,
      ref NativeMethods.TBBUTTONINFO lParam);

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(
      IntPtr hWnd,
      int msg,
      int wParam,
      ref NativeMethods.RECT lParam);

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(
      IntPtr hWnd,
      int msg,
      int wParam,
      ref NativeMethods.LVCOLUMN lParam);

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(
      IntPtr hWnd,
      int msg,
      int wParam,
      ref int lParam);

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(
      IntPtr hWnd,
      int msg,
      int wParam,
      ref NativeMethods.HDITEM lParam);

    [DllImport("user32.dll")]
    public static extern bool SendMessage(
      IntPtr hWnd,
      int msg,
      int wParam,
      ref NativeMethods.HDLAYOUT lParam);

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(
      IntPtr hWnd,
      int msg,
      int wParam,
      ref NativeMethods.CHARFORMAT2 lParam);

    [DllImport("hhctrl.ocx")]
    public static extern int HtmlHelp(IntPtr hWnd, string lpHelpFile, int wCommand, int dwData);

    [DllImport("user32.dll")]
    public static extern bool MessageBeep(uint uType);

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    [DllImport("user32.dll")]
    public static extern IntPtr PostMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    [DllImport("user32.dll")]
    public static extern bool InvalidateRect(
      IntPtr hWnd,
      ref NativeMethods.RECT lpRect,
      bool bErase);

    [DllImport("user32.dll")]
    public static extern IntPtr GetWindowDC(IntPtr Handle);

    [DllImport("user32.dll")]
    public static extern IntPtr GetDC(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern IntPtr GetDCEx(IntPtr hWnd, IntPtr hrgnClip, int flags);

    [DllImport("user32.dll")]
    public static extern bool GetWindowRect(IntPtr Handle, out NativeMethods.RECT lpRect);

    [DllImport("user32.dll")]
    public static extern bool GetClientRect(IntPtr Handle, out NativeMethods.RECT lpRect);

    [DllImport("user32.dll")]
    public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

    [DllImport("user32.dll")]
    public static extern IntPtr WindowFromDC(IntPtr dc);

    [DllImport("user32.dll")]
    public static extern bool RedrawWindow(
      IntPtr hWnd,
      IntPtr lprcUpdate,
      IntPtr hrgnUpdate,
      uint flags);

    [DllImport("user32.dll")]
    public static extern bool SetWindowPos(
      IntPtr hWnd,
      IntPtr hWndInsertAfter,
      int X,
      int Y,
      int cx,
      int cy,
      uint uFlags);

    [DllImport("user32.dll")]
    public static extern bool SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

    [DllImport("gdi32.dll")]
    public static extern IntPtr CreateRectRgn(int nLeft, int nTop, int nRight, int nBottom);

    [DllImport("gdi32.dll")]
    public static extern bool DeleteObject(IntPtr hObject);

    [DllImport("user32.dll")]
    public static extern bool EndPaint(IntPtr hWnd, ref NativeMethods.PAINTSTRUCT lpPaint);

    [DllImport("user32.dll")]
    public static extern IntPtr BeginPaint(IntPtr hWnd, ref NativeMethods.PAINTSTRUCT lpPaint);

    [DllImport("user32.dll")]
    public static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern IntPtr GetAncestor(IntPtr hwnd, int flags);

    [DllImport("user32.dll")]
    public static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    public static extern IntPtr GetActiveWindow();

    [DllImport("user32.dll")]
    public static extern bool AllowSetForegroundWindow(int processID);

    [DllImport("user32.dll")]
    public static extern bool SetActiveWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool FlashWindowEx(ref NativeMethods.FLASHWINFO pfwi);

    [DllImport("user32.dll")]
    public static extern IntPtr GetWindow(IntPtr hWnd, int uCmd);

    [DllImport("user32.dll")]
    public static extern int ScrollWindowEx(
      IntPtr hWnd,
      int dx,
      int dy,
      ref NativeMethods.RECT prcScroll,
      ref NativeMethods.RECT prcClip,
      IntPtr hrgnUpdate,
      ref NativeMethods.RECT prcUpdate,
      int flags);

    [DllImport("user32.dll")]
    public static extern int ScrollWindowEx(
      IntPtr hWnd,
      int dx,
      int dy,
      IntPtr prcScroll,
      IntPtr prcClip,
      IntPtr hrgnUpdate,
      ref NativeMethods.RECT prcUpdate,
      int flags);

    [DllImport("user32.dll")]
    public static extern bool GetLastInputInfo(ref NativeMethods.LASTINPUTINFO info);

    [DllImport("kernel32.dll")]
    public static extern uint GetTickCount();

    [DllImport("user32.dll")]
    public static extern bool AnimateWindow(IntPtr hwnd, uint dwTime, int dwFlags);

    [DllImport("user32.dll")]
    public static extern IntPtr LoadImage(
      IntPtr hinst,
      int lpszName,
      uint uType,
      int cxDesired,
      int cyDesired,
      uint fuLoad);

    [DllImport("user32.dll")]
    public static extern bool TrackPopupMenuEx(
      IntPtr hMenu,
      int flags,
      int x,
      int y,
      IntPtr hWnd,
      ref NativeMethods.TPMPARAMS lptpm);

    [DllImport("user32.dll")]
    public static extern bool TrackPopupMenuEx(
      IntPtr hMenu,
      int flags,
      int x,
      int y,
      IntPtr hWnd,
      IntPtr lptpm);

    [DllImport("user32.dll", CharSet = CharSet.Ansi)]
    public static extern int RegisterWindowMessage([MarshalAs(UnmanagedType.LPStr)] string messageName);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    public static extern bool Shell_NotifyIcon(
      NativeMethods.NotifyIconMessage dwMessage,
      ref NativeMethods.NOTIFYICONDATA lpdata);

    [DllImport("shell32.dll")]
    public static extern bool SHAppBarMessage(int dwMessage, ref NativeMethods.APPBARDATA data);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern int SetTimer(IntPtr hWnd, int nIDEvent, uint uElapse, IntPtr lpTimerFunc);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool KillTimer(IntPtr hWnd, int nIDEvent);

    [DllImport("user32.dll")]
    public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    public static extern bool ShowScrollBar(IntPtr hWnd, int nBar, bool bShow);

    [DllImport("user32.dll")]
    public static extern bool SetScrollRange(
      IntPtr hWnd,
      int nBar,
      int nMinPos,
      int nMaxPos,
      bool bRedraw);

    [DllImport("user32.dll")]
    public static extern bool SetScrollPos(IntPtr hWnd, int nBar, int nPos, bool bRedraw);

    [DllImport("comctl32.dll")]
    public static extern bool ImageList_DrawEx(
      IntPtr himl,
      int i,
      IntPtr hdcDst,
      int x,
      int y,
      int dx,
      int dy,
      uint rgbBk,
      uint rgbFg,
      uint fStyle);

    [DllImport("comctl32.dll")]
    public static extern bool ImageList_DrawIndirect(ref NativeMethods.IMAGELISTDRAWPARAMS pimldp);

    [DllImport("comctl32.dll")]
    public static extern IntPtr ImageList_GetIcon(IntPtr himl, int i, uint flags);

    [DllImport("user32.dll")]
    public static extern bool UpdateLayeredWindow(
      IntPtr hwnd,
      IntPtr hdcDst,
      ref NativeMethods.POINT pptDst,
      ref NativeMethods.SIZE pSize,
      IntPtr hdcSrc,
      ref NativeMethods.POINT pptSrc,
      int crKey,
      ref NativeMethods.BLENDFUNCTION pBlend,
      uint dwFlags);

    [DllImport("user32.dll")]
    public static extern bool UpdateLayeredWindow(
      IntPtr hwnd,
      IntPtr hdcDst,
      IntPtr pptDst,
      ref NativeMethods.SIZE pSize,
      IntPtr hdcSrc,
      ref NativeMethods.POINT pptSrc,
      int crKey,
      ref NativeMethods.BLENDFUNCTION pBlend,
      uint dwFlags);

    [DllImport("user32.dll")]
    public static extern bool UpdateLayeredWindow(
      IntPtr hwnd,
      IntPtr hdcDst,
      IntPtr pptDst,
      IntPtr pSize,
      IntPtr hdcSrc,
      ref NativeMethods.POINT pptSrc,
      int crKey,
      ref NativeMethods.BLENDFUNCTION pBlend,
      uint dwFlags);

    [DllImport("user32.dll")]
    public static extern bool SetLayeredWindowAttributes(
      IntPtr hwnd,
      int crKey,
      byte bAlpha,
      uint dwFlags);

    [DllImport("gdi32.dll")]
    public static extern int SelectClipRgn(IntPtr hdc, IntPtr hrgn);

    [DllImport("user32.dll")]
    public static extern int GetScrollPos(IntPtr hWnd, int nBar);

    [DllImport("user32.dll")]
    public static extern bool GetScrollRange(
      IntPtr hWnd,
      int nBar,
      ref int lpMinPos,
      ref int lpMaxPos);

    [DllImport("user32.dll")]
    public static extern int SetScrollInfo(
      IntPtr hWnd,
      int nBar,
      ref NativeMethods.SCROLLINFO lpsi,
      bool redraw);

    [DllImport("user32.dll")]
    public static extern bool GetScrollInfo(
      IntPtr hWnd,
      int nBar,
      ref NativeMethods.SCROLLINFO lpsi);

    [DllImport("gdi32.dll")]
    public static extern int OffsetViewportOrgEx(IntPtr hdc, int X, int Y, IntPtr lpPoint);

    [DllImport("user32.dll")]
    public static extern int MsgWaitForMultipleObjects(
      int nCount,
      [MarshalAs(UnmanagedType.LPArray)] IntPtr[] pHandles,
      bool bWaitAll,
      uint dwMilliseconds,
      int dwWakeMask);

    [DllImport("user32.dll")]
    public static extern int MsgWaitForMultipleObjects(
      int nCount,
      IntPtr pHandles,
      bool bWaitAll,
      uint dwMilliseconds,
      int dwWakeMask);

    [DllImport("user32.dll")]
    public static extern IntPtr GetDesktopWindow();

    [DllImport("comctl32.dll")]
    public static extern bool ImageList_BeginDrag(
      IntPtr hImageList,
      int track,
      int hotSpotX,
      int hotSpotY);

    [DllImport("comctl32.dll")]
    public static extern bool ImageList_SetDragCursorImage(
      IntPtr hImageList,
      int drag,
      int hotSpotX,
      int hotSpotY);

    [DllImport("comctl32.dll")]
    public static extern bool ImageList_EndDrag();

    [DllImport("comctl32.dll")]
    public static extern bool ImageList_DragEnter(IntPtr hLockWnd, int x, int y);

    [DllImport("comctl32.dll")]
    public static extern bool ImageList_DragLeave(IntPtr hLockWnd);

    [DllImport("comctl32.dll")]
    public static extern bool ImageList_DragMove(int x, int y);

    [DllImport("comctl32.dll")]
    public static extern bool ImageList_DragShowNolock(bool bShow);

    [DllImport("kernel32.dll")]
    public static extern IntPtr GetCurrentProcess();

    [DllImport("user32.dll")]
    public static extern int GetGuiResources(IntPtr hProcess, int uiFlags);

    [DllImport("user32.dll")]
    public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    public static extern IntPtr GetFocus();

    [DllImport("user32.dll")]
    public static extern bool SetFocus(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool IsWindowEnabled(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool IsChild(IntPtr hWndParent, IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern int GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

    [DllImport("kernel32.dll")]
    public static extern int GetCurrentThreadId();

    [DllImport("kernel32.dll")]
    public static extern IntPtr CreateFile(
      string lpFileName,
      uint dwDesiredAccess,
      uint dwShareMode,
      IntPtr lpSecurityAttributes,
      uint dwCreationDisposition,
      uint dwFlagsAndAttributes,
      IntPtr hTemplateFile);

    [DllImport("kernel32.dll")]
    public static extern bool GetFileInformationByHandle(
      IntPtr hFile,
      out NativeMethods.BY_HANDLE_FILE_INFORMATION lpFileInformation);

    [DllImport("kernel32.dll")]
    public static extern void CloseHandle(IntPtr handle);

    [DllImport("gdi32.dll")]
    public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

    [DllImport("gdi32.dll")]
    public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

    [DllImport("gdi32.dll")]
    public static extern bool DeleteDC(IntPtr hDC);

    [DllImport("gdi32.dll")]
    public static extern bool SetWindowOrgEx(IntPtr hDC, int nXOrg, int nYOrg, IntPtr lppt);

    [DllImport("gdi32.dll")]
    public static extern bool RestoreDC(IntPtr hDC, int idx);

    [DllImport("gdi32.dll")]
    public static extern int SaveDC(IntPtr hDC);

    [DllImport("gdi32.dll")]
    public static extern bool SetBrushOrgEx(IntPtr hdc, int nXOrg, int nYOrg, IntPtr lppt);

    [DllImport("kernel32.dll")]
    public static extern bool SetProcessWorkingSetSize(
      IntPtr hProcess,
      int minWorkingSet,
      int maxWorkingSet);

    [DllImport("user32.dll")]
    public static extern bool EnumWindows(NativeMethods.EnumWindowsProc enumProc, int lParam);

    [DllImport("user32.dll")]
    public static extern bool EnumThreadWindows(
      int dwThreadId,
      NativeMethods.EnumWindowsProc enumProc,
      int lParam);

    public static void MinimizeWorkingSet() => NativeMethods.SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, -1, -1);

    [DllImport("user32.dll")]
    public static extern IntPtr WindowFromPoint(NativeMethods.POINT point);

    [DllImport("user32.dll")]
    public static extern IntPtr ChildWindowFromPoint(
      IntPtr hWndParent,
      NativeMethods.POINT point);

    [DllImport("user32.dll")]
    public static extern IntPtr ChildWindowFromPointEx(
      IntPtr hWndParent,
      NativeMethods.POINT point,
      int flags);

    [DllImport("user32.dll")]
    public static extern bool SystemParametersInfo(
      int uiAction,
      bool uiParam,
      ref int pvParam,
      int fWinIni);

    [DllImport("user32.dll")]
    public static extern bool SetParent(IntPtr hwnd, IntPtr hwndNewParent);

    [DllImport("user32.dll")]
    public static extern bool EnableWindow(IntPtr hWnd, bool bEnable);

    [DllImport("user32.dll")]
    public static extern bool LockWindowUpdate(IntPtr hWnd);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern bool GetMessage(
      out NativeMethods.MSG lpMsg,
      IntPtr hWnd,
      [MarshalAs(UnmanagedType.U4)] int wMsgFilterMin,
      [MarshalAs(UnmanagedType.U4)] int wMsgFilterMax);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern bool PeekMessage(
      out NativeMethods.MSG lpMsg,
      IntPtr hWnd,
      [MarshalAs(UnmanagedType.U4)] int wMsgFilterMin,
      [MarshalAs(UnmanagedType.U4)] int wMsgFilterMax,
      [MarshalAs(UnmanagedType.U4)] int wRemoveMsg);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern IntPtr DispatchMessage([In] ref NativeMethods.MSG lpmsg);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern bool TranslateMessage([In] ref NativeMethods.MSG lpMsg);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern uint MapVirtualKey(uint uCode, uint uMapType);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern bool DrawFrameControl(
      IntPtr hdc,
      ref NativeMethods.RECT lprc,
      FrameControlType uType,
      FrameControlState uState);

    [DllImport("WinMM.dll")]
    public static extern bool PlaySound(byte[] wfname, int fuSound);

    public static bool PlaySound(string wfname, int SoundFlags)
    {
      byte[] numArray = new byte[256];
      return NativeMethods.PlaySound(Encoding.ASCII.GetBytes(wfname), SoundFlags);
    }

    [DllImport("user32", EntryPoint = "GetWindowInfo", SetLastError = true)]
    private static extern bool GetWindowInfoInternal(IntPtr hwnd, ref NativeMethods.WINDOWINFO pwi);

    public static void GetWindowInfo(IntPtr handle, ref NativeMethods.WINDOWINFO info)
    {
      info.Init();
      NativeMethods.GetWindowInfoInternal(handle, ref info);
    }

    [DllImport("UxTheme.dll", CharSet = CharSet.Unicode)]
    public static extern int DrawThemeBackground(
      IntPtr themeHandle,
      IntPtr hdc,
      int partID,
      int stateID,
      ref NativeMethods.RECT layoutRect,
      ref NativeMethods.RECT rectClip);

    [DllImport("UxTheme.dll", CharSet = CharSet.Unicode)]
    public static extern int DrawThemeText(
      IntPtr themeHandle,
      IntPtr hdc,
      int iPartId,
      int iStateId,
      string szString,
      int iCharCount,
      uint dwTextFlags,
      uint dwTextFlags2,
      ref NativeMethods.RECT pRect);

    [DllImport("UxTheme.dll", CharSet = CharSet.Unicode)]
    public static extern bool IsThemeActive();

    [DllImport("UxTheme.dll", CharSet = CharSet.Unicode)]
    public static extern bool IsAppThemed();

    [DllImport("UxTheme.dll", CharSet = CharSet.Unicode)]
    public static extern IntPtr OpenThemeData(IntPtr hwnd, string pszClassList);

    [DllImport("UxTheme.dll", CharSet = CharSet.Unicode)]
    public static extern int CloseThemeData(IntPtr themeHandle);

    [DllImport("UxTheme.dll", CharSet = CharSet.Unicode)]
    public static extern int GetThemePartSize(
      IntPtr themeHandle,
      IntPtr hdc,
      int iPartId,
      int iStateId,
      IntPtr prc,
      int eSize,
      out NativeMethods.SIZE psz);

    [DllImport("kernel32.dll")]
    public static extern uint SetThreadExecutionState(uint esFlags);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(
      IntPtr hWnd,
      int msg,
      int index,
      ref NativeMethods.PointStruct newPos);

    public static void ListView_SetItemLocation(IntPtr handle, int itemIndex, int x, int y)
    {
      NativeMethods.PointStruct newPos = new NativeMethods.PointStruct(x, y);
      NativeMethods.SendMessage(handle, 4145, itemIndex, ref newPos);
    }

    public static Point ListView_GetItemLocation(IntPtr handle, int itemIndex)
    {
      NativeMethods.PointStruct newPos = new NativeMethods.PointStruct(0, 0);
      NativeMethods.SendMessage(handle, 4112, itemIndex, ref newPos);
      return new Point(newPos.X, newPos.Y);
    }

    public static Point ListView_GetOrigin(IntPtr handle)
    {
      NativeMethods.PointStruct newPos = new NativeMethods.PointStruct(0, 0);
      NativeMethods.SendMessage(handle, 4137, 0, ref newPos);
      return new Point(newPos.X, newPos.Y);
    }

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(
      IntPtr hWnd,
      int msg,
      int lparam,
      short low,
      short high);

    public static void ListView_SetIconSpacing(IntPtr handle, int cx, int cy) => NativeMethods.SendMessage(handle, 4149, 0, (short) cx, (short) cy);

    public static IntPtr ListView_CreateDragImage(IntPtr handle, int index, Point upperLeft)
    {
      NativeMethods.PointStruct newPos = new NativeMethods.PointStruct(upperLeft.X, upperLeft.Y);
      return NativeMethods.SendMessage(handle, 4129, index, ref newPos);
    }

    public static void ListView_Scroll(IntPtr handle, int dx, int dy) => NativeMethods.SendMessage(handle, 4116, dx, dy);

    public static void ListView_EnsureVisible(IntPtr handle, int itemIndex, bool partialIsOkay) => NativeMethods.SendMessage(handle, 4115, itemIndex, partialIsOkay ? 1 : 0);

    public static uint MAKELPARAM(uint l, uint h) => (uint) ((int) l & (int) ushort.MaxValue | ((int) h & (int) ushort.MaxValue) << 16);

    public static int MAKELPARAM(int l, int h) => l & (int) ushort.MaxValue | (h & (int) ushort.MaxValue) << 16;

    private static Control FindByHandle(ArrayList controls, IntPtr handle)
    {
      foreach (Control control in controls)
      {
        if (control.Handle == handle)
          return control;
      }
      return (Control) null;
    }

    public static ArrayList InZOrder(ArrayList forms)
    {
      ArrayList arrayList = new ArrayList(forms.Count);
      IntPtr window = NativeMethods.GetWindow(NativeMethods.GetForegroundWindow(), 0);
      do
      {
        Control byHandle = NativeMethods.FindByHandle(forms, window);
        if (byHandle != null)
          arrayList.Add((object) byHandle);
        window = NativeMethods.GetWindow(window, 2);
      }
      while (window != IntPtr.Zero);
      return arrayList;
    }

    public static object FindActiveControlByType(Type typeToFind)
    {
      Control o = Control.FromChildHandle(NativeMethods.GetForegroundWindow());
      while (o != null && !typeToFind.IsInstanceOfType((object) o))
        o = o.Parent;
      return (object) o;
    }

    public static Control ControlFromPoint(Control parent, Point screenLocation) => parent == null ? (Control) null : Control.FromHandle(NativeMethods.ChildWindowFromPoint(parent.Handle, NativeMethods.POINT.FromPoint(parent.PointToClient(screenLocation))));

    public static bool ControlActiveAndContainsPoint(Control control, Point screenLocation)
    {
      if (control == null)
        return false;
      IntPtr ancestor = NativeMethods.GetAncestor(NativeMethods.GetForegroundWindow(), 2);
      NativeMethods.POINT point = NativeMethods.POINT.FromPoint(control.PointToClient(screenLocation));
      bool flag1 = ancestor == control.Handle || NativeMethods.IsChild(ancestor, control.Handle);
      bool flag2 = NativeMethods.ChildWindowFromPointEx(control.Handle, point, 7) == control.Handle;
      return flag1 && flag2;
    }

    public static Control ControlFromPoint(Point screenLocation) => Control.FromHandle(NativeMethods.WindowFromPoint(NativeMethods.POINT.FromPoint(screenLocation)));

    public static Rectangle TaskbarRectangle
    {
      get
      {
        NativeMethods.APPBARDATA data = new NativeMethods.APPBARDATA();
        data.cbSize = (uint) Marshal.SizeOf(data.GetType());
        NativeMethods.SHAppBarMessage(5, ref data);
        return data.rc.ToRectangle();
      }
    }

    public struct MSG
    {
      public IntPtr hwnd;
      [MarshalAs(UnmanagedType.U4)]
      public int message;
      public IntPtr wParam;
      public IntPtr lParam;
      [MarshalAs(UnmanagedType.U4)]
      public int time;
      public Point pt;
    }

    public struct RECT
    {
      public int left;
      public int top;
      public int right;
      public int bottom;

      public static NativeMethods.RECT ToRect(Rectangle r) => new NativeMethods.RECT()
      {
        top = r.Top,
        bottom = r.Bottom,
        left = r.Left,
        right = r.Right
      };

      public static Rectangle ToRectangle(NativeMethods.RECT r) => new Rectangle(r.left, r.top, r.right - r.left, r.bottom - r.top);

      public Rectangle ToRectangle() => new Rectangle(this.left, this.top, this.right - this.left, this.bottom - this.top);

      public static NativeMethods.RECT FromLTBR(
        int left,
        int top,
        int bottom,
        int right)
      {
        return new NativeMethods.RECT()
        {
          left = left,
          top = top,
          bottom = bottom,
          right = right
        };
      }

      public static NativeMethods.RECT FromRectangle(Rectangle r) => new NativeMethods.RECT()
      {
        left = r.Left,
        top = r.Top,
        bottom = r.Bottom,
        right = r.Right
      };

      public static NativeMethods.RECT Empty => NativeMethods.RECT.FromLTBR(0, 0, 0, 0);
    }

    public struct POINT
    {
      public int x;
      public int y;

      public POINT(int x, int y)
      {
        this.x = x;
        this.y = y;
      }

      public static NativeMethods.POINT FromPoint(Point p) => new NativeMethods.POINT(p.X, p.Y);
    }

    public struct SIZE
    {
      public int cx;
      public int cy;
    }

    public struct NCCalcSizeParams
    {
      public NativeMethods.RECT rgrc0;
      public NativeMethods.RECT rgrc1;
      public NativeMethods.RECT rgrc2;
      public long lppos;
    }

    public struct TBBUTTONINFO
    {
      public int cbSize;
      public int dwMask;
      public int idCommand;
      public int iImage;
      public byte fsState;
      public byte fsStyle;
      public short cx;
      public int lParam;
      public IntPtr pszText;
      public int cchText;
    }

    public struct LVCOLUMN
    {
      public uint mask;
      public int fmt;
      public int cx;
      public IntPtr pszText;
      public int cchTextMax;
      public int iSubItem;
      public int iImage;
      public int iOrder;
    }

    public struct PAINTSTRUCT
    {
      public IntPtr hdc;
      public bool fErase;
      public NativeMethods.RECT rcPaint;
      public bool fRestore;
      public bool fIncUpdate;
      public long rgbReserved0;
      public long rgbReserved1;
      public long rgbReserved2;
      public long rgbReserved3;
    }

    public struct NMHDR
    {
      public IntPtr hwndFrom;
      public uint idFrom;
      public uint code;
    }

    public struct RGBTRIPLE
    {
      public byte blue;
      public byte green;
      public byte red;

      public Color Color
      {
        get => Color.FromArgb((int) this.red, (int) this.green, (int) this.blue);
        set
        {
          this.blue = value.B;
          this.green = value.G;
          this.red = value.R;
        }
      }

      public RGBTRIPLE(int red, int green, int blue)
      {
        this.red = (byte) red;
        this.green = (byte) green;
        this.blue = (byte) blue;
      }

      public static NativeMethods.RGBTRIPLE FromColor(Color c) => new NativeMethods.RGBTRIPLE((int) c.R, (int) c.G, (int) c.B);
    }

    public struct RGBQUAD
    {
      public byte blue;
      public byte green;
      public byte red;
      public byte alpha;

      public Color Color
      {
        get => Color.FromArgb((int) this.alpha, (int) this.red, (int) this.green, (int) this.blue);
        set
        {
          this.blue = value.B;
          this.green = value.G;
          this.red = value.R;
          this.alpha = value.A;
        }
      }

      public RGBQUAD(int red, int green, int blue, int alpha)
      {
        this.red = (byte) red;
        this.green = (byte) green;
        this.blue = (byte) blue;
        this.alpha = (byte) alpha;
      }

      public static NativeMethods.RGBQUAD FromColor(Color c) => new NativeMethods.RGBQUAD((int) c.R, (int) c.G, (int) c.B, (int) c.A);
    }

    public struct FLASHWINFO
    {
      public uint cbSize;
      public IntPtr hwnd;
      public int dwFlags;
      public uint uCount;
      public int dwTimeout;

      public FLASHWINFO(IntPtr hwnd, uint count)
      {
        this.cbSize = (uint) Marshal.SizeOf(typeof (NativeMethods.FLASHWINFO));
        this.hwnd = hwnd;
        this.dwFlags = 15;
        this.uCount = count;
        this.dwTimeout = 0;
      }
    }

    public struct LASTINPUTINFO
    {
      public uint cbSize;
      public uint dwTime;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct NOTIFYICONDATA
    {
      public int cbSize;
      public IntPtr hWnd;
      public uint uID;
      public NativeMethods.NotifyIconFlags uFlags;
      public uint uCallbackMessage;
      public IntPtr hIcon;
      [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
      public string szTip;
      public NativeMethods.NotifyIconState dwState;
      public NativeMethods.NotifyIconState dwStateMask;
      [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
      public string szInfo;
      public uint uTimeout;
      [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
      public string szInfoTitle;
      public int dwInfoFlags;

      public NOTIFYICONDATA(IntPtr handle, uint id)
      {
        this.cbSize = Marshal.SizeOf(typeof (NativeMethods.NOTIFYICONDATA));
        this.hWnd = handle;
        this.uID = id;
        this.uFlags = NativeMethods.NotifyIconFlags.None;
        this.uCallbackMessage = 0U;
        this.hIcon = IntPtr.Zero;
        this.szTip = (string) null;
        this.dwState = NativeMethods.NotifyIconState.None;
        this.dwStateMask = NativeMethods.NotifyIconState.None;
        this.szInfo = (string) null;
        this.uTimeout = 0U;
        this.szInfoTitle = (string) null;
        this.dwInfoFlags = 0;
      }
    }

    public struct TPMPARAMS
    {
      public int cbSize;
      public NativeMethods.RECT rcExclude;

      public TPMPARAMS(Rectangle exclude)
      {
        this.cbSize = Marshal.SizeOf(typeof (NativeMethods.TPMPARAMS));
        this.rcExclude = NativeMethods.RECT.ToRect(exclude);
      }
    }

    public struct IMAGELISTDRAWPARAMS
    {
      public int cbSize;
      public IntPtr himl;
      public int i;
      public IntPtr hdcDst;
      public int x;
      public int y;
      public int cx;
      public int cy;
      public int xBitmap;
      public int yBitmap;
      public uint rgbBk;
      public uint rgbFg;
      public uint fStyle;
      public uint dwRop;

      public IMAGELISTDRAWPARAMS(IntPtr himl, int i, IntPtr hdcDst, int x, int y)
      {
        this.cbSize = Marshal.SizeOf(typeof (NativeMethods.IMAGELISTDRAWPARAMS));
        this.himl = himl;
        this.i = i;
        this.hdcDst = hdcDst;
        this.x = x;
        this.y = y;
        this.cx = 0;
        this.cy = 0;
        this.xBitmap = 0;
        this.yBitmap = 0;
        this.rgbBk = uint.MaxValue;
        this.rgbFg = uint.MaxValue;
        this.fStyle = 0U;
        this.dwRop = 13369376U;
      }
    }

    public struct BLENDFUNCTION
    {
      public byte BlendOp;
      public byte BlendFlags;
      public byte SourceConstantAlpha;
      public byte AlphaFormat;

      public BLENDFUNCTION(byte sourceConstantAlpha)
      {
        this.BlendOp = NativeMethods.AC_SRC_OVER;
        this.BlendFlags = (byte) 0;
        this.SourceConstantAlpha = sourceConstantAlpha;
        if (sourceConstantAlpha == byte.MaxValue)
          this.AlphaFormat = NativeMethods.AC_SRC_ALPHA;
        else
          this.AlphaFormat = (byte) 0;
      }
    }

    public struct CHARFORMAT2
    {
      public int cbSize;
      public int dwMask;
      public int dwEffects;
      public int yHeight;
      public int yOffset;
      public int crTextColor;
      public byte bCharSet;
      public byte bPitchAndFamily;
      [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
      public string szFaceName;
      public short wWeight;
      public short sSpacing;
      public int crBackColor;
      public int lcid;
      public int dwReserved;
      public short sStyle;
      public short wKerning;
      public byte bUnderlineType;
      public byte bAnimation;
      public byte bRevAuthor;
      public byte bReservedl;
    }

    public struct TOOLINFO
    {
      public int cbSize;
      public int uFlags;
      public IntPtr hwnd;
      public IntPtr uID;
      public NativeMethods.RECT rect;
      public int hinst;
      [MarshalAs(UnmanagedType.LPTStr)]
      public string lpszText;
      public int lParam;
    }

    public struct CHARRANGE
    {
      public int cpMin;
      public int cpMax;
    }

    public struct ENLINK
    {
      public NativeMethods.NMHDR nmhdr;
      public int msg;
      public int wParam;
      public int lParam;
      public NativeMethods.CHARRANGE chrg;
    }

    public struct NMHEADER
    {
      public NativeMethods.NMHDR hdr;
      public int iItem;
      public int iButton;
      public IntPtr pitem;
    }

    public struct HDITEM
    {
      public uint mask;
      public int cxy;
      [MarshalAs(UnmanagedType.LPTStr)]
      public string pszText;
      public IntPtr hbm;
      public int cchTextMax;
      public int fmt;
      public int lParam;
      public int iImage;
      public int iOrder;
    }

    public struct WINDOWPOS
    {
      public IntPtr hwnd;
      public IntPtr hwndInsertAfter;
      public int x;
      public int y;
      public int cx;
      public int cy;
      public uint flags;
    }

    public struct HDLAYOUT
    {
      public IntPtr prc;
      public IntPtr pwpos;
    }

    public struct FILETIME
    {
      private uint dwLowDateTime;
      private uint dwHighDateTime;
    }

    public struct BY_HANDLE_FILE_INFORMATION
    {
      public uint dwFileAttributes;
      public NativeMethods.FILETIME ftCreationTime;
      public NativeMethods.FILETIME ftLastAccessTime;
      public NativeMethods.FILETIME ftLastWriteTime;
      public uint dwVolumeSerialNumber;
      public uint nFileSizeHigh;
      public uint nFileSizeLow;
      public uint nNumberOfLinks;
      public uint nFileIndexHigh;
      public uint nFileIndexLow;
    }

    public struct SCROLLINFO
    {
      public uint cbSize;
      public uint fMask;
      public int nMin;
      public int nMax;
      public uint nPage;
      public int nPos;
      public int nTrackPos;

      public SCROLLINFO(int min, int max, int page)
      {
        this.cbSize = (uint) Marshal.SizeOf(typeof (NativeMethods.SCROLLINFO));
        this.fMask = 3U;
        this.nPos = this.nTrackPos = 0;
        this.nMin = min;
        this.nMax = max;
        this.nPage = (uint) page;
      }

      public SCROLLINFO(int min, int max, int page, int pos)
        : this(min, max, page)
      {
        this.fMask |= 4U;
        this.nPos = pos;
      }
    }

    public struct APPBARDATA
    {
      public uint cbSize;
      public IntPtr hWnd;
      public int uCallBackMessage;
      public int uEdge;
      public NativeMethods.RECT rc;
      public IntPtr lParam;
    }

    public struct WINDOWINFO
    {
      private int cbSize;
      public Rectangle rcWindow;
      public Rectangle rcClient;
      public int dwStyle;
      public int dwExStyle;
      public int dwWindowStatus;
      public uint cxWindowBorders;
      public uint cyWindowBorders;
      public short atomWindowType;
      public short wCreatorVersion;

      public void Init() => this.cbSize = Marshal.SizeOf(typeof (NativeMethods.WINDOWINFO));
    }

    [StructLayout(LayoutKind.Sequential)]
    public class DRAWITEMSTRUCT
    {
      public int CtlType;
      public int CtlID;
      public int itemID;
      public int itemAction;
      public int itemState;
      public IntPtr hwndItem;
      public IntPtr hDC;
      public NativeMethods.RECT rcItem;
      public IntPtr itemData;
    }

    [Flags]
    public enum NotifyIconFlags
    {
      None = 0,
      Message = 1,
      Icon = 2,
      Tip = 4,
      State = 8,
      Info = 16, // 0x00000010
    }

    [Flags]
    public enum NotifyIconState
    {
      None = 0,
      Hidden = 1,
      SharedIcon = 2,
    }

    public enum NotifyIconMessage
    {
      Add,
      Modify,
      Delete,
      SetFocus,
      SetVersion,
    }

    public delegate bool EnumWindowsProc(IntPtr hwnd, int lParam);

    private struct PointStruct
    {
      public int X;
      public int Y;

      public PointStruct(int x, int y)
      {
        this.X = x;
        this.Y = y;
      }
    }
  }
}
