namespace Unity.Netcode
{
    /// <summary>
    /// The permission types for reading a var
    /// </summary>
    public enum NetworkVariableReadPermission
    {
        /// <summary>
        /// Everyone can read
        /// </summary>
        Everyone,
        /// <summary>
        /// Only the owner and the server can read
        /// </summary>
        Owner,
        
        /// <summary>
        /// for test
        /// </summary>
        All,
    }

    /// <summary>
    ///  The permission types for writing a var
    /// </summary>
    public enum NetworkVariableWritePermission
    {
        /// <summary>
        /// Only the server can write
        /// </summary>
        Server,
        /// <summary>
        /// Only the owner can write
        /// </summary>
        Owner,
        
        /// <summary>
        /// for test
        /// </summary>
        Both,
        
        /// <summary>
        /// for test
        /// </summary>
        All,
        
    }
}
