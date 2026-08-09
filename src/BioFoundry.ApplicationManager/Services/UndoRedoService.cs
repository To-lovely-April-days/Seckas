using BioFoundry.ApplicationManager.Managers;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BioFoundry.ApplicationManager.Services
{
    [Export]
    public class UndoRedoService : BindableBase, IPartImportsSatisfiedNotification
    {
        [Import]
        private ProgramManager ProgramManager;
        private ConcurrentStack<Operation> UndoStack; 
        private ConcurrentStack<Operation> RedoStack; 
        private GroupOperation GroupOperation;

        private bool GroupAction; 
        private object ContextPrivate;

        public XRelayCommand UndoCommand { get; private set; }

        public XRelayCommand RedoCommand { get; private set; }

        public object Context
        {
            get
            {
                return ContextPrivate;
            }
            set
            {
                if (ContextPrivate != value)
                {
                    ContextPrivate = value;
                    UpdateCommands();
                }
            }
        }

        private bool IsRunning
        {
            get
            {
                if (ProgramManager != null && ProgramManager.CurrentProgram != null)
                {
                    return ProgramManager.CurrentProgram.IsRunning;
                }

                return false;
            }
        }

        public UndoRedoService()
        {
            UndoStack = new ConcurrentStack<Operation>();
            RedoStack = new ConcurrentStack<Operation>();
            UndoCommand = new XRelayCommand(delegate
            {
                Undo();
            }, () => !UndoStack.IsEmpty && !IsRunning);
            RedoCommand = new XRelayCommand(delegate
            {
                Redo();
            }, () => !RedoStack.IsEmpty && !IsRunning);
        }

        public void BeginGroupAction()
        {
            if (GroupOperation == null)
            {
                GroupOperation = new GroupOperation();
            }

            GroupAction = true;
        }

        public void EndGroupAction()
        {
            GroupAction = false;
            Add(GroupOperation);
            GroupOperation = new GroupOperation();
        }

        public void Add(Operation operation)
        {
            
            return; //todo:2022-11-15
            if (GroupAction)
            {
                GroupOperation.Add(operation);
                return;
            }

            UndoStack.Push(operation);
            RedoStack.Clear();
            UpdateCommands();
        }

        private void UpdateCommands()
        {
            UndoCommand.RaiseCanExecuteChanged();// .OnCanExecuteChanged();
            RedoCommand.RaiseCanExecuteChanged();//.OnCanExecuteChanged();
            CommandManager.InvalidateRequerySuggested();
        }

        public void Undo()
        {
            if (UndoStack.TryPop(out var result))
            {
                result.Undo();
                result.Time = DateTime.Now;
                RedoStack.Push(result);
            }

            UpdateCommands();
        }

        public void Redo()
        {
            if (RedoStack.TryPop(out var result))
            {
                result.Do();
                result.Time = DateTime.Now;
                UndoStack.Push(result);
            }

            UpdateCommands();
        }

        public void Clear()
        {
            UndoStack.Clear();
            RedoStack.Clear();
        }

        public void OnImportsSatisfied()
        {
        }
    }
}
