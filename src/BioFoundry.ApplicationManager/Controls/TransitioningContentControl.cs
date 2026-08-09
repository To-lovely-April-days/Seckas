using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.TimeZoneInfo;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows;
using System.Windows.Media;

namespace BioFoundry.ApplicationManager.Controls
{
    internal static class VisualStates
    {
        public const string GroupCommon = "CommonStates";
        public const string StateNormal = "Normal";
        public const string StateReadOnly = "ReadOnly";
        public const string StateMouseOver = "MouseOver";
        public const string StatePressed = "Pressed";
        public const string StateDisabled = "Disabled";
        public const string GroupFocus = "FocusStates";
        public const string StateUnfocused = "Unfocused";
        public const string StateFocused = "Focused";
        public const string GroupSelection = "SelectionStates";
        public const string StateSelected = "Selected";
        public const string StateUnselected = "Unselected";
        public const string StateSelectedInactive = "SelectedInactive";
        public const string GroupExpansion = "ExpansionStates";
        public const string StateExpanded = "Expanded";
        public const string StateCollapsed = "Collapsed";
        public const string GroupPopup = "PopupStates";
        public const string StatePopupOpened = "PopupOpened";
        public const string StatePopupClosed = "PopupClosed";
        public const string GroupValidation = "ValidationStates";
        public const string StateValid = "Valid";
        public const string StateInvalidFocused = "InvalidFocused";
        public const string StateInvalidUnfocused = "InvalidUnfocused";
        public const string GroupExpandDirection = "ExpandDirectionStates";
        public const string StateExpandDown = "ExpandDown";
        public const string StateExpandUp = "ExpandUp";
        public const string StateExpandLeft = "ExpandLeft";
        public const string StateExpandRight = "ExpandRight";
        public const string GroupHasItems = "HasItemsStates";
        public const string StateHasItems = "HasItems";
        public const string StateNoItems = "NoItems";
        public const string GroupIncrease = "IncreaseStates";
        public const string StateIncreaseEnabled = "IncreaseEnabled";
        public const string StateIncreaseDisabled = "IncreaseDisabled";
        public const string GroupDecrease = "DecreaseStates";
        public const string StateDecreaseEnabled = "DecreaseEnabled";
        public const string StateDecreaseDisabled = "DecreaseDisabled";
        public const string GroupInteractionMode = "InteractionModeStates";
        public const string StateEdit = "Edit";
        public const string StateDisplay = "Display";
        public const string GroupLocked = "LockedStates";
        public const string StateLocked = "Locked";
        public const string StateUnlocked = "Unlocked";
        public const string StateActive = "Active";
        public const string StateInactive = "Inactive";
        public const string GroupActive = "ActiveStates";
        public const string StateUnwatermarked = "Unwatermarked";
        public const string StateWatermarked = "Watermarked";
        public const string GroupWatermark = "WatermarkStates";
        public const string StateCalendarButtonUnfocused = "CalendarButtonUnfocused";
        public const string StateCalendarButtonFocused = "CalendarButtonFocused";
        public const string GroupCalendarButtonFocus = "CalendarButtonFocusStates";
        public const string StateBusy = "Busy";
        public const string StateIdle = "Idle";
        public const string GroupBusyStatus = "BusyStatusStates";
        public const string StateVisible = "Visible";
        public const string StateHidden = "Hidden";
        public const string GroupVisibility = "VisibilityStates";

        public static void GoToState(Control control, bool useTransitions, params string[] stateNames)
        {
            foreach (string stateName in stateNames)
            {
                if (VisualStateManager.GoToState((FrameworkElement)control, stateName, useTransitions))
                    break;
            }
        }

        public static FrameworkElement GetImplementationRoot(
          DependencyObject dependencyObject)
        {
            return VisualTreeHelper.GetChildrenCount(dependencyObject) != 1 ? (FrameworkElement)null : VisualTreeHelper.GetChild(dependencyObject, 0) as FrameworkElement;
        }

