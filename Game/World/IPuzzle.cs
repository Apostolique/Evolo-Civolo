namespace GameProject {
    /// <summary>The rules of a level, with everything about it in one value.</summary>
    public interface IPuzzle<TSelf, TMove> where TSelf : IPuzzle<TSelf, TMove> {
        /// <summary>Every move there could ever be. Most of them won't work most of the time.</summary>
        static abstract TMove[] Moves { get; }
        bool Won { get; }
        /// <summary>A number that no other state has.</summary>
        ulong Key();
        /// <summary>Does the move, or returns false when it can't be done.</summary>
        bool TryDo(TMove move, out TSelf next);
    }
}
