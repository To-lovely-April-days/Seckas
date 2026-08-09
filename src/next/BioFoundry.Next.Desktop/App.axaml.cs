using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using BioFoundry.Next.Core;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Identity;
using BioFoundry.Next.Core.Time;
using BioFoundry.Next.Core.Programs;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Session;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;
using BioFoundry.Next.Desktop.Services;
using BioFoundry.Next.Desktop.ViewModels;
using BioFoundry.Next.Desktop.Views;

namespace BioFoundry.Next.Desktop;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // 目录不存在就建出来，否则首次运行 Start 页永远是空的，
            // 而用户看不出是"没有方法"还是"路径不对"。
            AppPaths.EnsureDirectory(AppPaths.Programs);
            AppPaths.EnsureDirectory(AppPaths.AppData);

            var session = new WorkcellSession
            {
                // 没接引擎之前一律仿真，避免任何路径意外碰到真实硬件。
                IsSimulation = true
            };

            var library = new FileSystemProgramLibrary();

            // 时间源只有这一处。仿真要能冻结和快进——黑灯运行动辄十几小时，
            // 验证一次方法不能真等一天。
            IClock clock = new SystemClock();

            // 当前是谁。审计、权限、签名三件事共用这一个来源。
            var identity = new IdentityContext();

            // 方法文件读写。JSON 格式，沿用 .pro 扩展名。
            // 账本由 store 在读盘时接上，调用点不用记得。
            var store = new JsonProgramStore(() => new ChangeJournal(clock, identity));

            // 窗口还没建出来，所以文件对话框拿的是延迟求值的 TopLevel。
            var window = new MainWindow();
            var fileDialog = new StorageProviderFileDialogService(() => window);

            // 仪器目录先走 AppData/instruments.json，文件不存在时把内置目录写一份出去，
            // 团队可以直接编辑那个文件加型号、改占地尺寸。驱动层还原后换实现即可。
            var catalog = new JsonInstrumentCatalog(
                onWarning: (message, ex) => AppLog.Warn(message, ex));

            // 流程操作目录。同样是驱动层还原前的过渡实现。
            var operations = new BuiltInProcessOperationCatalog();

            var viewModel = new MainWindowViewModel(
                library,
                session,
                store,
                clock,
                identity,
                catalog,
                operations,
                fileDialog,
                requestExit: () => desktop.Shutdown());

            window.DataContext = viewModel;
            desktop.MainWindow = window;

            // 首屏数据加载。失败不阻塞窗口显示——Start 页会显示空状态。
            _ = viewModel.Start.LoadAsync();

            AppLog.Info($"方法目录: {AppPaths.Programs}");
        }

        base.OnFrameworkInitializationCompleted();
    }
}
