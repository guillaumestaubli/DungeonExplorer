using GameLib.Entities;
using GameLib.Ressources.Textures;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLib.Files.SaveFiles
{
    internal class PlayerSave
    {
        public string Id { get; set; } = "#";
        public Dictionary<Entities.Action, string> Textures { get; set; } = [];

        internal PlayerSave()
        {

        }

        internal PlayerSave(Player player)
        {
            Id = player.ID.ToString();

            foreach (KeyValuePair<Entities.Action, PlayerTexture> keyVal in player.Textures)
            {
                Textures.Add(keyVal.Key, keyVal.Value.Name);
            }
        }
    }
}
