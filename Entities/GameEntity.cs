// ============================================================================
// GameEntity.cs - Abstract base class for all game objects
// Demonstrates: Abstraction, Encapsulation, Method Overriding, Classes & Objects
// ============================================================================

using TicTacToe.Interfaces;

namespace TicTacToe.Entities
{
    /// <summary>
    /// Abstract base class for all game entities.
    /// Provides common properties and enforces a contract for derived classes.
    /// </summary>
    public abstract class GameEntity : IResettable
    {
        // ---- Private fields (Encapsulation) ----
        private static int _nextId = 1;
        private readonly int _id;
        private string _name;
        private DateTime _createdAt;

        // ---- Constructor ----
        /// <summary>
        /// Initializes a new GameEntity with the specified name.
        /// </summary>
        /// <param name="name">The display name of the entity.</param>
        protected GameEntity(string name)
        {
            _id = _nextId++;
            _name = name ?? throw new ArgumentNullException(nameof(name));
            _createdAt = DateTime.Now;
        }

        // ---- Properties (Encapsulation) ----

        /// <summary>
        /// Gets the unique identifier for this entity.
        /// </summary>
        public int Id => _id;

        /// <summary>
        /// Gets or sets the display name of the entity.
        /// </summary>
        public string Name
        {
            get => _name;
            set => _name = !string.IsNullOrWhiteSpace(value)
                ? value
                : throw new ArgumentException("Name cannot be empty.");
        }

        /// <summary>
        /// Gets the creation timestamp of this entity.
        /// </summary>
        public DateTime CreatedAt => _createdAt;

        // ---- Abstract members (Abstraction) ----

        /// <summary>
        /// Gets a description of this entity. Must be implemented by derived classes.
        /// </summary>
        public abstract string Description { get; }

        /// <summary>
        /// Whether the entity is in its default (initial) state.
        /// </summary>
        public abstract bool IsDefault { get; }

        // ---- IResettable implementation ----

        /// <summary>
        /// Resets the entity to its initial state. Must be overridden by derived classes.
        /// </summary>
        public abstract void Reset();

        // ---- Method Overriding ----

        /// <summary>
        /// Returns a string representation of this entity.
        /// </summary>
        public override string ToString()
        {
            return $"[{GetType().Name}] {Name} (ID: {Id})";
        }

        /// <summary>
        /// Determines equality based on entity ID.
        /// </summary>
        public override bool Equals(object? obj)
        {
            if (obj is GameEntity other)
                return _id == other._id;
            return false;
        }

        /// <summary>
        /// Returns hash code based on entity ID.
        /// </summary>
        public override int GetHashCode()
        {
            return _id.GetHashCode();
        }
    }
}
