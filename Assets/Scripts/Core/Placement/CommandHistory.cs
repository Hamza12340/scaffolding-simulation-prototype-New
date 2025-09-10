using System.Collections.Generic;
using UnityEngine;
namespace ScaffoldSim.Core.Placement
{
    public class CommandHistory
    {
        public interface ICommand { void Do(); void Undo(); }
        readonly Stack<ICommand> _undo = new();
        readonly Stack<ICommand> _redo = new();
        public void Execute(ICommand cmd)
        {
            cmd.Do();
            _undo.Push(cmd);
            _redo.Clear();
        }
        public void Undo()
        {
            if (_undo.Count == 0) return;
            var c = _undo.Pop();
            c.Undo();
            _redo.Push(c);
        }
        public void Redo()
        {
            if (_redo.Count == 0) return;
            var c = _redo.Pop();
            c.Do();
            _undo.Push(c);
        }
    }
}