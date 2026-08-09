//using BioFoundry.Base.Globals;
using BioFoundry.DataAccess.IServices;
using BioFoundry.DataAccess.Services;
using BioFoundry.Shell.Common;
using BioFoundry.Shell.Views;
using Microsoft.Extensions.DependencyInjection;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Unity;
using Refit;
using System;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Threading;
using BioFoundry.Model.IController;
using System.IO;
using BioFoundry.Base.Common;
using System.Collections.Generic;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.Controls.Ctrs;
using System.Threading.Tasks;
using System.Windows.Interop;
using System.Windows.Media;
using System.Threading;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Programes;
using System.ComponentModel.Composition.Hosting;
using BioFoundry.ApplicationManager.Utilities; 
using BioFoundry.ApplicationManager.Datas;
using Prism.Services.Dialogs;  

namespace BioFoundry.Shell
{
    public partial class App : PrismApplication
    {
        private System.Threading.Mutex mutex; 
        private string ProgramLogLocation = ConfigurationManager.AppDataFolder + "\\ProgramLog.txt";
        private bool ExceptionHasBeenLogged;

        public App()
        {
            bool ret;
            mutex = new System.Threading.Mutex(true, "BioFoundry.Shell", out ret);

            if (!ret)
            {
                MessageBox.Show("已有一个程序实例运行", "重复运行", MessageBoxButton.OK, MessageBoxImage.Warning);
                System.Environment.Exit(0);
            }
            Init();


        }
        
        protected override void InitializeShell(Window shell)
        {
            if (Container.Resolve<Views.LoginWindow>().ShowDialog() == false)
                Environment.Exit(0);// 直接强制退出
        }

        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            //containerRegistry.RegisterSingleton(typeof(GlobalValue), () => new GlobalValue());
            //containerRegistry.Register(typeof(MessageService), () => new MessageService(Container.Resolve<IDialogService>())); 
            containerRegistry.Register(typeof(Dispatcher), obj => Application.Current.Dispatcher);
           
            RegisterRepositorr(containerRegistry);
            // 注册弹出窗口的父窗口
            //containerRegistry.RegisterDialogWindow<Views.DialogWindow>();
            //containerRegistry.RegisterDialog<MessageView>();


        }

