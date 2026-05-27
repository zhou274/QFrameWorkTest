using QFramework;
using System.Threading.Tasks;
using QFramework.Utility;

namespace QFramework.Main
{
    public interface INetworkSystem : ISystem
    {
        string Token { get; set; }

        // Auth
        Task<NetworkResponse<LoginResult>> Login(string username, string password);
        Task<NetworkResponse<LoginResult>> Register(string username, string password);
    }

    public class NetworkSystem : AbstractSystem, INetworkSystem
    {
        private const string BaseUrl = "http://localhost:5057";

        public string Token { get; set; }

        protected override void OnInit()
        {
            
        }

        /// <summary>
        /// 登录请求
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public Task<NetworkResponse<LoginResult>> Login(string username, string password)
            => this.GetUtility<INetworkUtility>().PostAsync<LoginResult>(BaseUrl + "/api/auth/login",
                new { username, password }, Token);

        /// <summary>
        /// 注册请求
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public Task<NetworkResponse<LoginResult>> Register(string username, string password)
            => this.GetUtility<INetworkUtility>().PostAsync<LoginResult>(BaseUrl + "/api/auth/register",
                new { username, password, name = username }, Token);
    }
}
