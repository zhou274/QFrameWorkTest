using System;

namespace QFramework.Main
{
    public struct LoginSuccessEvent
    {
        public LoginResult Result;
    }

    public struct LoginFailEvent
    {
        public string Error;
    }
    [Serializable]
    public class LoginResult
    {
        public string playerId;
        public string name;
    }

    [Serializable]
    public class ErrorResult
    {
        public string error;
    }
}