        public static VisualStateGroup TryGetVisualStateGroup(
          DependencyObject dependencyObject,
          string groupName)
        {
            FrameworkElement implementationRoot = VisualStates.GetImplementationRoot(dependencyObject);
            return implementationRoot == null ? (VisualStateGroup)null : VisualStateManager.GetVisualStateGroups(implementationRoot).OfType<VisualStateGroup>().FirstOrDefault<VisualStateGroup>((Func<VisualStateGroup, bool>)(group => string.CompareOrdinal(groupName, group.Name) == 0));
        }
    }
    public enum TransitionType
    {
        Default,
        Normal,
        Up,
        Down,
        Right,
        RightReplace,
        Left,
        LeftReplace,
        Custom,
    }

    public class TransitioningContentControl : ContentControl
    {
        internal const string PresentationGroup = "PresentationStates";
        internal const string NormalState = "Normal";
        internal const string PreviousContentPresentationSitePartName = "PreviousContentPresentationSite";
        internal const string CurrentContentPresentationSitePartName = "CurrentContentPresentationSite";
        private bool _allowIsTransitioningWrite;
        private Storyboard _currentTransition;
        public const TransitionType DefaultTransitionState = TransitionType.Default;
        public static readonly DependencyProperty IsTransitioningProperty = DependencyProperty.Register(nameof(IsTransitioning), typeof(bool), typeof(TransitioningContentControl), new PropertyMetadata(new PropertyChangedCallback(TransitioningContentControl.OnIsTransitioningPropertyChanged)));
        public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(nameof(Transition), typeof(TransitionType), typeof(TransitioningContentControl), (PropertyMetadata)new FrameworkPropertyMetadata((object)TransitionType.Default, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.Inherits, new PropertyChangedCallback(TransitioningContentControl.OnTransitionPropertyChanged)));
        public static readonly DependencyProperty RestartTransitionOnContentChangeProperty = DependencyProperty.Register(nameof(RestartTransitionOnContentChange), typeof(bool), typeof(TransitioningContentControl), new PropertyMetadata((object)false, new PropertyChangedCallback(TransitioningContentControl.OnRestartTransitionOnContentChangePropertyChanged)));
        public static readonly DependencyProperty CustomVisualStatesProperty = DependencyProperty.Register(nameof(CustomVisualStates), typeof(ObservableCollection<VisualState>), typeof(TransitioningContentControl), new PropertyMetadata((PropertyChangedCallback)null));
        public static readonly DependencyProperty CustomVisualStatesNameProperty = DependencyProperty.Register(nameof(CustomVisualStatesName), typeof(string), typeof(TransitioningContentControl), new PropertyMetadata((object)"CustomTransition"));

        private ContentPresenter CurrentContentPresentationSite { get; set; }

        private ContentPresenter PreviousContentPresentationSite { get; set; }

        public event RoutedEventHandler TransitionCompleted;

        public ObservableCollection<VisualState> CustomVisualStates
        {
            get => (ObservableCollection<VisualState>)this.GetValue(TransitioningContentControl.CustomVisualStatesProperty);
            set => this.SetValue(TransitioningContentControl.CustomVisualStatesProperty, (object)value);
        }

        public string CustomVisualStatesName
        {
            get => (string)this.GetValue(TransitioningContentControl.CustomVisualStatesNameProperty);
            set => this.SetValue(TransitioningContentControl.CustomVisualStatesNameProperty, (object)value);
        }

        public bool IsTransitioning
        {
            get => (bool)this.GetValue(TransitioningContentControl.IsTransitioningProperty);
            private set
            {
                this._allowIsTransitioningWrite = true;
                this.SetValue(TransitioningContentControl.IsTransitioningProperty, (object)value);
                this._allowIsTransitioningWrite = false;
            }
        }

        public TransitionType Transition
        {
            get => (TransitionType)this.GetValue(TransitioningContentControl.TransitionProperty);
            set => this.SetValue(TransitioningContentControl.TransitionProperty, (object)value);
        }

        public bool RestartTransitionOnContentChange
        {
            get => (bool)this.GetValue(TransitioningContentControl.RestartTransitionOnContentChangeProperty);
            set => this.SetValue(TransitioningContentControl.RestartTransitionOnContentChangeProperty, (object)value);
        }

