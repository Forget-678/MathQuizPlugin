using System;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using Exiled.CustomItems.API.Features;
using UnityEngine;
using MEC;
using Exiled.API.Enums;
using Exiled.API.Features;
using System.Collections.Generic;

namespace MathQuizPlugin
{

       public class Plugin : Plugin<Config>
    {
        public override string Name => "MathQuizPlugin";
        public override string Author => "UNIC";
        public static Plugin Instance { get; private set; }
        public List<TowerDisplay> ActiveDisplays { get; } = new List<TowerDisplay>();
        

        public override void OnEnabled()
        {        
            Instance = this;    
            Log.Warn("MathQuizPlugin включен!");
        }

        public override void OnDisabled()
        {
            Instance = null;
           Log.Warn("MathQuizPlugin выключен!");
        }
    }
}