        protected override IModuleCatalog CreateModuleCatalog()
        {
            var path = Environment.CurrentDirectory + "\\Modules";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            // 自动更新的时候    自动扫描目录
            return new DirectoryModuleCatalog()
            {
                ModulePath = path
            };
        }


        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e); 
        }

        private void Init()
        {
            BaseCompatibilityPreferences.HandleDispatcherRequestProcessingFailure = BaseCompatibilityPreferences.HandleDispatcherRequestProcessingFailureOptions.Throw;
            ProgramLog.LogAction = delegate (string text)
            {
                try
                {
                    File.AppendAllText(ProgramLogLocation, text + Environment.NewLine);
                }
                catch (Exception exception)
                {
                    Log.LogException(exception, "Program Log Write Failure.");
                }
            };
            ProgramLog.LogOperation("Starting BioFoundry: " + Assembly.GetExecutingAssembly().GetName().Version.ToString());
            
            base.DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
           
            Func<Window, string, string, MessageBoxButton, MessageBoxImage, MessageBoxResult, System.Windows.MessageBoxOptions, MessageBoxResult> func 
                = (Window owner, string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult, System.Windows.MessageBoxOptions options) => new  XMessageBox().Show(messageBoxText, caption, button);
            if (func != null)
            {
                UserInteraction.MessageBoxFunction = func;
            }
            else
            {
                UserInteraction.MessageBoxFunction = delegate (Window owner, string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult, System.Windows.MessageBoxOptions options)
                {
                    throw new InvalidOperationException(caption + ": " + messageBoxText);
                };
            }
            base.Startup += App_Startup;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            using (var db = new SystemConfigDataContext()) { db.InitDB(); }

            BuildMefCatalog();
            if (BootStrapper.GetInstance<ConfigurationManager>().GetOrDefault("UseSoftwareRendering", defaultValue: false))
            {
                RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
            }
           
            ProgramManager programManager = BootStrapper.GetInstance<ProgramManager>();
            ProgramLog.LogOperation("Program Load Complete.");
         
            programManager.CommandLineArguments = new List<string>(e.Args);
            string text = e.Args.FirstOrDefault((string a) => File.Exists(a));
            if (string.IsNullOrEmpty(text) || !programManager.TryOpenProgram(text) || !e.Args.Any((string a) => a.ToLower() == "-run"))
            {
                return;
            }
            //Task.Factory.StartNew(delegate
            //{
            //    Thread.Sleep(1000);
            //    while (!ProgramManager.ProgramLoaded)
            //    {
            //        Thread.Sleep(100);
            //    }
            //    programManager.CloseAllWindows(promptForSave: false);
            //    Thread.Sleep(1000);
            //    UIHelper.RunOnGuiThread(delegate
            //    {
            //        ProgramCommands.Run.Execute(null, null);
            //    });
            //});
        }

        private void BuildMefCatalog()
        {
            AggregateCatalog aggregateCatalog = new AggregateCatalog();
            aggregateCatalog.Catalogs.Add(new AssemblyCatalog(Assembly.GetAssembly(typeof(Program))));
            FileInfo fileInfo = new FileInfo(Assembly.GetExecutingAssembly().Location);
            string driversFolder = fileInfo.DirectoryName + "\\Drivers\\";
            if (Directory.Exists(driversFolder))
            {
                SafeDirectoryCatalog directoryCatalog2 = new SafeDirectoryCatalog(driversFolder);
                if (directoryCatalog2.LoadErrors.Any())
                {
                    foreach (string item in directoryCatalog2.LoadErrors.Distinct())
                    {
                        ProgramLog.LogError("Error loading driver: " + item);
                    }
                }
                aggregateCatalog.Catalogs.Add(directoryCatalog2);
            }
            string pluginsFolder = fileInfo.DirectoryName + "\\Plugins\\";
            if (Directory.Exists(pluginsFolder))
            {
               
                SafeDirectoryCatalog directoryCatalog = new SafeDirectoryCatalog(pluginsFolder);
                if (directoryCatalog.LoadErrors.Any())
                {
                    foreach (string loadError in directoryCatalog.LoadErrors)
                    {
                        ProgramLog.LogError("Error plug-ins driver: " + loadError);
                    }
                   
                }
                aggregateCatalog.Catalogs.Add(directoryCatalog);
            }
            BootStrapper.Initialize(aggregateCatalog);



            BootStrapper.AddInstance("BioFoundery", "ApplicationName");
         
            new LogFactory().BuildLogs();
            //LaunchWhenLoaded(delegate
            //{
            //    new DriverManager().CreateDriverListFile();
            //});
        }

        #region 注册
        private void RegisterRepositorr(IContainerRegistry containerRegistry)
        {
            //containerRegistry.Register(typeof(IWebDataAccess), typeof(BaseServices<>));

            containerRegistry.Register<IWebDataAccess, WebDataAccess>();

            Assembly assembly = Assembly.Load("BioFoundry.DataAccess");
            var types = assembly.GetTypes().Where(o => typeof(IBaseService).IsAssignableFrom(o) && !o.IsInterface).ToList();
            foreach (var type in types)
            {
                var faces = type.GetInterfaces().Where(o => o.Name != "IBaseService" && !o.Name.Contains("Base")).ToArray();
                if (faces.Any())
                {
                    var interfaceType = faces.FirstOrDefault();

                    if (interfaceType != null)
                    {
                        containerRegistry.Register(interfaceType, type);
                    }
                }
            }
    
            //var _services = new ServiceCollection();

            //_services.AddSingleton<TokenManager>();
            //_services.AddTransient<AuthHeaderHandler>();
            ////顺序是：TokenManager 、AuthHeaderHandler、LoadRefitAllInterface
            //LoadRefitAllInterface(_services);

            //_services.AddHttpClient();

            //var _serviceProvider = _services.BuildServiceProvider();

            //RegisterTypesWithPrismContainer(containerRegistry, _services);
            //if (!containerRegistry.IsRegistered<IServiceProvider>())
            //{
            //    containerRegistry.RegisterInstance<IServiceProvider>(_serviceProvider);
            //}


        }
        public static void LoadRefitAllInterface(ServiceCollection services)
        {
            string commonUriHost = "https://localhost:5001";
            RefitSettings refitSettings = new RefitSettings(new NewtonsoftJsonContentSerializer());
            refitSettings.Buffered = true;//记录缓存和标头--因为webapi侧要log

            //处理所有1.接口、2.名称以controller为后缀的
            var assemblyInterfaces = Assembly.Load("BioFoundry.Model").GetTypes().Where(o => o.IsInterface && o.Name.Contains("controller", StringComparison.OrdinalIgnoreCase));
            foreach (var typeItem in assemblyInterfaces)
            {
                //检查标签
                var attributes = Attribute.GetCustomAttributes(typeItem, typeof(RefitSetAttribute), false);
                if (null == attributes || attributes.Length <= 0)
                {
                    //一个标签没配置，全部走默认
                    services.AddRefitClient(typeItem, refitSettings).ConfigureHttpClient
                         (c => c.BaseAddress = new Uri(commonUriHost)).AddHttpMessageHandler<AuthHeaderHandler>();

                }
                else
                {
                    var attr = ((RefitSetAttribute)attributes.FirstOrDefault());
                    string MyUriHost = commonUriHost;
                    if (!String.IsNullOrWhiteSpace(attr?.MyUriHost))
                    { //定制
                        MyUriHost = attr.MyUriHost;
                    }

                    //判断isNotAuthHead、使用MyUriHost
                    if (!(attr?.isNotAuthHead ?? false))
                    {
                        services.AddRefitClient(typeItem, refitSettings).ConfigureHttpClient
                            (c => c.BaseAddress = new Uri(MyUriHost)).AddHttpMessageHandler<AuthHeaderHandler>();
                    }
                    else
                    {
                        //为true的不需要配置AuthHead 
                        services.AddRefitClient(typeItem, refitSettings).ConfigureHttpClient
                            (c => c.BaseAddress = new Uri(MyUriHost));
                    }
                }
            }
        }

        private static object ServiceFactory(IContainerProvider container, Func<IServiceProvider, object> implementationFactory)
        {
            var sp = container.Resolve<IServiceProvider>();
            return implementationFactory(sp);
        }
        internal static void RegisterTypesWithPrismContainer(IContainerRegistry containerRegistry, IServiceCollection services)
        {
            foreach (var service in services)
            {
                switch (service.Lifetime)
                {
                    case ServiceLifetime.Singleton:
                        if (service.ImplementationType != null)
                            containerRegistry.RegisterSingleton(service.ServiceType, service.ImplementationType);
                        else if (service.ImplementationInstance != null)
                            containerRegistry.RegisterInstance(service.ServiceType, service.ImplementationInstance);
                        else if (service.ImplementationFactory != null)
                        {
                            containerRegistry.RegisterSingleton(service.ServiceType, c => ServiceFactory(c, service.ImplementationFactory));
                        }
                        break;
                    case ServiceLifetime.Transient:
                        if (service.ImplementationType != null)
                            containerRegistry.Register(service.ServiceType, service.ImplementationType);
                        else if (service.ImplementationFactory != null)
                            containerRegistry.Register(service.ServiceType, c => ServiceFactory(c, service.ImplementationFactory));
                        // Transient Lifetime cannot occur with an Instance
                        break;
                    case ServiceLifetime.Scoped:
                        if (service.ImplementationType != null)
                            containerRegistry.RegisterScoped(service.ServiceType, service.ImplementationType);
                        else if (service.ImplementationType is null)
                            containerRegistry.RegisterScoped(service.ServiceType, c => ServiceFactory(c, service.ImplementationFactory));
                        else if (service.ServiceType.IsAbstract)
                            throw new NotSupportedException($"Cannot register the service {service.ServiceType.FullName} as it is an abstract type");
                        else if (service.ServiceType.IsInterface)
                            throw new NotSupportedException($"Cannot register the service {service.ServiceType.FullName} as it is an interface. You must provide a concrete implementation");
                        else
                            containerRegistry.RegisterScoped(service.ServiceType);
                        break;
                }
            }
        } 
        #endregion
         
        #region 异常处理
        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (!ExceptionHasBeenLogged && e.ExceptionObject is Exception)
            {
                HandleException(e.ExceptionObject as Exception);
            }
        }
        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            if (!ExceptionHasBeenLogged)
            {
                HandleException(e.Exception);
                e.Handled = true;
            }
        }
         
        private void HandleException(Exception exception)
        {
            bool flag = false;
            IEnumerable<IExceptionLogger> instances = BootStrapper.GetInstances<IExceptionLogger>();
            ExceptionHasBeenLogged = true;
            try
            {
                ProgramManager instance = BootStrapper.GetInstance<ProgramManager>();
                if (instance != null && instance.CurrentProgram != null && instance.CurrentProgram.IsRunning)
                {
                    instance.CurrentProgram.SaveVariableStateOnError();
                }
                IMessagingService messagingService = BootStrapCache.MessagingService;
                UnhandledExceptionOccurredMessage unhandledExceptionOccurredMessage = new UnhandledExceptionOccurredMessage(this, exception);
                messagingService.SafePublish(unhandledExceptionOccurredMessage);
                flag = unhandledExceptionOccurredMessage.Handled;
            }
            catch (Exception)
            {
            }
            finally
            {
                if (instances != null && !flag)
                {
                    foreach (IExceptionLogger item in instances)
                    {
                        item.Log(exception);
                    }
                }
            }
        }
       
        #endregion
    }
}