        private static void OnIsTransitioningPropertyChanged(
          DependencyObject d,
          DependencyPropertyChangedEventArgs e)
        {
            TransitioningContentControl transitioningContentControl = (TransitioningContentControl)d;
            if (!transitioningContentControl._allowIsTransitioningWrite)
            {
                transitioningContentControl.IsTransitioning = (bool)e.OldValue;
                throw new InvalidOperationException();
            }
        }

        private Storyboard CurrentTransition
        {
            get => this._currentTransition;
            set
            {
                if (this._currentTransition != null)
                    this._currentTransition.Completed -= new EventHandler(this.OnTransitionCompleted);
                this._currentTransition = value;
                if (this._currentTransition == null)
                    return;
                this._currentTransition.Completed += new EventHandler(this.OnTransitionCompleted);
            }
        }

        private static void OnTransitionPropertyChanged(
        DependencyObject d,
          DependencyPropertyChangedEventArgs e)
        {
            TransitioningContentControl transitioningContentControl = (TransitioningContentControl)d;
            TransitionType oldValue = (TransitionType)e.OldValue;
            TransitionType newValue = (TransitionType)e.NewValue;
            if (transitioningContentControl.IsTransitioning)
                transitioningContentControl.AbortTransition();
            Storyboard storyboard = transitioningContentControl.GetStoryboard(newValue);
            if (storyboard == null)
            {
                if (VisualStates.TryGetVisualStateGroup((DependencyObject)transitioningContentControl, "PresentationStates") == null)
                {
                    transitioningContentControl.CurrentTransition = (Storyboard)null;
                }
                else
                {
                    transitioningContentControl.SetValue(TransitioningContentControl.TransitionProperty, (object)oldValue);
                    throw new ArgumentException(string.Format((IFormatProvider)CultureInfo.CurrentCulture, "Temporary removed exception message", new object[1]
                    {
            (object) newValue
                    }));
                }
            }
            else
                transitioningContentControl.CurrentTransition = storyboard;
        }

        private static void OnRestartTransitionOnContentChangePropertyChanged(
          DependencyObject d,
          DependencyPropertyChangedEventArgs e)
        {
            ((TransitioningContentControl)d).OnRestartTransitionOnContentChangeChanged((bool)e.OldValue, (bool)e.NewValue);
        }

        protected virtual void OnRestartTransitionOnContentChangeChanged(bool oldValue, bool newValue)
        {
        }

        public TransitioningContentControl()
        {
            this.CustomVisualStates = new ObservableCollection<VisualState>();
            this.DefaultStyleKey = (object)typeof(TransitioningContentControl);
        }

        public override void OnApplyTemplate()
        {
            if (this.IsTransitioning)
                this.AbortTransition();
            if (this.CustomVisualStates != null && this.CustomVisualStates.Any<VisualState>())
            {
                VisualStateGroup visualStateGroup = VisualStates.TryGetVisualStateGroup((DependencyObject)this, "PresentationStates");
                if (visualStateGroup != null)
                {
                    foreach (VisualState customVisualState in (Collection<VisualState>)this.CustomVisualStates)
                        visualStateGroup.States.Add((object)customVisualState);
                }
            }
            base.OnApplyTemplate();
            this.PreviousContentPresentationSite = this.GetTemplateChild("PreviousContentPresentationSite") as ContentPresenter;
            this.CurrentContentPresentationSite = this.GetTemplateChild("CurrentContentPresentationSite") as ContentPresenter;
            if (this.CurrentContentPresentationSite != null)
            {
                this.CurrentContentPresentationSite.ContentTemplate = this.ContentTemplateSelector == null ? this.ContentTemplate : this.ContentTemplateSelector.SelectTemplate(this.Content, (DependencyObject)this);
                this.CurrentContentPresentationSite.Content = this.Content;
            }
            Storyboard storyboard = this.GetStoryboard(this.Transition);
            this.CurrentTransition = storyboard;
            if (storyboard == null)
            {
                TransitionType transition = this.Transition;
                this.Transition = TransitionType.Default;
                throw new ArgumentException(string.Format("'{0}' Transition could not be found!", (object)transition), "Transition");
            }
            VisualStateManager.GoToState((FrameworkElement)this, "Normal", false);
        }

