
// Type: Sagian.Controls.SingletonEntity




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using System.Windows.Forms;
using Utilities;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class SingletonEntity : Component, ISupportInitialize
  {
    private const string GUID_STRING = "{33636067-3C8C-47A2-B379-C1F9045F9241}";
    private const string APP_NAME = "SagianSingletonEntities";
    private SingletonUniqueness _Uniqueness = SingletonUniqueness.CurrentSession;
    private string _SingletonName = "Singleton";
    private bool _AutoExit = true;
    private bool _AutoStart = true;
    private bool _FireConnectAtStart = true;
    private int _PortNumber = 1234;
    private Mutex _ChannelMutex;
    private bool _Primary;
    private bool _Started;
    private PreventFormVisible _Preventer;
    private MemoryMappedFile _MMFile;
    private SingletonEntity.SingletonSharedData _SharedData;
    private SingletonEntity.SingletonEventHandler _EventMonitor = (SingletonEntity.SingletonEventHandler) null;
    private Form _OwnerForm;
    private static string testingUniqueName;
    private static int testingConnectCount;

    public SingletonEntity(IContainer container) => container?.Add((IComponent) this);

    public SingletonEntity()
      : this((IContainer) null)
    {
    }

    protected override void Dispose(bool disposing)
    {
      if (!disposing)
        return;
      if (this._Preventer != null)
      {
        this._Preventer.ReleaseForm();
        this._Preventer = (PreventFormVisible) null;
      }
      this.StopSingleton();
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public string UniqueName
    {
      get
      {
        switch (this._Uniqueness)
        {
          case SingletonUniqueness.Desktop:
            return string.Format("{0}-{1}-{2}", (object) this.SingletonName, (object) "{33636067-3C8C-47A2-B379-C1F9045F9241}", (object) Environment.UserName);
          case SingletonUniqueness.Trustee:
            return string.Format("{0}-{1}-{2}-{3}", (object) this.SingletonName, (object) "{33636067-3C8C-47A2-B379-C1F9045F9241}", (object) Environment.MachineName, (object) Environment.UserDomainName);
          default:
            return string.Format("{0}-{1}", (object) this.SingletonName, (object) "{33636067-3C8C-47A2-B379-C1F9045F9241}");
        }
      }
    }

    [Description("The level of uniqueness for the singleton.")]
    [DefaultValue(SingletonUniqueness.CurrentSession)]
    public SingletonUniqueness Uniqueness
    {
      get => this._Uniqueness;
      set => this._Uniqueness = value;
    }

    [DefaultValue("Singleton")]
    [Description("The name of this singleton (used to discriminate from other SingletonEntities).")]
    public string SingletonName
    {
      get => this._SingletonName;
      set => this._SingletonName = value;
    }

    [Description("Sets whether to automatically exit the application if this is not the first instance of the singleton.")]
    [DefaultValue(true)]
    public bool AutoExit
    {
      get => this._AutoExit;
      set => this._AutoExit = value;
    }

    [DefaultValue(true)]
    [Description("Sets whether to start the singleton automatically during initialization.")]
    public bool AutoStart
    {
      get => this._AutoStart;
      set => this._AutoStart = value;
    }

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool Started => this._Started;

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool Primary => this._Primary;

    [Description("When true, the Connect event is fired with the arguments of the primary;  when false, the event will only fire when additional instances are launched.")]
    [DefaultValue(true)]
    public bool FireConnectAtStart
    {
      get => this._FireConnectAtStart;
      set => this._FireConnectAtStart = value;
    }

    public event SingletonConnectEventHandler Connect;

    public event EventHandler Start;

    public event EventHandler Stop;

    [Obsolete("The PortNumber property is no longer used.")]
    [DefaultValue(1234)]
    [Description("This property is obsolete.")]
    public int PortNumber
    {
      get => this._PortNumber;
      set
      {
        if (this._Started)
          return;
        this._PortNumber = value;
      }
    }

    public override ISite Site
    {
      set
      {
        base.Site = value;
        if (!this.DesignMode)
          return;
        IDesignerHost service = (IDesignerHost) this.GetService(typeof (IDesignerHost));
        if (service == null)
          return;
        Control rootComponent = service.RootComponent as Control;
        this._OwnerForm = rootComponent as Form;
        if (this._OwnerForm != null || rootComponent == null)
          return;
        this._OwnerForm = rootComponent.TopLevelControl as Form;
      }
    }

    [Browsable(false)]
    public Form OwnerForm
    {
      get => this._OwnerForm;
      set => this._OwnerForm = value;
    }

    void ISupportInitialize.BeginInit()
    {
    }

    void ISupportInitialize.EndInit()
    {
      if (this.DesignMode || !this.AutoStart || this.Started)
        return;
      this.StartSingleton();
    }

    internal void InternalSendParams(string[] args) => this.OnConnect(new SingletonConnectEventArgs(args));

    protected void OnConnect(SingletonConnectEventArgs e)
    {
      if (this.Connect == null)
        return;
      this.Connect((object) this, e);
    }

    protected void OnStart()
    {
      if (this.Start == null)
        return;
      this.Start((object) this, EventArgs.Empty);
    }

    protected void OnStop()
    {
      if (this.Stop == null)
        return;
      this.Stop((object) this, EventArgs.Empty);
    }

    public bool StartSingleton()
    {
      if (this.DesignMode)
        return false;
      if (this.Started)
        throw new Exception("The singleton has already been started");
      this._ChannelMutex = new Mutex(true, this.UniqueName + "_Channel", out this._Primary);
      if (this._Primary)
      {
        try
        {
          this._MMFile = new MemoryMappedFile((string) null, MapProtection.PageReadWrite, 32768L, this.UniqueName);
          this._EventMonitor = new SingletonEntity.SingletonEventHandler(this, this._MMFile);
          this._SharedData = new SingletonEntity.SingletonSharedData(this._EventMonitor.Handle);
          this._SharedData.Write(this._MMFile);
          this._Started = true;
        }
        finally
        {
          this._ChannelMutex.ReleaseMutex();
        }
      }
      else
      {
        NativeMethods.AllowSetForegroundWindow(-1);
        this._MMFile = new MemoryMappedFile((string) null, MapProtection.PageReadWrite, 32768L, this.UniqueName);
        this._Started = true;
      }
      this.OnStart();
      if (this.AutoExit && !this.Primary && this.OwnerForm != null)
        this._Preventer = new PreventFormVisible(this.OwnerForm);
      if (!this._Primary || this.FireConnectAtStart)
        this.SendParams(Environment.GetCommandLineArgs());
      return this.Primary;
    }

    public void StopSingleton()
    {
      if (this._MMFile != null)
      {
        this._ChannelMutex.Close();
        this._MMFile.Close();
        if (this._EventMonitor != null)
          this._EventMonitor.Close();
        this._MMFile = (MemoryMappedFile) null;
        this.OnStop();
      }
      this._Started = false;
    }

    public void SendParams(params string[] args)
    {
      if (this.DesignMode)
        return;
      if (!this.Started)
        throw new Exception("This singleton has not been started.");
      if (this.Primary)
      {
        this.InternalSendParams(args);
      }
      else
      {
        if (!this._ChannelMutex.WaitOne(TimeSpan.FromSeconds(20.0), false))
          return;
        try
        {
          SingletonEntity.SingletonSharedData.Read(this._MMFile).ConnectToPrimarySingleton(args, this._MMFile);
        }
        finally
        {
          this._ChannelMutex.ReleaseMutex();
        }
      }
    }

    internal static void RunAutomatedTests()
    {
      SingletonEntity.testingConnectCount = 0;
      SingletonEntity.testingUniqueName = Guid.NewGuid().ToString();
      SingletonEntity singletonEntity1 = new SingletonEntity();
      singletonEntity1.AutoExit = false;
      singletonEntity1.AutoStart = false;
      singletonEntity1.Uniqueness = SingletonUniqueness.CurrentSession;
      singletonEntity1.FireConnectAtStart = false;
      singletonEntity1.Connect += new SingletonConnectEventHandler(SingletonEntity.OnTestingConnect);
      singletonEntity1.SingletonName = SingletonEntity.testingUniqueName;
      if (!singletonEntity1.StartSingleton())
        throw new Exception("fail (1)");
      ArrayList arrayList1 = new ArrayList();
      for (int index = 0; index < 20; ++index)
      {
        Thread thread = new Thread(new ThreadStart(SingletonEntity.TestingThread));
        arrayList1.Add((object) thread);
        thread.Start();
      }
      foreach (Thread thread in arrayList1)
      {
        if (!thread.Join(TimeSpan.FromSeconds(30.0)))
          throw new Exception("fail (2)");
      }
      if (SingletonEntity.testingConnectCount != arrayList1.Count)
        throw new Exception("fail (3)");
      singletonEntity1.StopSingleton();
      singletonEntity1.StopSingleton();
      SingletonEntity.testingUniqueName = Guid.NewGuid().ToString();
      Form form = new Form();
      form.Show();
      SingletonEntity singletonEntity2 = new SingletonEntity(form.Container);
      singletonEntity2.AutoExit = true;
      singletonEntity2.FireConnectAtStart = true;
      singletonEntity2.Connect += new SingletonConnectEventHandler(SingletonEntity.OnTestingConnect);
      singletonEntity2.StartSingleton();
      singletonEntity2.SingletonName = SingletonEntity.testingUniqueName;
      bool flag;
      try
      {
        singletonEntity2.StartSingleton();
        flag = true;
      }
      catch (Exception ex)
      {
        flag = false;
      }
      if (flag)
        throw new Exception("fail (4)");
      ArrayList arrayList2 = new ArrayList();
      for (int index = 0; index < 20; ++index)
      {
        Thread thread = new Thread(new ThreadStart(SingletonEntity.TestingThread));
        arrayList2.Add((object) thread);
        thread.Start();
      }
      foreach (Thread thread in arrayList2)
      {
        if (!thread.Join(TimeSpan.FromSeconds(30.0)))
          throw new Exception("fail (2)");
      }
      form.Close();
      if (SingletonEntity.testingConnectCount != arrayList2.Count + 1)
        throw new Exception("fail (3)");
      singletonEntity2.Dispose();
    }

    private static void OnTestingConnect(object sender, SingletonConnectEventArgs e) => ++SingletonEntity.testingConnectCount;

    private static void TestingThread()
    {
      Console.WriteLine("Testing thread created.");
      SingletonEntity singletonEntity = new SingletonEntity();
      singletonEntity.AutoExit = false;
      singletonEntity.AutoStart = false;
      singletonEntity.Uniqueness = SingletonUniqueness.CurrentSession;
      singletonEntity.FireConnectAtStart = false;
      singletonEntity.Connect += new SingletonConnectEventHandler(SingletonEntity.OnTestingConnect);
      singletonEntity.SingletonName = SingletonEntity.testingUniqueName;
      singletonEntity.StartSingleton();
      Thread.Sleep(TimeSpan.FromSeconds(5.0));
      singletonEntity.StopSingleton();
    }

    [Serializable]
    internal class SingletonSharedData
    {
      [NonSerialized]
      public const int MemoryMappedFileSize = 32768;
      private IntPtr _WindowHandle;
      private string[] _Arguments;

      public SingletonSharedData(IntPtr windowHandle)
      {
        this._WindowHandle = windowHandle;
        this._Arguments = new string[0];
      }

      public string[] Arguments => this._Arguments;

      internal static SingletonEntity.SingletonSharedData Read(MemoryMappedFile file) => (SingletonEntity.SingletonSharedData) new BinaryFormatter().Deserialize((Stream) file.GetView(MapAccess.FileMapRead, 0L, 32768));

      internal void Write(MemoryMappedFile file) => new BinaryFormatter().Serialize((Stream) file.GetView(MapAccess.FileMapWrite, 0L, 32768), (object) this);

      internal void ConnectToPrimarySingleton(string[] args, MemoryMappedFile file)
      {
        this._Arguments = args;
        this.Write(file);
        NativeMethods.SendMessage(this._WindowHandle, 1024, 0, 0);
      }
    }

    internal class SingletonEventHandler : NativeWindow
    {
      private SingletonEntity _Owner;
      private MemoryMappedFile _SharedMemory;

      public SingletonEventHandler(SingletonEntity owner, MemoryMappedFile file)
      {
        this._Owner = owner;
        this._SharedMemory = file;
        this.Reset();
      }

      public void Reset()
      {
        this.Close();
        this.CreateHandle(new CreateParams());
      }

      public void Close()
      {
        if (!(this.Handle != IntPtr.Zero))
          return;
        this.DestroyHandle();
      }

      protected override void WndProc(ref Message m)
      {
        if (m.Msg == 1024)
          this._Owner.InternalSendParams(SingletonEntity.SingletonSharedData.Read(this._SharedMemory).Arguments);
        else
          base.WndProc(ref m);
      }
    }
  }
}
