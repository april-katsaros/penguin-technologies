namespace ITDesk;

using Newtonsoft.Json;

/// <summary>
/// Author: Tin Tran
/// Class that holds password information for a user, used for parsing to and from json
/// </summary>
public class Password {
    
    private string _userId;
    public string UserId => _userId;    
    private byte[] _hash;
    public byte[] Hash => _hash;
    private byte[] _salt;
    public byte[] Salt => _salt;

    public Password(string userId, byte[] hash, byte[] salt) {
        this._userId = userId;
        this._hash = hash;
        this._salt = salt;
    }
}