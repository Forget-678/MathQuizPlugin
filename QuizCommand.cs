using CommandSystem;
using Exiled.API.Features;
using Exiled.API.Enums;
using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;
using PlayerRoles;

namespace MathQuizPlugin.Commands
{
    [CommandHandler(typeof(ClientCommandHandler))]
    public class QuizCommand : ICommand
    {
        public string Command => "quiz";
        public string[] Aliases => new string[] { "qz" };
        public string Description => "Математический квиз";

        private static Dictionary<Player, QuizSession> ActiveSessions = new Dictionary<Player, QuizSession>();

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            var player = Player.Get(sender);
            if (player == null)
            {
                response = "Ошибка";
                return false;
            }

          
            if (player.Role.Type != RoleTypeId.Spectator && 
                player.Role.Type != RoleTypeId.Overwatch && 
                player.Role.Type != RoleTypeId.Tutorial)
            {
                response = "Команда только для зрителей и обучения!";
                return false;
            }

            if (arguments.Count == 0)
            {
                response = "Используй: .quiz start | stop | answer <число>";
                return false;
            }

            string cmd = arguments.At(0).ToLower();

            switch (cmd)
            {
                case "start":
                    return StartQuiz(player, out response);
                case "stop":
                    return StopQuiz(player, out response);
                case "answer":
                case "ans":
                    if (arguments.Count < 2)
                    {
                        response = "Введи число! Пример: .quiz answer 42";
                        return false;
                    }
                    if (float.TryParse(arguments.At(1), out float answer))
                    {
                        return AnswerQuiz(player, answer, out response);
                    }
                    response = "Это не число!";
                    return false;
                default:
                    response = "Неизвестная команда. Используй: start, stop, answer";
                    return false;
            }
        }

        private bool StartQuiz(Player player, out string response)
        {
            if (ActiveSessions.ContainsKey(player))
            {
                response = "Ты уже в квизе! Используй .quiz stop";
                return false;
            }

            
            RoleTypeId originalRole = player.Role.Type;
            
            
            if (player.Role.Type == RoleTypeId.Spectator || player.Role.Type == RoleTypeId.Overwatch)
            {
                player.Role.Set(RoleTypeId.Tutorial, SpawnReason.ForceClass);
            }
            
            
            Timing.CallDelayed((player.Role.Type == RoleTypeId.Tutorial) ? 0f : 0.5f, () => {
                
                string[] offset = Plugin.Instance.Config.DisplayOffset.Split(' ');
                Vector3 displayOffset = new Vector3(
                    float.Parse(offset[0]),
                    float.Parse(offset[1]),
                    float.Parse(offset[2])
                );

                
                var session = new QuizSession(
                    player, 
                    displayOffset,
                    Plugin.Instance.Config.AnswerTime,
                    Plugin.Instance.Config.PauseBetweenQuestions
                );
                
                ActiveSessions.Add(player, session);
                session.Start();
            });

            response = "Квиз начат!";
            return true;
        }

        private bool StopQuiz(Player player, out string response)
        {
            if (!ActiveSessions.ContainsKey(player))
            {
                response = "Ты не в квизе!";
                return false;
            }

            ActiveSessions[player].Stop();
            ActiveSessions.Remove(player);
            
            
            if (Plugin.Instance.Config.ReturnToSpectator)
            {
                player.Role.Set(RoleTypeId.Spectator);
                response = "Квиз остановлен. Возвращаю в спектаторы.";
            }
            else
            {
                response = "Квиз остановлен.";
            }
            
            return true;
        }

        private bool AnswerQuiz(Player player, float answer, out string response)
        {
            if (!ActiveSessions.ContainsKey(player))
            {
                response = "Сначала начни квиз! .quiz start";
                return false;
            }

            bool correct = ActiveSessions[player].CheckAnswer(answer);
            
            if (correct)
                response = "✅ Правильно!";
            else
                response = $"❌ Неправильно! Урон {Plugin.Instance.Config.WrongAnswerDamage} HP";

            return true;
        }

        private class QuizSession
        {
            private Player player;
            private TowerDisplay display;
            private float currentAnswer;
            private string currentQuestion;
            private bool isActive = true;
            private CoroutineHandle gameLoop;
            private float answerTime;
            private float pauseTime;

            public QuizSession(Player p, Vector3 displayOffset, float answerTime, float pauseTime)
            {
                player = p;
                this.answerTime = answerTime;
                this.pauseTime = pauseTime;
                
                Vector3 displayPos = player.Position + displayOffset;
                display = new TowerDisplay(displayPos);
                Plugin.Instance.ActiveDisplays.Add(display);
                                            
            }

            public void Start()
            {
                gameLoop = Timing.RunCoroutine(GameLoop());
            }

            public void Stop()
            {
                isActive = false;
                Timing.KillCoroutines(gameLoop);
                
                if (display != null)
                {
                    Plugin.Instance.ActiveDisplays.Remove(display);
                    display.Destroy();
                    display = null;
                }
            }

            private IEnumerator<float> GameLoop()
            {
              
                yield return Timing.WaitForSeconds(3f);
                
                while (isActive)
                {
                  
                    GenerateQuestion();
                    
                 
                    display.ShowQuestion(currentQuestion, currentAnswer);
                    
                    
                    float timer = 0;
                    
                    while (timer < answerTime && isActive)
                    {
                        timer += 0.1f;
                        yield return Timing.WaitForSeconds(15f);
                    }
                    
                    
                    if (isActive)
                    {
                        display.ShowTimeout();
                    }
                    
                
                    yield return Timing.WaitForSeconds(pauseTime);
                }
            }

            private void GenerateQuestion()
            {
                System.Random rand = new System.Random();
                int type = rand.Next(0, 4);
                int maxAdd = Plugin.Instance.Config.MaxAdditionNumber;
                int maxMult = Plugin.Instance.Config.MaxMultiplicationNumber;

                switch (type)
                {
                    case 0: // Сложение
                        int a = rand.Next(1, maxAdd + 1);
                        int b = rand.Next(1, maxAdd + 1);
                        currentAnswer = a + b;
                        currentQuestion = $"{a}+{b}=";
                        break;
                        
                    case 1: // Вычитание
                        int c = rand.Next(10, maxAdd * 2 + 1);
                        int d = rand.Next(1, c);
                        currentAnswer = c - d;
                        currentQuestion = $"{c}-{d}=";
                        break;
                        
                    case 2: // Умножение
                        int e = rand.Next(2, maxMult + 1);
                        int f = rand.Next(2, maxMult + 1);
                        currentAnswer = e * f;
                        currentQuestion = $"{e}×{f}=";
                        break;
                        
                    case 3: // Деление
                        int g = rand.Next(2, maxMult + 1);
                        int h = rand.Next(2, maxMult + 1);
                        currentAnswer = g;
                        currentQuestion = $"{g * h}÷{h}=";
                        break;
                }
            }

            public bool CheckAnswer(float answer)
            {
                if (Math.Abs(answer - currentAnswer) < 0.01f)
                {
                    display.ShowCorrect();
                    player.ShowHint("<color=green>✅ Верно!</color>", 2f);
                    return true;
                }
                else
                {
                    display.ShowWrong(currentAnswer);
                    player.Hurt(Plugin.Instance.Config.WrongAnswerDamage);
                    player.ShowHint($"<color=red>❌ Неверно! Правильно: {currentAnswer}</color>", 2f);
                    return false;
                }
            }
        }
    }
}