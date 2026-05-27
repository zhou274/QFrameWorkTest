using System.IO;
using cfg;
using Luban;
using UnityEngine;

namespace QFramework.Model
{
    public interface IGameConfigModel : IModel
    {
        Tables Tables { get; }
    }
    
    public class GameConfigModel : AbstractModel, IGameConfigModel
    {
        public Tables Tables { get; private set; }

        protected override void OnInit()
        {
            string dataDir = Application.dataPath + "/GameRes/Gen/Data/Bin/";
            Tables = new Tables((fileName) =>
            {
                string path = dataDir + fileName + ".bytes";
                return new ByteBuf(File.ReadAllBytes(path));
            });
        }
    }
}

