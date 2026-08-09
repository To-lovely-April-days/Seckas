 
using Sagian.Controls;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace Utilities
{
  [Owner("Rachel York")]
  public class MessageBoxEx
  {
    private static Hashtable ButtonCaptions = new Hashtable();

    static MessageBoxEx()
    {
      MessageBoxEx.ButtonCaptions[(object) MessageBoxExButtons.Abort] = (object) "A&bort";
      MessageBoxEx.ButtonCaptions[(object) MessageBoxExButtons.Apply] = (object) "&Apply";
      MessageBoxEx.ButtonCaptions[(object) MessageBoxExButtons.Cancel] = (object) "&Cancel";
      MessageBoxEx.ButtonCaptions[(object) MessageBoxExButtons.Help] = (object) "&Help";
      MessageBoxEx.ButtonCaptions[(object) MessageBoxExButtons.Ignore] = (object) "&Ignore";
      MessageBoxEx.ButtonCaptions[(object) MessageBoxExButtons.No] = (object) "&No";
      MessageBoxEx.ButtonCaptions[(object) MessageBoxExButtons.NoToAll] = (object) "No to A&ll";
      MessageBoxEx.ButtonCaptions[(object) MessageBoxExButtons.OK] = (object) "&OK";
      MessageBoxEx.ButtonCaptions[(object) MessageBoxExButtons.Retry] = (object) "&Retry";
      MessageBoxEx.ButtonCaptions[(object) MessageBoxExButtons.Yes] = (object) "&Yes";
      MessageBoxEx.ButtonCaptions[(object) MessageBoxExButtons.YesToAll] = (object) "Yes to &All";
    }

    public static int Show(string message, string title, MessageBoxIcon icon, string[] buttons) => MessageBoxEx.ShowInternal((Form) null, message, title, icon, (Image) null, false, buttons, (MessageBoxEx.IsClicked) null);

    public static int Show(
      string message,
      string title,
      MessageBoxIcon icon,
      bool imageAboveText,
      string[] buttons)
    {
      return MessageBoxEx.ShowInternal((Form) null, message, title, icon, (Image) null, imageAboveText, buttons, (MessageBoxEx.IsClicked) null);
    }

    public static int Show(
      Form parent,
      string message,
      string title,
      MessageBoxIcon icon,
      string[] buttons)
    {
      return MessageBoxEx.ShowInternal(parent, message, title, icon, (Image) null, false, buttons, (MessageBoxEx.IsClicked) null);
    }

    public static int Show(
      Form parent,
      string message,
      string title,
      MessageBoxIcon icon,
      string[] buttons,
      MessageBoxEx.IsClicked clickHandler)
    {
      return MessageBoxEx.ShowInternal(parent, message, title, icon, (Image) null, false, buttons, clickHandler);
    }

    public static int Show(
      Form parent,
      string message,
      string title,
      MessageBoxIcon icon,
      bool imageAboveText,
      string[] buttons)
    {
      return MessageBoxEx.ShowInternal(parent, message, title, icon, (Image) null, imageAboveText, buttons, (MessageBoxEx.IsClicked) null);
    }

    public static int Show(string message, string title, Image image, string[] buttons) => MessageBoxEx.ShowInternal((Form) null, message, title, MessageBoxIcon.None, image, false, buttons, (MessageBoxEx.IsClicked) null);

    public static int Show(
      string message,
      string title,
      Image image,
      bool imageAboveText,
      string[] buttons)
    {
      return MessageBoxEx.ShowInternal((Form) null, message, title, MessageBoxIcon.None, image, imageAboveText, buttons, (MessageBoxEx.IsClicked) null);
    }

    public static int Show(
      Form parent,
      string message,
      string title,
      Image image,
      string[] buttons)
    {
      return MessageBoxEx.ShowInternal(parent, message, title, MessageBoxIcon.None, image, false, buttons, (MessageBoxEx.IsClicked) null);
    }

    public static int Show(
      Form parent,
      string message,
      string title,
      Image image,
      bool imageAboveText,
      string[] buttons)
    {
      return MessageBoxEx.ShowInternal(parent, message, title, MessageBoxIcon.None, image, imageAboveText, buttons, (MessageBoxEx.IsClicked) null);
    }

    public static int Show(
      Form parent,
      string message,
      string title,
      Image image,
      bool imageAboveText,
      string[] buttons,
      MessageBoxEx.IsClicked clickHandler)
    {
      return MessageBoxEx.ShowInternal(parent, message, title, MessageBoxIcon.None, image, imageAboveText, buttons, clickHandler);
    }

    private static int ShowInternal(
      Form parent,
      string message,
      string title,
      MessageBoxIcon icon,
      Image image,
      bool imageOnTop,
      string[] buttons,
      MessageBoxEx.IsClicked clickHandler)
    {
      Panel panel;
      Form form = !imageOnTop ? (Form) MessageBoxEx.BuildDialogFormWithImageSide(parent, Point.Empty, message, title, icon, image, buttons, clickHandler, out panel) : (Form) MessageBoxEx.BuildDialogFormWithImageTop(parent, Point.Empty, message, title, icon, image, buttons, clickHandler, out panel);
      using (form)
      {
        if (parent == null)
        {
          int num1 = (int) form.ShowDialog((IWin32Window) new TopWindow());
        }
        else
        {
          int num2 = (int) form.ShowDialog((IWin32Window) parent);
        }
        foreach (MessageBoxEx.DialogButton control in panel.Controls)
        {
          if (control.Clicked)
            return control.ButtonIndex;
        }
      }
      return -1;
    }

    public static Form ShowNonModal(
      Form owner,
      string message,
      string title,
      MessageBoxIcon icon,
      bool imageOnTop,
      string[] buttons,
      FormDismissedHandler handler)
    {
      return MessageBoxEx.ShowNonModalInternal(owner, Point.Empty, message, title, icon, (Image) null, imageOnTop, buttons, (MessageBoxEx.IsClicked) null, handler);
    }

    public static Form ShowNonModal(
      Form owner,
      Point parentCenterPoint,
      string message,
      string title,
      MessageBoxIcon icon,
      bool imageOnTop,
      string[] buttons,
      FormDismissedHandler handler)
    {
      return MessageBoxEx.ShowNonModalInternal(owner, parentCenterPoint, message, title, icon, (Image) null, imageOnTop, buttons, (MessageBoxEx.IsClicked) null, handler);
    }

    public static Form ShowNonModal(
      Form owner,
      string message,
      string title,
      Image image,
      bool imageOnTop,
      string[] buttons,
      FormDismissedHandler handler)
    {
      return MessageBoxEx.ShowNonModalInternal(owner, Point.Empty, message, title, MessageBoxIcon.None, image, imageOnTop, buttons, (MessageBoxEx.IsClicked) null, handler);
    }

    public static Form ShowNonModal(
      Form owner,
      Point parentCenterPoint,
      string message,
      string title,
      Image image,
      bool imageOnTop,
      string[] buttons,
      FormDismissedHandler handler)
    {
      return MessageBoxEx.ShowNonModalInternal(owner, parentCenterPoint, message, title, MessageBoxIcon.None, image, imageOnTop, buttons, (MessageBoxEx.IsClicked) null, handler);
    }

    private static Form ShowNonModalInternal(
      Form owner,
      Point formCenterPoint,
      string message,
      string title,
      MessageBoxIcon icon,
      Image image,
      bool imageOnTop,
      string[] buttons,
      MessageBoxEx.IsClicked clickHandler,
      FormDismissedHandler handler)
    {
      Panel panel;
      MessageBoxExForm messageBoxExForm = !imageOnTop ? MessageBoxEx.BuildDialogFormWithImageSide((Form) null, formCenterPoint, message, title, icon, image, buttons, clickHandler, out panel) : MessageBoxEx.BuildDialogFormWithImageTop((Form) null, formCenterPoint, message, title, icon, image, buttons, clickHandler, out panel);
      messageBoxExForm.Owner = owner;
      messageBoxExForm.DialogDismissed += handler;
      messageBoxExForm.Show();
      return (Form) messageBoxExForm;
    }

    private static MessageBoxExForm GetConfiguredForm(
      Form parent,
      string title,
      int margin)
    {
      MessageBoxExForm configuredForm = new MessageBoxExForm();
      configuredForm.Text = title;
      configuredForm.Font = new Font("Tahoma", 8f);
      configuredForm.FormBorderStyle = FormBorderStyle.FixedDialog;
      configuredForm.ControlBox = false;
      configuredForm.ShowInTaskbar = false;
      configuredForm.StartPosition = parent != null ? FormStartPosition.CenterParent : FormStartPosition.Manual;
      configuredForm.DockPadding.Left = margin;
      configuredForm.DockPadding.Right = margin;
      configuredForm.DockPadding.Top = margin;
      configuredForm.DockPadding.Bottom = margin;
      return configuredForm;
    }

    private static PictureBox GetImageBox(
      MessageBoxIcon icon,
      Image image,
      int maxWidth,
      int maxHeight)
    {
      PictureBox imageBox = (PictureBox) null;
      if (icon != MessageBoxIcon.None)
      {
        imageBox = new PictureBox();
        imageBox.Paint += new PaintEventHandler(MessageBoxEx.systemIcon_Paint);
        Icon icon1 = (Icon) null;
        switch (icon)
        {
          case MessageBoxIcon.Hand:
            icon1 = SystemIcons.Error;
            break;
          case MessageBoxIcon.Question:
            icon1 = SystemIcons.Question;
            break;
          case MessageBoxIcon.Exclamation:
            icon1 = SystemIcons.Warning;
            break;
          case MessageBoxIcon.Asterisk:
            icon1 = SystemIcons.Information;
            break;
        }
        imageBox.Size = new Size(icon1.Width, icon1.Height);
        imageBox.Tag = (object) icon;
      }
      else if (image != null)
      {
        imageBox = new PictureBox();
        imageBox.Image = image;
        imageBox.Size = new Size(image.Width, image.Height);
      }
      float val1 = 1f;
      if (imageBox.Width > maxWidth)
        val1 = (float) maxWidth / (float) imageBox.Width;
      if (imageBox.Height > maxHeight)
        val1 = Math.Min(val1, (float) maxHeight / (float) imageBox.Height);
      if ((double) val1 == 1.0)
      {
        imageBox.SizeMode = PictureBoxSizeMode.AutoSize;
      }
      else
      {
        imageBox.SizeMode = PictureBoxSizeMode.StretchImage;
        imageBox.Width = (int) ((double) imageBox.Width * (double) val1);
        imageBox.Height = (int) ((double) imageBox.Height * (double) val1);
      }
      return imageBox;
    }

    private static Panel GetButtonPanel(
      Form host,
      string[] buttons,
      MessageBoxEx.IsClicked clickHandler)
    {
      Panel buttonPanel = new Panel();
      StringFormat format = new StringFormat(StringFormat.GenericTypographic);
      using (Graphics graphics = host.CreateGraphics())
      {
        int num1 = 6;
        int num2 = 0;
        buttonPanel.Anchor = AnchorStyles.None;
        buttonPanel.Height = 31;
        foreach (string button in buttons)
        {
          if (button == null || button == "")
          {
            num1 += 5;
            ++num2;
          }
          else
          {
            MessageBoxEx.DialogButton dialogButton = new MessageBoxEx.DialogButton();
            dialogButton.ClickHandler = clickHandler;
            dialogButton.FlatStyle = FlatStyle.System;
            dialogButton.DialogResult = DialogResult.Cancel;
            dialogButton.ButtonIndex = num2;
            dialogButton.Text = button;
            dialogButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            dialogButton.Left = num1;
            dialogButton.Height = 23;
            dialogButton.Top = buttonPanel.Height - dialogButton.Height;
            SizeF sizeF = graphics.MeasureString(button, host.Font, Screen.PrimaryScreen.Bounds.Width, format);
            dialogButton.Width = Math.Max((int) Math.Ceiling((double) sizeF.Width) + 20, 63);
            buttonPanel.Controls.Add((Control) dialogButton);
            num1 += dialogButton.Width + 5;
            ++num2;
          }
        }
        buttonPanel.Width = num1;
        foreach (Control control in buttonPanel.Controls)
          control.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      }
      return buttonPanel;
    }

    private static void CenterButtons(Panel buttonPanel)
    {
      int num1 = 5;
      int num2 = 0;
      foreach (Control control in buttonPanel.Controls)
      {
        if (control is Button)
          num2 += control.Width + num1;
      }
      int num3 = num2 - num1;
      int num4 = (buttonPanel.Width - num3) / 2;
      foreach (Control control in buttonPanel.Controls)
      {
        if (control is Button)
        {
          control.Left = num4;
          num4 = control.Right + num1;
        }
      }
    }

    private static MessageBoxExForm BuildDialogFormWithImageSide(
      Form parent,
      Point formCenterPoint,
      string message,
      string title,
      MessageBoxIcon icon,
      Image image,
      string[] buttons,
      MessageBoxEx.IsClicked clickHandler,
      out Panel panel)
    {
      MessageBoxExForm configuredForm = MessageBoxEx.GetConfiguredForm(parent, title, 8);
      panel = MessageBoxEx.GetButtonPanel((Form) configuredForm, buttons, clickHandler);
      int width = panel.Width;
      panel.Dock = DockStyle.Bottom;
      configuredForm.Controls.Add((Control) panel);
      int num1;
      int num2;
      if (parent == null)
      {
        num1 = Screen.PrimaryScreen.Bounds.Width - 100;
        num2 = Screen.PrimaryScreen.Bounds.Height - 100;
      }
      else
      {
        Screen screen = Screen.FromControl((Control) parent);
        num1 = screen.Bounds.Width - 40;
        num2 = screen.Bounds.Height - 40;
      }
      int maxHeight = num2 - (panel.Height + 16);
      PictureBox imageBox = MessageBoxEx.GetImageBox(icon, image, num1 / 2, maxHeight);
      StringFormat format = new StringFormat(StringFormat.GenericTypographic);
      SizeF sizeF;
      using (Graphics graphics = configuredForm.CreateGraphics())
        sizeF = graphics.MeasureString(message, configuredForm.Font, num1 / 2 - 14, format);
      int val1 = (int) Math.Round((double) sizeF.Width) + 28;
      int val2 = (int) Math.Round((double) sizeF.Height);
      if (imageBox != null)
      {
        val1 += imageBox.Width + 14;
        val2 = Math.Max(imageBox.Height, val2);
        imageBox.Location = new Point(14, 8);
      }
      configuredForm.ClientSize = new Size(Math.Max(val1, width) + 16, val2 + panel.Height + 16);
      Label label = new Label();
      label.TextAlign = ContentAlignment.MiddleLeft;
      int x1 = 14;
      if (imageBox != null)
        x1 += imageBox.Width + 14;
      label.Bounds = new Rectangle(x1, 0, configuredForm.ClientSize.Width - x1, configuredForm.ClientSize.Height - panel.Height);
      label.Text = message;
      configuredForm.Controls.Add((Control) label);
      configuredForm.Controls.Add((Control) imageBox);
      configuredForm.Controls.Add((Control) panel);
      if (formCenterPoint == Point.Empty)
      {
        ref Point local = ref formCenterPoint;
        Rectangle bounds = Screen.PrimaryScreen.Bounds;
        int x2 = bounds.Width / 2;
        bounds = Screen.PrimaryScreen.Bounds;
        int y = bounds.Height / 2;
        local = new Point(x2, y);
      }
      if (parent == null)
        configuredForm.SetBounds(formCenterPoint.X - configuredForm.Width / 2, formCenterPoint.Y - configuredForm.Height / 2, configuredForm.Width, configuredForm.Height);
      MessageBoxEx.CenterButtons(panel);
      return configuredForm;
    }

    private static MessageBoxExForm BuildDialogFormWithImageTop(
      Form parent,
      Point formCenterPoint,
      string message,
      string title,
      MessageBoxIcon icon,
      Image image,
      string[] buttons,
      MessageBoxEx.IsClicked clickHandler,
      out Panel panel)
    {
      MessageBoxExForm configuredForm = MessageBoxEx.GetConfiguredForm(parent, title, 8);
      PictureBox imageBox = MessageBoxEx.GetImageBox(icon, image, 800, 600);
      if (imageBox != null)
      {
        configuredForm.Controls.Add((Control) imageBox);
        imageBox.Location = new Point(8, 8);
      }
      panel = MessageBoxEx.GetButtonPanel((Form) configuredForm, buttons, clickHandler);
      int width1 = panel.Width;
      panel.Dock = DockStyle.Bottom;
      configuredForm.Controls.Add((Control) panel);
      int width2 = Math.Max(Math.Max(imageBox.Width, 450), width1) + 16;
      WrappingLabel wrappingLabel = new WrappingLabel();
      wrappingLabel.Parent = (Control) configuredForm;
      wrappingLabel.Visible = true;
      wrappingLabel.AutoSize = true;
      wrappingLabel.LockAspect = LockAspect.Width;
      wrappingLabel.Width = width2 - 16;
      wrappingLabel.Text = message;
      configuredForm.Controls.Add((Control) wrappingLabel);
      wrappingLabel.Location = new Point(8, imageBox.Height + 16);
      configuredForm.ClientSize = new Size(width2, imageBox.Height + wrappingLabel.Height + panel.Height + 24);
      if (formCenterPoint == Point.Empty)
      {
        ref Point local = ref formCenterPoint;
        Rectangle bounds = Screen.PrimaryScreen.Bounds;
        int x = bounds.Width / 2;
        bounds = Screen.PrimaryScreen.Bounds;
        int y = bounds.Height / 2;
        local = new Point(x, y);
      }
      if (parent == null)
        configuredForm.SetBounds(formCenterPoint.X - configuredForm.Width / 2, formCenterPoint.Y - configuredForm.Height / 2, configuredForm.Width, configuredForm.Height);
      if (imageBox != null)
        imageBox.Location = new Point((configuredForm.ClientSize.Width - imageBox.Width) / 2, imageBox.Location.Y);
      MessageBoxEx.CenterButtons(panel);
      return configuredForm;
    }

    private static void systemIcon_Paint(object sender, PaintEventArgs e)
    {
      if (!(sender is PictureBox))
        return;
      PictureBox pictureBox = sender as PictureBox;
      if (!(pictureBox.Tag is MessageBoxIcon))
        return;
      Icon icon = (Icon) null;
      switch ((MessageBoxIcon) pictureBox.Tag)
      {
        case MessageBoxIcon.Hand:
          icon = SystemIcons.Error;
          break;
        case MessageBoxIcon.Question:
          icon = SystemIcons.Question;
          break;
        case MessageBoxIcon.Exclamation:
          icon = SystemIcons.Exclamation;
          break;
        case MessageBoxIcon.Asterisk:
          icon = SystemIcons.Asterisk;
          break;
      }
      if (icon == null)
        return;
      e.Graphics.Clear(((Control) sender).BackColor);
      e.Graphics.DrawIcon(icon, 0, 0);
    }

    public static DialogResultEx Show(
      string message,
      string title,
      MessageBoxIcon icon,
      MessageBoxExButtons buttons)
    {
      return MessageBoxEx.Show((Form) null, message, title, icon, buttons);
    }

    public static DialogResultEx Show(
      Form parent,
      string message,
      string title,
      MessageBoxIcon icon,
      MessageBoxExButtons buttons)
    {
      return MessageBoxEx.Show(parent, message, title, icon, (Image) null, false, buttons);
    }

    public static DialogResultEx Show(
      Form parent,
      string message,
      string title,
      Image image,
      bool imageOnTop,
      MessageBoxExButtons buttons)
    {
      return MessageBoxEx.Show(parent, message, title, MessageBoxIcon.None, image, imageOnTop, buttons);
    }

    private static DialogResultEx Show(
      Form parent,
      string message,
      string title,
      MessageBoxIcon icon,
      Image image,
      bool imageOnTop,
      MessageBoxExButtons buttons)
    {
      int length = 0;
      for (int index = 1; index <= 1024; index *= 2)
      {
        MessageBoxExButtons messageBoxExButtons = (MessageBoxExButtons) index;
        if ((buttons & messageBoxExButtons) == messageBoxExButtons)
          ++length;
      }
      string[] buttons1 = new string[length];
      DialogResultEx[] dialogResultExArray = new DialogResultEx[length];
      int index1 = 0;
      for (int index2 = 1; index2 <= 1024; index2 *= 2)
      {
        MessageBoxExButtons key = (MessageBoxExButtons) index2;
        if ((buttons & key) == key)
        {
          buttons1[index1] = (string) MessageBoxEx.ButtonCaptions[(object) key];
          dialogResultExArray[index1] = (DialogResultEx) index2;
          ++index1;
        }
      }
      int index3 = MessageBoxEx.ShowInternal(parent, message, title, icon, image, imageOnTop, buttons1, (MessageBoxEx.IsClicked) null);
      return index3 < 0 || index3 >= length ? DialogResultEx.None : dialogResultExArray[index3];
    }

    public delegate bool IsClicked(string buttonText);

    internal class DialogButton : Button
    {
      public MessageBoxEx.IsClicked ClickHandler;
      public int ButtonIndex;
      private bool _Clicked;

      public bool Clicked => this._Clicked;

      protected override void OnClick(EventArgs e)
      {
        if (this.ClickHandler != null && !this.ClickHandler(this.Text))
          return;
        this._Clicked = true;
        base.OnClick(e);
      }
    }
  }
}
