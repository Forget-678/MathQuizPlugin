using System.ComponentModel;
using UnityEngine;
using Color = UnityEngine.Color;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using System.ComponentModel;

namespace MathQuizPlugin  
{
    public class Config : IConfig
    {
        [Description("Включён ли плагин")]
        public bool IsEnabled { get; set; } = true;

        [Description("Включён ли режим отладки")]
        public bool Debug { get; set; } = false;

         [Description("Урон за неправильный ответ")]
        public float WrongAnswerDamage { get; set; } = 15f;

        public string DisplayOffset { get; set; } = "0 -1 0";

        [Description("Время на ответ в секундах")]
        public float AnswerTime { get; set; } = 15f;

        [Description("Пауза между вопросами в секундах")]
        public float PauseBetweenQuestions { get; set; } = 2f;

        [Description("Максимальное число для сложения")]
        public int MaxAdditionNumber { get; set; } = 50;

        [Description("Максимальное число для умножения")]
        public int MaxMultiplicationNumber { get; set; } = 12;

        [Description("Возвращать ли в спектаторы после остановки квиза")]
        public bool ReturnToSpectator { get; set; } = true;

        [Description("Разрешить ли использование команд для игроков в Tutorial")]
        public bool AllowTutorial { get; set; } = true;
     }
}