
// Type: Sagian.Controls.ThemePartID




using Sagian.TestingFramework;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ThemePartID
  {
    public const int PP_BAR = 1;
    public const int PP_BARVERT = 2;
    public const int PP_CHUNK = 3;
    public const int PP_CHUNKVERT = 4;
    public const int EP_EDITTEXT = 1;
    public const int EP_CARET = 2;
    public const int BP_PUSHBUTTON = 1;
    public const int BP_RADIOBUTTON = 2;
    public const int BP_CHECKBOX = 3;
    public const int BP_GROUPBOX = 4;
    public const int BP_USERBUTTON = 5;
    public const int SBP_ARROWBTN = 1;
    public const int SBP_THUMBBTNHORZ = 2;
    public const int SBP_THUMBBTNVERT = 3;
    public const int SBP_LOWERTRACKHORZ = 4;
    public const int SBP_UPPERTRACKHORZ = 5;
    public const int SBP_LOWERTRACKVERT = 6;
    public const int SBP_UPPERTRACKVERT = 7;
    public const int SBP_GRIPPERHORZ = 8;
    public const int SBP_GRIPPERVERT = 9;
    public const int SBP_SIZEBOX = 10;
    public const int TABP_TABITEM = 1;
    public const int TABP_TABITEMLEFTEDGE = 2;
    public const int TABP_TABITEMRIGHTEDGE = 3;
    public const int TABP_TABITEMBOTHEDGE = 4;
    public const int TABP_TOPTABITEM = 5;
    public const int TABP_TOPTABITEMLEFTEDGE = 6;
    public const int TABP_TOPTABITEMRIGHTEDGE = 7;
    public const int TABP_TOPTABITEMBOTHEDGE = 8;
    public const int TABP_PANE = 9;
    public const int TABP_BODY = 10;
    public const int EBP_HEADERBACKGROUND = 1;
    public const int EBP_HEADERCLOSE = 2;
    public const int EBP_HEADERPIN = 3;
    public const int EBP_IEBARMENU = 4;
    public const int EBP_NORMALGROUPBACKGROUND = 5;
    public const int EBP_NORMALGROUPCOLLAPSE = 6;
    public const int EBP_NORMALGROUPEXPAND = 7;
    public const int EBP_NORMALGROUPHEAD = 8;
    public const int EBP_SPECIALGROUPBACKGROUND = 9;
    public const int EBP_SPECIALGROUPCOLLAPSE = 10;
    public const int EBP_SPECIALGROUPEXPAND = 11;
    public const int EBP_SPECIALGROUPHEAD = 12;
    public const int TP_BUTTON = 1;
    public const int TP_DROPDOWNBUTTON = 2;
    public const int TP_SPLITBUTTON = 3;
    public const int TP_SPLITBUTTONDROPDOWN = 4;
    public const int TP_SEPARATOR = 5;
    public const int TP_SEPARATORVERT = 6;
    public const int WP_CAPTION = 1;
    public const int WP_SMALLCAPTION = 2;
    public const int WP_MINCAPTION = 3;
    public const int WP_SMALLMINCAPTION = 4;
    public const int WP_MAXCAPTION = 5;
    public const int WP_SMALLMAXCAPTION = 6;
    public const int WP_FRAMELEFT = 7;
    public const int WP_FRAMERIGHT = 8;
    public const int WP_FRAMEBOTTOM = 9;
    public const int WP_SMALLFRAMELEFT = 10;
    public const int WP_SMALLFRAMERIGHT = 11;
    public const int WP_SMALLFRAMEBOTTOM = 12;
    public const int WP_SYSBUTTON = 13;
    public const int WP_MDISYSBUTTON = 14;
    public const int WP_MINBUTTON = 15;
    public const int WP_MDIMINBUTTON = 16;
    public const int WP_MAXBUTTON = 17;
    public const int WP_CLOSEBUTTON = 18;
    public const int WP_SMALLCLOSEBUTTON = 19;
    public const int WP_MDICLOSEBUTTON = 20;
    public const int WP_RESTOREBUTTON = 21;
    public const int WP_MDIRESTOREBUTTON = 22;
    public const int WP_HELPBUTTON = 23;
    public const int WP_MDIHELPBUTTON = 24;
    public const int WP_HORZSCROLL = 25;
    public const int WP_HORZTHUMB = 26;
    public const int WP_VERTSCROLL = 27;
    public const int WP_VERTTHUMB = 28;
    public const int WP_DIALOG = 29;
    public const int WP_CAPTIONSIZINGTEMPLATE = 30;
    public const int WP_SMALLCAPTIONSIZINGTEMPLATE = 31;
    public const int WP_FRAMELEFTSIZINGTEMPLATE = 32;
    public const int WP_SMALLFRAMELEFTSIZINGTEMPLATE = 33;
    public const int WP_FRAMERIGHTSIZINGTEMPLATE = 34;
    public const int WP_SMALLFRAMERIGHTSIZINGTEMPLATE = 35;
    public const int WP_FRAMEBOTTOMSIZINGTEMPLATE = 36;
    public const int WP_SMALLFRAMEBOTTOMSIZINGTEMPLATE = 37;
    public const int CP_DROPDOWNBUTTON = 1;
    public const int SPNP_UP = 1;
    public const int SPNP_DOWN = 2;
    public const int SPNP_UPHORZ = 3;
    public const int SPNP_DOWNHORZ = 4;
    public const int HP_HEADERITEM = 1;
    public const int HP_HEADERITEMLEFT = 2;
    public const int HP_HEADERITEMRIGHT = 3;
    public const int HP_HEADERSORTARROW = 4;
    public const int RP_GRIPPER = 1;
    public const int RP_GRIPPERVERT = 2;
    public const int RP_BAND = 3;
    public const int RP_CHEVRON = 4;
    public const int RP_CHEVRONVERT = 5;
    private int _ID;

    public int ID => this._ID;

    public ThemePartID(int id) => this._ID = id;
  }
}