        protected override void OnContentChanged(object oldContent, object newContent)
        {
            base.OnContentChanged(oldContent, newContent);
            this.StartTransition(oldContent, newContent);
        }

        private void StartTransition(object oldContent, object newContent)
        {
            if (this.CurrentContentPresentationSite == null || this.PreviousContentPresentationSite == null)
                return;
            if (this.RestartTransitionOnContentChange)
                this.CurrentTransition.Completed -= new EventHandler(this.OnTransitionCompleted);
            if (this.ContentTemplateSelector != null)
            {
                this.PreviousContentPresentationSite.ContentTemplate = this.ContentTemplateSelector.SelectTemplate(oldContent, (DependencyObject)this);
                this.CurrentContentPresentationSite.ContentTemplate = this.ContentTemplateSelector.SelectTemplate(newContent, (DependencyObject)this);
            }
            this.CurrentContentPresentationSite.Content = newContent;
            this.PreviousContentPresentationSite.Content = oldContent;
            if (this.IsTransitioning && !this.RestartTransitionOnContentChange)
                return;
            if (this.RestartTransitionOnContentChange)
                this.CurrentTransition.Completed += new EventHandler(this.OnTransitionCompleted);
            this.IsTransitioning = true;
            VisualStateManager.GoToState((FrameworkElement)this, "Normal", false);
            VisualStateManager.GoToState((FrameworkElement)this, this.GetTransitionName(this.Transition), true);
        }

        public void ReloadTransition()
        {
            if (this.CurrentContentPresentationSite == null || this.PreviousContentPresentationSite == null)
                return;
            if (this.RestartTransitionOnContentChange)
                this.CurrentTransition.Completed -= new EventHandler(this.OnTransitionCompleted);
            if (this.IsTransitioning && !this.RestartTransitionOnContentChange)
                return;
            if (this.RestartTransitionOnContentChange)
                this.CurrentTransition.Completed += new EventHandler(this.OnTransitionCompleted);
            this.IsTransitioning = true;
            VisualStateManager.GoToState((FrameworkElement)this, "Normal", false);
            VisualStateManager.GoToState((FrameworkElement)this, this.GetTransitionName(this.Transition), true);
        }

        private void OnTransitionCompleted(object sender, EventArgs e)
        {
            this.AbortTransition();
            RoutedEventHandler transitionCompleted = this.TransitionCompleted;
            if (transitionCompleted == null)
                return;
            transitionCompleted((object)this, new RoutedEventArgs());
        }

        public void AbortTransition()
        {
            VisualStateManager.GoToState((FrameworkElement)this, "Normal", false);
            this.IsTransitioning = false;
            if (this.PreviousContentPresentationSite == null)
                return;
            this.PreviousContentPresentationSite.Content = (object)null;
        }

        private Storyboard GetStoryboard(TransitionType newTransition)
        {
            VisualStateGroup visualStateGroup = VisualStates.TryGetVisualStateGroup((DependencyObject)this, "PresentationStates");
            Storyboard storyboard = (Storyboard)null;
            if (visualStateGroup != null)
            {
                string transitionName = this.GetTransitionName(newTransition);
                storyboard = visualStateGroup.States.OfType<VisualState>().Where<VisualState>((Func<VisualState, bool>)(state => state.Name == transitionName)).Select<VisualState, Storyboard>((Func<VisualState, Storyboard>)(state => state.Storyboard)).FirstOrDefault<Storyboard>();
            }
            return storyboard;
        }

        private string GetTransitionName(TransitionType transition)
        {
            switch (transition)
            {
                case TransitionType.Normal:
                    return "Normal";
                case TransitionType.Up:
                    return "UpTransition";
                case TransitionType.Down:
                    return "DownTransition";
                case TransitionType.Right:
                    return "RightTransition";
                case TransitionType.RightReplace:
                    return "RightReplaceTransition";
                case TransitionType.Left:
                    return "LeftTransition";
                case TransitionType.LeftReplace:
                    return "LeftReplaceTransition";
                case TransitionType.Custom:
                    return this.CustomVisualStatesName;
                default:
                    return "DefaultTransition";
            }
        }
    }
}
