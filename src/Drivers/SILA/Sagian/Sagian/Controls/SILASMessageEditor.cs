
// Type: Sagian.Controls.SILASMessageEditor




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class SILASMessageEditor : TreeBase
  {
    private ImageContextMenu imageContextMenu1;
    private ImageMenuItem insertKey;
    private ImageMenuItem insertMessage;
    private ImageMenuItem deleteItem;
    private TextBox msgValue;
    private Bitmap keyImage;
    private Bitmap msgImage;
    private bool updating = false;
    private SILASMessageEditor.ISILASMessage _SILASMessage;

    public SILASMessageEditor()
    {
      this.InitializeComponent();
      try
      {
        this.keyImage = new Bitmap(this.GetType(), "Tree.key2.png");
        this.msgImage = new Bitmap(this.GetType(), "Tree.mail.png");
      }
      catch
      {
      }
      this.Controls.Add((Control) this.msgValue);
      this.insertKey.Click += new EventHandler(this.insertKey_Click);
      this.insertMessage.Click += new EventHandler(this.insertMessage_Click);
      this.deleteItem.Click += new EventHandler(this.deleteItem_Click);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public new TreeColumnCollection Columns => base.Columns;

    private void InitializeComponent()
    {
      TreeColumn treeColumn1 = new TreeColumn();
      TreeColumn treeColumn2 = new TreeColumn();
      this.imageContextMenu1 = new ImageContextMenu();
      this.insertKey = new ImageMenuItem();
      this.insertMessage = new ImageMenuItem();
      this.deleteItem = new ImageMenuItem();
      this.msgValue = new TextBox();
      this.Columns.Clear();
      treeColumn1.Text = "Key";
      treeColumn1.Width = 250;
      treeColumn2.Text = "Value";
      treeColumn2.Width = 250;
      this.Columns.AddRange(new TreeColumn[2]
      {
        treeColumn1,
        treeColumn2
      });
      this.ColumnsVisible = true;
      this.ContextMenu = (ContextMenu) this.imageContextMenu1;
      this.RightClickSelect = true;
      this.Size = new Size(300, 300);
      this.imageContextMenu1.ImageMenuItems.AddRange(new ImageMenuItem[3]
      {
        this.insertKey,
        this.insertMessage,
        this.deleteItem
      });
      this.insertKey.Index = 0;
      this.insertKey.Shortcut = Shortcut.Ins;
      this.insertKey.Text = "Insert Key";
      this.insertMessage.Index = 1;
      this.insertMessage.Shortcut = Shortcut.CtrlIns;
      this.insertMessage.Text = "Insert Message";
      this.deleteItem.Index = 2;
      this.deleteItem.Shortcut = Shortcut.Del;
      this.deleteItem.Text = "Delete Item";
      this.msgValue.Location = new Point(0, 0);
      this.msgValue.Name = "msgValue";
      this.msgValue.TabIndex = 0;
      this.msgValue.Text = "";
      this.msgValue.Visible = false;
      this.msgValue.WordWrap = false;
      this.msgValue.KeyPress += new KeyPressEventHandler(this.msgValue_KeyPress);
      this.msgValue.TextChanged += new EventHandler(this.msgValue_TextChanged);
      this.msgValue.Leave += new EventHandler(this.msgValue_Leave);
    }

    private bool BeginUpdateGuard()
    {
      if (this.updating)
        return false;
      this.updating = true;
      return true;
    }

    private void EndUpdateGuard() => this.updating = false;

    private bool IsMessage(Node n) => n.Tag is SILASMessageEditor.ISILASMessage;

    private string NewKey(SILASMessageEditor.ISILASMessage parent)
    {
      string Key = nameof (NewKey);
      if (!parent.ValueExists(Key))
        return Key;
      int num = 2;
      while (parent.ValueExists(string.Format("{0}{1}", (object) Key, (object) num)))
        ++num;
      return string.Format("{0}{1}", (object) Key, (object) num);
    }

    private string NewMessageKey(SILASMessageEditor.ISILASMessage parent)
    {
      string Key = "NewMessage";
      if (!parent.MessageExists(Key))
        return Key;
      int num = 2;
      while (parent.MessageExists(string.Format("{0}{1}", (object) Key, (object) num)))
        ++num;
      return string.Format("{0}{1}", (object) Key, (object) num);
    }

    protected void UpdateMessageContents(Node parentNode, SILASMessageEditor.ISILASMessage data)
    {
      if (parentNode == null)
      {
        this.Nodes.Clear();
        if (data == null)
          return;
        Node node = new Node();
        node.Text = "Root";
        node.Expanded = true;
        node.Image = (Image) this.msgImage;
        node.Tag = (object) data;
        this.Nodes.Add(node);
        this.UpdateMessageContents(node, data);
      }
      else
      {
        parentNode.Children.Clear();
        for (int Index = 0; Index < data.MessageCount; ++Index)
        {
          Node node = new Node();
          node.Text = data.get_MessageKeys(Index);
          node.Image = (Image) this.msgImage;
          SILASMessageEditor.ISILASMessage messages = data.get_Messages((object) Index);
          node.Tag = (object) messages;
          parentNode.Children.Add(node);
          this.UpdateMessageContents(node, messages);
        }
        for (int Index = 0; Index < data.ValueCount; ++Index)
        {
          Node node = new Node();
          node.Text = data.get_ValueKeys(Index);
          node.Image = (Image) this.keyImage;
          string strings = data.get_Strings((object) Index);
          node.Items.Add(strings);
          node.Tag = (object) strings;
          parentNode.Children.Add(node);
        }
      }
    }

    public void RefreshTree() => this.UpdateMessageContents((Node) null, this._SILASMessage);

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object SILASMessage
    {
      get => (object) this._SILASMessage;
      set
      {
        this._SILASMessage = value as SILASMessageEditor.ISILASMessage;
        this.RefreshTree();
      }
    }

    protected override void OnNodeEdited(NodeTextEventArgs e)
    {
      SILASMessageEditor.ISILASMessage tag = e.Node.Parent.Tag as SILASMessageEditor.ISILASMessage;
      if (this.IsMessage(e.Node))
      {
        if (tag.MessageExists(e.NewText))
        {
          e.NewText = e.Node.Text;
        }
        else
        {
          tag.RemoveMessage(e.Node.Text);
          tag.AddValue(e.NewText, e.Node.Tag);
        }
      }
      else if (tag.ValueExists(e.NewText))
      {
        e.NewText = e.Node.Text;
      }
      else
      {
        tag.RemoveValue(e.Node.Text);
        tag.AddValue(e.NewText, (object) e.Node.Items[0].Text);
      }
      base.OnNodeEdited(e);
    }

    protected override void OnFocusedNodeChanged(NodeEventArgs e)
    {
      if (!this.BeginUpdateGuard())
        return;
      try
      {
        if (e.Node == null || e.Node.Tag is SILASMessageEditor.ISILASMessage)
        {
          this.msgValue.Tag = (object) null;
          this.msgValue.Text = "";
          this.msgValue.Visible = false;
        }
        else
        {
          this.msgValue.Tag = (object) e.Node;
          this.msgValue.Text = e.Node.Items[0].Text;
          Rectangle rectangle = this.NodeRectangle(e.Node, NodeHitTest.Item, 1);
          this.msgValue.SetBounds(rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height);
          this.msgValue.Visible = true;
        }
      }
      finally
      {
        this.EndUpdateGuard();
      }
      base.OnFocusedNodeChanged(e);
    }

    private void msgValue_TextChanged(object sender, EventArgs e)
    {
      if (!this.BeginUpdateGuard())
        return;
      try
      {
        if (!(this.msgValue.Tag is Node tag) || tag.Tag is SILASMessageEditor.ISILASMessage)
          return;
        string text = this.msgValue.Text;
        tag.Items[0].Text = text;
        (tag.Parent.Tag as SILASMessageEditor.ISILASMessage).set_Values((object) tag.Text, (object) text);
      }
      finally
      {
        this.EndUpdateGuard();
      }
    }

    private void msgValue_KeyPress(object sender, KeyPressEventArgs e)
    {
      switch ((byte) e.KeyChar)
      {
        case 13:
        case 27:
          e.Handled = true;
          this.Focus();
          break;
      }
    }

    private void msgValue_Leave(object sender, EventArgs e) => this.msgValue_TextChanged(sender, e);

    private void deleteItem_Click(object sender, EventArgs e)
    {
      Node focusedNode = this.FocusedNode;
      Node parent = focusedNode.Parent;
      if (parent.Parent == null)
        return;
      Node n = (focusedNode.NextSibling ?? focusedNode.PreviousSibling) ?? parent;
      SILASMessageEditor.ISILASMessage tag = parent.Tag as SILASMessageEditor.ISILASMessage;
      if (this.IsMessage(focusedNode))
      {
        if (!tag.MessageExists(focusedNode.Text))
          return;
        tag.RemoveMessage(focusedNode.Text);
        parent.Children.Remove(focusedNode);
      }
      else
      {
        if (!tag.ValueExists(focusedNode.Text))
          return;
        tag.RemoveValue(focusedNode.Text);
        parent.Children.Remove(focusedNode);
      }
      this.SelectNode(n);
      n.Focused = true;
    }

    private void insertKey_Click(object sender, EventArgs e)
    {
      Node node1 = this.SelectedNode;
      if (node1 == null)
        return;
      if (!(node1.Tag is SILASMessageEditor.ISILASMessage tag))
      {
        node1 = node1.Parent;
        tag = node1.Tag as SILASMessageEditor.ISILASMessage;
      }
      Node node2 = new Node();
      node2.Text = this.NewKey(tag);
      node2.Image = (Image) this.keyImage;
      node2.Items.Add("");
      node2.Tag = (object) "";
      tag.AddValue(node2.Text, node2.Tag);
      node1.Children.Add(node2);
      this.SelectNode(node2);
      this.EditNode(node2);
    }

    private void insertMessage_Click(object sender, EventArgs e)
    {
      Node node1 = this.FocusedNode;
      if (node1 == null)
        return;
      if (!(node1.Tag is SILASMessageEditor.ISILASMessage tag))
      {
        node1 = node1.Parent;
        tag = node1.Tag as SILASMessageEditor.ISILASMessage;
      }
      Node node2 = new Node();
      string Key = this.NewMessageKey(tag);
      node2.Text = Key;
      node2.Image = (Image) this.msgImage;
      node2.Tag = (object) tag.AddMessage(Key);
      tag.AddValue(node2.Text, node2.Tag);
      node1.Children.Add(node2);
      this.SelectNode(node2);
      this.EditNode(node2);
    }

    [Guid("63EFCA9E-4D3C-4FEB-8DFB-82E292EFFFFE")]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    public interface ISILASMessage
    {
      object get_Items(string Key);

      void set_Items(string Key, object Value);

      void AddValue(string Key, object Value);

      object get_Values(object Item);

      void set_Values(object Item, object Value);

      int ValueCount { get; }

      bool ValueExists(string Key);

      int IndexOfValue(string Key);

      object get_DefaultValue(object Item, object DefaultValue);

      string get_ValueKeys(int Index);

      object RemoveValue(string Key);

      object GetValueInPath(string Path, object DefaultValue);

      void PutValueInPath(string Path, object Value);

      void ClearValues();

      SILASMessageEditor.ISILASMessage AddMessage(string Key);

      SILASMessageEditor.ISILASMessage get_Messages(object Item);

      void set_Messages(object Item, SILASMessageEditor.ISILASMessage Value);

      int MessageCount { get; }

      bool MessageExists(string Key);

      int IndexOfMessage(string Key);

      string get_MessageKeys(int Index);

      SILASMessageEditor.ISILASMessage RemoveMessage(string Key);

      SILASMessageEditor.ISILASMessage get_MessageInPath(string Path);

      void set_MessageInPath(string Path, SILASMessageEditor.ISILASMessage Value);

      void ClearMessages();

      SILASMessageEditor.ISILASMessage CreateCopy();

      void MergeWith(SILASMessageEditor.ISILASMessage SILASMessage);

      bool EqualsMessage(SILASMessageEditor.ISILASMessage SILASMessage);

      string get_Strings(object Item);

      string get_DefaultString(object Item, string DefaultValue);

      string GetStringInPath(string Path, string DefaultValue);
    }
  }
}
