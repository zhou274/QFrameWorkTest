using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using Codely.Newtonsoft.Json;
using QFramework.Main;
using UnityEngine;

namespace QFramework.System
{
    public interface ILoginSystem : ISystem
    {
        public void Register(string user, string pass);
        public void Login(string user, string pass);
    }
    public class LoginSystem : AbstractSystem,ILoginSystem
    {
        protected override void OnInit()
        {
            
        }

        public async void Register(string user, string pass)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                this.SendEvent<LoginFailEvent>(new LoginFailEvent() { Error = "账号或密码为空"});
                return;
            }

            try
            {
                using var http = new HttpClient() { Timeout = TimeSpan.FromSeconds(10) };
                var body = JsonConvert.SerializeObject(new { username = user, password = pass });
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await http.PostAsync("http://localhost:5057/api/auth/register", content);
                var json = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<LoginResult>(json);
                    var model = this.GetModel<ILoginModel>();
                    model.CurrentPlayer = result;
                    this.SendEvent<LoginSuccessEvent>(new LoginSuccessEvent{Result = result});
                    Debug.Log($"注册成功 user={user},playerId={result.playerId}");
                }
                else
                {
                    var err = JsonConvert.DeserializeObject<ErrorResult>(json);
                    this.SendEvent<LoginFailEvent>(new LoginFailEvent(){Error = err.error});
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"注册异常: {e.Message}");
                this.SendEvent<LoginFailEvent>(new LoginFailEvent(){Error = e.Message});
            }
        }

        public async void Login(string user, string pass)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                this.SendEvent<LoginFailEvent>(new LoginFailEvent() { Error = "账号或密码为空"});
                return;
            }

            try
            {
                //新建网络请求
                using var http = new HttpClient() { Timeout = TimeSpan.FromSeconds(10) };
                //将数据转换为二进制格式
                var body = JsonConvert.SerializeObject(new { username = user, password = pass });
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                //向服务端发送请求，等待回传
                var response = await http.PostAsync("http://localhost:5057/api/auth/login", content);
                var json = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<LoginResult>(json);
                    var model = this.GetModel<ILoginModel>();
                    model.CurrentPlayer = result;
                    this.SendEvent<LoginSuccessEvent>(new LoginSuccessEvent{Result = result});
                    Debug.Log($"登录成功 user={user},playerId={result.playerId}");
                }
                else
                {
                    var err = JsonConvert.DeserializeObject<ErrorResult>(json);
                    this.SendEvent<LoginFailEvent>(new LoginFailEvent(){Error = err.error});
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"登录异常: {e.Message}");
                this.SendEvent<LoginFailEvent>(new LoginFailEvent(){Error = e.Message});
            }
        }
    }
}

