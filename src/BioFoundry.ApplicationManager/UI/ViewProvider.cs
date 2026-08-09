using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.UI
{
    [Export]
    public class ViewProvider
    {
        private Dictionary<string, Func<ViewContext, object, object>> Lookup = new Dictionary<string, Func<ViewContext, object, object>>();

        private IEnumerable<IView> Views;

        private Dictionary<Type, List<IView>> ViewLookup = new Dictionary<Type, List<IView>>();

        public ViewProvider()
        {
            if (BootStrapper.HasBeenInitialized)
            {
                Views = BootStrapper.GetInstances<IView>();
                BuildLookup();
            }
        }

        public void RegisterViewBuilder(Type modelType, Func<ViewContext, object, object> builder)
        {
            Lookup.Add(modelType.ToString(), builder);
        }

        public void RegisterViewBuilder(string key, Func<ViewContext, object, object> builder)
        {
            if (Lookup.ContainsKey(key))
            {
                Lookup[key] = builder;
            }
            else
            {
                Lookup.Add(key, builder);
            }
        }

        public bool HasView(Type type)
        {
            return Lookup.ContainsKey(type.ToString());
        }

        public bool HasView(string key)
        {
            return Lookup.ContainsKey(key);
        }

        public object GetView(string key, object model, ViewContext context)
        {
            if (Lookup.TryGetValue(key, out var value))
            {
                try
                {
                    return value(context, model);
                }
                catch (Exception ex)
                {
                    return LanguageManager.Instance.GetLangValue("Could not build view:") + ex.Message;
                }
            }

            return null;
        }

        public object GetView(Type modelType, object model, ViewContext context)
        {
            return GetView(modelType.ToString(), model, context);
        }

        public object GetView(object viewModel, ViewContexts context)
        {
            if (viewModel == null)
            {
                return null;
            }

            if (HasView(viewModel.GetType().ToString()))
            {
                return GetView(viewModel.GetType(), viewModel, (ViewContext)Enum.Parse(typeof(ViewContext), context.ToString()));
            }

            Type type = viewModel.GetType();
            if (ViewLookup.ContainsKey(type))
            {
                IView view = ViewLookup[type].FirstOrDefault((IView v) => (v.ViewContext & context) > ViewContexts.Default);
                if (view != null)
                {
                    object obj = Activator.CreateInstance(view.GetType());
                    if (obj is FrameworkElement && (obj as FrameworkElement).DataContext == null)
                    {
                        (obj as FrameworkElement).DataContext = viewModel;
                    }

                    if (obj is INotifyWhenShown)
                    {
                        (obj as INotifyWhenShown).OnShown();
                    }

                    return obj;
                }
            }

            return viewModel.ToString();
        }

        public void BuildLookup()
        {
            foreach (IView view in Views)
            {
                if (!ViewLookup.ContainsKey(view.ViewModelType))
                {
                    ViewLookup.Add(view.ViewModelType, new List<IView>());
                }

                ViewLookup[view.ViewModelType].Add(view);
            }
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            ViewContexts context = ViewContexts.Default;
            if (parameter is string)
            {
                context = (ViewContexts)Enum.Parse(typeof(ViewContexts), parameter as string, ignoreCase: true);
            }

            if (parameter is ViewContexts)
            {
                context = (ViewContexts)parameter;
            }

            return GetView(value, context);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
