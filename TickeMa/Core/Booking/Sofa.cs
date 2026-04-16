using System.ComponentModel;
using TickeMa.Core.Contracts;
using TickeMa.Core.Extensions;
using TickeMa.Core.Schema;

namespace TickeMa.Core.Booking
{
    /// <summary>
    /// Sofa is bookable element.
    /// Can be created, marked as deleted and restored.
    /// Rich domain model.
    /// </summary>
    public class Sofa : BookableElement, IDeletable, IRestorable<Sofa>
    {
        private List<ChildDot> _childs = [];
        public IReadOnlyCollection<ChildDot> Childs => _childs;
        public SofaCategory Category
        {
            get; private set
            {
                if (value is SofaCategory.None) throw new InvalidEnumArgumentException("Category can't be none!");
                field = value;
            }
        }
        private Sofa() : base() { } 
        public Sofa(SofaCreateCommand cmd) : base(cmd)
        {
            if (cmd.Cords is null || cmd.Cords.Count is 0) throw new ArgumentException("Sofa must have at least one segment.");
            if (!cmd.Cords.CheckRelationsUsingBFS()) throw new ArgumentException("Sofa segments must be connected.");
            _childs.AddRange(cmd.Cords.Select(x => new ChildDot(new ChildDotCreateCommand(x, Id, HallId, Schema.ElementType.ChildDot))));
        }
        //Works.
        /// <summary>
        /// Mark object and slices as deleted.
        /// </summary>
        public void MarkAsDeleted()
        {
            foreach (var child in Childs)
            {
                child.MarkAsDeleted(this);
            }
            IsDeleted = true;
        }
        //Works.
        /// <summary>
        /// Restore the sofa and all slices.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public Sofa Restore()
        {
            foreach (var child in Childs)
            {
                child.Restore(this);
            }
            IsDeleted = false;
            return this;
        }
        public void SetRow(string row) => Row = row;
        public void SetNumber(string number) => Number = number;
        //It is also works.
        /// <summary>
        /// Implement BFS to find all connected slices.
        /// </summary>
        /// <param name="schema"></param>
        /// <param name="coordinates"></param>
        /// <returns></returns>
    }
}