using QFramework;

namespace QFramework.Main
{

    public interface ILoginModel : IModel
    {
        LoginResult CurrentPlayer { get; set; }
    }

    public class LoginModel : AbstractModel, ILoginModel
    {
        public LoginResult CurrentPlayer { get; set; }

        protected override void OnInit() { }
    }
}
