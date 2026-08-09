

using System;
using System.Collections;
using System.Drawing;
using System.Text;
using System.Windows;
using Utilities;

namespace Sagian.QueueEngine
{
    public class QueueEngine : IExecutive, IActionCallback
    {
        //private SyncWindow _Window;
        private Hashtable _Resources;
        private Graph _Graph;
        private Hashtable _RunningActionTable;
        private Context _Context;
        private IExecutive _Executive;
        private IActionCallback _ActionCallback;
        private bool _Paused;

        public QueueEngine()
        {
            this._Paused = false;
            this._Executive = (IExecutive)this;
            this._ActionCallback = (IActionCallback)this;
            //this._Window = new SyncWindow();
            this._Resources = new Hashtable();
            this._Graph = new Graph();
            this._RunningActionTable = new Hashtable();
            this._Context = (Context)null;
        }

        public IExecutive Executive
        {
            get => this._Executive;
            set
            {
                this._Executive = value;
                if (this._Executive != null)
                    return;
                this._Executive = (IExecutive)this;
            }
        }

        public IActionCallback ActionCallback
        {
            get => this._ActionCallback;
            set
            {
                this._ActionCallback = value;
                if (this._ActionCallback != null)
                    return;
                this._ActionCallback = (IActionCallback)this;
            }
        }

        public TimeSpan EstimatedTimeToCompletion
        {
            get
            {
                TimeSpan timeToCompletion = TimeSpan.Zero;
                foreach (EngineNode node in (CollectionBase)this._Graph.Nodes)
                {
                    node.EstimatedStartTime = TimeSpan.Zero;
                    foreach (Edge inEdge in (CollectionBase)node.InEdges)
                    {
                        EngineNode from = (EngineNode)inEdge.From;
                        TimeSpan timeSpan = from.EstimatedStartTime + from.Action.TimeEstimate;
                        if (timeSpan > node.EstimatedStartTime)
                            node.EstimatedStartTime = timeSpan;
                    }
                    if (node.EstimatedStartTime + node.Action.TimeEstimate > timeToCompletion)
                        timeToCompletion = node.EstimatedStartTime + node.Action.TimeEstimate;
                }
                return timeToCompletion;
            }
        }

        public ArrayList CurrentResources
        {
            get
            {
                ArrayList currentResources = new ArrayList();
                foreach (object key in (IEnumerable)this._Resources.Keys)
                    currentResources.Add(key);
                return currentResources;
            }
        }

        public ArrayList CurrentActions
        {
            get
            {
                ArrayList currentActions = new ArrayList();
                foreach (EngineNode node in (CollectionBase)this._Graph.Nodes)
                    currentActions.Add((object)node.Action);
                return currentActions;
            }
        }

        private void AddEdge(Node from, Node to)
        {
            if (from == to)
                return;
            this._Graph.AddEdge(new Edge(from, to));
        }

        private bool EdgeExists(Node from, Node to)
        {
            foreach (Edge outEdge in (CollectionBase)from.OutEdges)
            {
                if (outEdge.To == to)
                    return true;
            }
            return false;
        }

        private void AddResourceEdge(object resource, Node toNode)
        {
            if (this._Resources.Contains(resource))
            {
                Node resource1 = (Node)this._Resources[resource];
                if (!this.EdgeExists(resource1, toNode))
                    this.AddEdge(resource1, toNode);
            }
            this._Resources[resource] = (object)toNode;
        }

        public void Enqueue(Action action)
        {
            EngineNode toNode = new EngineNode(action);
            this._Graph.AddNode((Node)toNode);
            foreach (object resource in action.Resources)
                this.AddResourceEdge(resource, (Node)toNode);
            action.Context = this._Context;
            if (this._Context != null)
                this._Context.ActionEnqueued();

            Application.Current.Dispatcher.BeginInvoke((Delegate)new Sagian.QueueEngine.QueueEngine.SimpleCallback(this.Launch));
            //this._Window.BeginInvoke();
        }

