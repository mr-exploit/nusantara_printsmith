using System;
using System.Collections.Generic;

namespace labelPrinting
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    public class CommandManager
    {
        private Stack<ICommand> undoStack = new Stack<ICommand>();
        private Stack<ICommand> redoStack = new Stack<ICommand>();
        private int maxHistorySize = 50;

        public bool CanUndo => undoStack.Count > 0;
        public bool CanRedo => redoStack.Count > 0;

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            undoStack.Push(command);
            redoStack.Clear();

            // Limit history size
            if (undoStack.Count > maxHistorySize)
            {
                var temp = new Stack<ICommand>();
                for (int i = 0; i < maxHistorySize; i++)
                {
                    temp.Push(undoStack.Pop());
                }
                undoStack.Clear();
                while (temp.Count > 0)
                {
                    undoStack.Push(temp.Pop());
                }
            }
        }

        public void Undo()
        {
            if (CanUndo)
            {
                var command = undoStack.Pop();
                command.Undo();
                redoStack.Push(command);
            }
        }

        public void Redo()
        {
            if (CanRedo)
            {
                var command = redoStack.Pop();
                command.Execute();
                undoStack.Push(command);
            }
        }

        public void Clear()
        {
            undoStack.Clear();
            redoStack.Clear();
        }
    }

    // Add Element Command
    public class AddElementCommand : ICommand
    {
        private List<LabelElement> elements;
        private LabelElement element;

        public AddElementCommand(List<LabelElement> elements, LabelElement element)
        {
            this.elements = elements;
            this.element = element;
        }

        public void Execute()
        {
            elements.Add(element);
        }

        public void Undo()
        {
            elements.Remove(element);
        }
    }

    // Remove Element Command
    public class RemoveElementCommand : ICommand
    {
        private List<LabelElement> elements;
        private LabelElement element;
        private int index;

        public RemoveElementCommand(List<LabelElement> elements, LabelElement element)
        {
            this.elements = elements;
            this.element = element;
            this.index = elements.IndexOf(element);
        }

        public void Execute()
        {
            elements.Remove(element);
        }

        public void Undo()
        {
            if (index >= 0 && index <= elements.Count)
            {
                elements.Insert(index, element);
            }
        }
    }

    // Move Element Command
    public class MoveElementCommand : ICommand
    {
        private LabelElement element;
        private int oldX, oldY;
        private int newX, newY;

        public MoveElementCommand(LabelElement element, int oldX, int oldY, int newX, int newY)
        {
            this.element = element;
            this.oldX = oldX;
            this.oldY = oldY;
            this.newX = newX;
            this.newY = newY;
        }

        public void Execute()
        {
            element.X = newX;
            element.Y = newY;
        }

        public void Undo()
        {
            element.X = oldX;
            element.Y = oldY;
        }
    }

    // Resize Element Command
    public class ResizeElementCommand : ICommand
    {
        private LabelElement element;
        private int oldX, oldY, oldWidth, oldHeight;
        private int newX, newY, newWidth, newHeight;

        public ResizeElementCommand(LabelElement element,
            int oldX, int oldY, int oldWidth, int oldHeight,
            int newX, int newY, int newWidth, int newHeight)
        {
            this.element = element;
            this.oldX = oldX;
            this.oldY = oldY;
            this.oldWidth = oldWidth;
            this.oldHeight = oldHeight;
            this.newX = newX;
            this.newY = newY;
            this.newWidth = newWidth;
            this.newHeight = newHeight;
        }

        public void Execute()
        {
            element.X = newX;
            element.Y = newY;
            element.Width = newWidth;
            element.Height = newHeight;
        }

        public void Undo()
        {
            element.X = oldX;
            element.Y = oldY;
            element.Width = oldWidth;
            element.Height = oldHeight;
        }
    }

    // Modify Property Command
    public class ModifyPropertyCommand : ICommand
    {
        private object target;
        private string propertyName;
        private object oldValue;
        private object newValue;

        public ModifyPropertyCommand(object target, string propertyName, object oldValue, object newValue)
        {
            this.target = target;
            this.propertyName = propertyName;
            this.oldValue = oldValue;
            this.newValue = newValue;
        }

        public void Execute()
        {
            SetPropertyValue(newValue);
        }

        public void Undo()
        {
            SetPropertyValue(oldValue);
        }

        private void SetPropertyValue(object value)
        {
            var property = target.GetType().GetProperty(propertyName);
            if (property != null && property.CanWrite)
            {
                property.SetValue(target, value);
            }
        }
    }

    // Group Elements Command
    public class GroupElementsCommand : ICommand
    {
        private readonly List<LabelElement> targetElements;
        private readonly Guid newGroupId;
        private readonly Dictionary<LabelElement, Guid?> oldGroupIds;

        public GroupElementsCommand(List<LabelElement> selected)
        {
            targetElements = selected ?? new List<LabelElement>();
            newGroupId = Guid.NewGuid();
            oldGroupIds = new Dictionary<LabelElement, Guid?>();
            foreach (var el in targetElements) oldGroupIds[el] = el.GroupId;
        }

        public void Execute()
        {
            foreach (var el in targetElements) el.GroupId = newGroupId;
        }

        public void Undo()
        {
            foreach (var kv in oldGroupIds) kv.Key.GroupId = kv.Value;
        }
    }

    // Ungroup Elements Command
    public class UngroupElementsCommand : ICommand
    {
        private readonly List<LabelElement> targetElements;
        private readonly Dictionary<LabelElement, Guid?> oldGroupIds;

        public UngroupElementsCommand(List<LabelElement> selected)
        {
            targetElements = selected ?? new List<LabelElement>();
            oldGroupIds = new Dictionary<LabelElement, Guid?>();
            foreach (var el in targetElements) oldGroupIds[el] = el.GroupId;
        }

        public void Execute()
        {
            foreach (var el in targetElements) el.GroupId = null;
        }

        public void Undo()
        {
            foreach (var kv in oldGroupIds) kv.Key.GroupId = kv.Value;
        }
    }

    // Rotate Elements Command
    public class RotateElementsCommand : ICommand
    {
        private readonly List<LabelElement> elements;
        private readonly float deltaAngle;
        private readonly Dictionary<LabelElement, float> oldAngles;

        public RotateElementsCommand(List<LabelElement> elements, float deltaAngle)
        {
            this.elements = elements ?? new List<LabelElement>();
            this.deltaAngle = deltaAngle;
            oldAngles = new Dictionary<LabelElement, float>();

            foreach (var el in this.elements)
                oldAngles[el] = el.RotationAngle;
        }

        public void Execute()
        {
            foreach (var el in elements)
                el.RotationAngle = Normalize(el.RotationAngle + deltaAngle);
        }

        public void Undo()
        {
            foreach (var kv in oldAngles)
                kv.Key.RotationAngle = kv.Value;
        }

        private float Normalize(float angle)
        {
            angle %= 360f;
            if (angle < 0) angle += 360f;
            return angle;
        }
    }

    // Reorder Elements Command
    public class ReorderElementsCommand : ICommand
    {
        private readonly List<LabelElement> elements;
        private readonly List<LabelElement> oldOrder;
        private readonly List<LabelElement> newOrder;

        public ReorderElementsCommand(List<LabelElement> elements, List<LabelElement> newOrder)
        {
            this.elements = elements;
            this.oldOrder = new List<LabelElement>(elements);
            this.newOrder = newOrder ?? new List<LabelElement>();
        }

        public void Execute()
        {
            elements.Clear();
            elements.AddRange(newOrder);
        }

        public void Undo()
        {
            elements.Clear();
            elements.AddRange(oldOrder);
        }
    }
}