        public bool Paused
        {
            get => this._Paused;
            set
            {
                if (value == this._Paused)
                    return;
                this._Paused = value;
                this.Launch();
            }
        }

        public void Pause() => this.Paused = true;

        public void Resume() => this.Paused = false;

        public void Reset() => this.Reset((EngineNode)null, (Exception)null);

        private void Reset(EngineNode causeNode, Exception cause)
        {
            foreach (EngineNode engineNode in (CollectionBase)this._Graph.Frontier)
            {
                if (engineNode.State != EngineNodeState.Ready)
                {
                    if (engineNode.Action.Context != null)
                    {
                        if (engineNode == causeNode)
                            engineNode.Action.Context.ActionAborted(cause);
                        else
                            engineNode.Action.Context.ActionAborted((Exception)null);
                    }
                    this._Executive.AbortAction(engineNode.Action);
                }
            }
            //this._Window.Reset();
            this._Resources = new Hashtable();
            this._Graph = new Graph();
            this._RunningActionTable = new Hashtable();
            this._Context = (Context)null;
        }

        public void PushContext(INotifyContext client)
        {
            Context context = new Context(client);
            context.Parent = this._Context;
            this._Context = context;
            context.Open();
        }

        public void PopContext()
        {
            Context context = this._Context;
            this._Context = this._Context.Parent;
            context.Close();
        }

        internal void Retry(EngineNode node, Exception cause)
        {
            if (node.Action.Context != null)
                node.Action.Context.ActionRetry(cause);
            node.State = EngineNodeState.Ready;

            Application.Current.Dispatcher.BeginInvoke((Delegate)new Sagian.QueueEngine.QueueEngine.SimpleCallback(this.Launch));
            //this._Window.BeginInvoke((Delegate) new Sagian.QueueEngine.QueueEngine.SimpleCallback(this.Launch));
        }

        internal void Ignore(EngineNode node, Exception cause)
        {
            if (node.Action.Context != null)
                node.Action.Context.ActionIgnored(cause);
            Action action = node.Action;
            this._RunningActionTable[(object)node] = (object)action;
            action.ActionCallback.ActionSucceeded(action);
        }

        internal void Abort(EngineNode node, Exception cause) => this.Reset(node, cause);

        private void Launch()
        {
            if (this._Paused)
                return;
            foreach (EngineNode key in (CollectionBase)this._Graph.Frontier)
            {
                if (key.State == EngineNodeState.Ready)
                {
                    Action action = key.Action;
                    if (action.Context != null)
                        action.Context.ActionLaunching();
                    action.Start = DateTime.Now;
                    key.State = EngineNodeState.Running;
                    this._RunningActionTable[(object)key] = (object)action;
                    action.ActionCallback = this._ActionCallback;
                    this._Executive.LaunchAction(action);
                }
            }
        }

        void IExecutive.LaunchAction(Action action)
        {
            try
            {
                action.Go();
            }
            catch (Exception ex)
            {
                action.Failed(ex);
            }
        }

        void IExecutive.AbortAction(Action action) => action.Abort();

        void IActionCallback.ActionSucceeded(Action action)
        {
            EngineNode node = (EngineNode)action.Node;
            if (!this._RunningActionTable.Contains((object)node))
                return;
            this._RunningActionTable.Remove((object)node);
            node.Remove();
            while (this._Resources.ContainsValue((object)node))
            {
                object key1 = (object)null;
                foreach (object key2 in (IEnumerable)this._Resources.Keys)
                {
                    if (this._Resources[key2] == node)
                    {
                        key1 = key2;
                        break;
                    }
                }
                this._Resources.Remove(key1);
            }
            Application.Current.Dispatcher.BeginInvoke((Delegate)new Sagian.QueueEngine.QueueEngine.SimpleCallback(this.Launch));
            //this._Window.BeginInvoke((Delegate) new Sagian.QueueEngine.QueueEngine.SimpleCallback(this.Launch));
            action.Finish = DateTime.Now;
            if (action.Context == null)
                return;
            action.Context.ActionSucceeded();
        }

        void IActionCallback.ActionFailed(Action action, Exception error)
        {
            EngineNode node = (EngineNode)action.Node;
            if (!this._RunningActionTable.Contains((object)node))
                return;
            this._RunningActionTable.Remove((object)node);
            node.State = EngineNodeState.Error;
            IError error1 = (IError)new ErrorWrap(this, node, error);
            if (action.Context != null)
                action.Context.ActionFailed(error1);
            if (error1.Handled)
                return;


            Application.Current.Dispatcher.BeginInvoke((Delegate)new Sagian.QueueEngine.QueueEngine.ErrorCallback(this.DoRuntimeError), (object)error1);

            //this._Window.BeginInvoke((Delegate) new Sagian.QueueEngine.QueueEngine.ErrorCallback(this.DoRuntimeError), (object) error1);
        }

        public event RuntimeErrorEventHandler RuntimeError;

        protected virtual void OnRuntimeError(RuntimeErrorEventArgs e)
        {
            if (this.RuntimeError == null)
                return;
            this.RuntimeError((object)this, e);
        }

        protected internal void DoRuntimeError(IError error) => this.OnRuntimeError(new RuntimeErrorEventArgs(error));

        public Image RenderDot()
        {
            StringBuilder stringBuilder = new StringBuilder();
            int num1 = 0;
            foreach (Node node in (CollectionBase)this._Graph.Nodes)
            {
                ++num1;
                node.Name = string.Format("Node{0}", (object)num1);
            }
            NodeList frontier = this._Graph.Frontier;
            stringBuilder.Append("digraph QueueEngineObject {\n");
            stringBuilder.Append("  rankdir=LR;\n");
            stringBuilder.Append("  node [fontname=Verdana, fontsize=10, style=filled, shape=box];\n");
            stringBuilder.Append("  edge [fontname=Verdana, fontsize=10];\n");
            stringBuilder.Append("  subgraph cluster0 {\n");
            foreach (object key in (IEnumerable)this._Resources.Keys)
                stringBuilder.AppendFormat("  \"Resource_{0}\" [color=yellow];\n", (object)key.ToString());
            stringBuilder.Append("  }\n");
            foreach (EngineNode node in (CollectionBase)this._Graph.Nodes)
            {
                string str = "lightgrey";
                if (this._Graph.First == node)
                    str = "purple";
                else if (this._Graph.Last == node)
                    str = "crimson";
                else if (node.State == EngineNodeState.Running)
                    str = "green";
                else if (node.State == EngineNodeState.Error)
                    str = "red";
                else if (frontier.Contains((Node)node))
                    str = "blue";
                int num2 = 0;
                for (Context context = node.Action.Context; context != null; context = context.Parent)
                    ++num2;
                stringBuilder.AppendFormat("  {0} [label=\"{1}\\nContext Depth: {2}\", color={3}];\n", (object)node.Name, (object)node.Action.Description, (object)num2, (object)str);
                foreach (Edge outEdge in (CollectionBase)node.OutEdges)
                    stringBuilder.AppendFormat("  {0} -> {1};\n", (object)outEdge.From.Name, (object)outEdge.To.Name);
                if (frontier.Contains((Node)node))
                {
                    foreach (object resource in node.Action.Resources)
                        stringBuilder.AppendFormat("  \"Resource_{0}\" -> {1};\n", (object)resource.ToString(), (object)node.Name);
                }
            }
            stringBuilder.Append("}\n");
            return DotGraph.Render(stringBuilder.ToString());
        }

        private delegate void SimpleCallback();

        private delegate void ErrorCallback(IError error);
    }
}
