using Exiled.API.Features;
using Exiled.API.Features.Toys;
using UnityEngine;
using System.Collections.Generic;
using MEC;

namespace MathQuizPlugin
{
    public class TowerDisplay
    {
        private List<Primitive> backgrounds = new List<Primitive>();
        private List<Text> textLines = new List<Text>();
        private Vector3 basePosition;
        private CoroutineHandle messageQueueCoroutine;
        private Queue<string[]> messageQueue = new Queue<string[]>();
        private bool isShowingMessage = false;

        public TowerDisplay(Vector3 position)
        {
            basePosition = position;
            
            
            for (int i = 0; i < 11; i++)
            {
                // ФОН 
                var bg = Primitive.Create(
                    PrimitiveType.Cube,
                    basePosition + new Vector3(0, 2f - i * 0.6f, 0.5f),  
                    Vector3.zero,
                    new Vector3(5f, 0.7f, 0.5f),  
                    true
                );
                bg.Color = new Color(0, 0, 0, 1f);  
                backgrounds.Add(bg);

                // ТЕКСТ 
                var text = Text.Create(
                    position: basePosition + new Vector3(0f, -0.5f - i * 0.4f, 0.2f),  
                    rotation: Quaternion.identity,
                    scale: Vector3.one,
                    text: "",
                    displaySize: new Vector2(400, 10), 
                    parent: null,
                    spawn: true
                );
                
                text.Scale = new Vector3(0.5f, 0.5f, 0.5f);
                textLines.Add(text);
            }
        }

        public void ShowMessage(string[] lines, float duration)
        {
          
            messageQueue.Enqueue(new KeyValuePair<string[], float>(lines, duration).Key);
            
           
            if (!isShowingMessage)
            {
                messageQueueCoroutine = Timing.RunCoroutine(ProcessMessageQueue());
            }
        }

        private IEnumerator<float> ProcessMessageQueue()
        {
            isShowingMessage = true;

            while (messageQueue.Count > 0)
            {
                
                string[] lines = messageQueue.Dequeue();
                
              
                for (int i = 0; i < textLines.Count; i++)
                {
                    if (i < lines.Length && !string.IsNullOrEmpty(lines[i]))
                        textLines[i].TextFormat = lines[i];
                    else
                        textLines[i].TextFormat = " ";
                }

                
                float displayTime = 15f;
                
                
                if (lines.Length > 4 && lines[4].Contains("="))
                {
                    displayTime = 15f;
                }

                yield return Timing.WaitForSeconds(displayTime);

               
                foreach (var text in textLines)
                    text.TextFormat = " ";
                    
               
                yield return Timing.WaitForSeconds(5f);
            }

            isShowingMessage = false;
        }

        public void ShowQuestion(string question, float answer)
        {
            string[] lines = new string[]
            {
                "  МАТЕМАТИЧЕСКИЙ  ",
                "      КВИЗ        ",
                $"{question,-16}",
                ".quiz answer <число>"
            };
            
            ShowMessage(lines, 15f);
        }

        public void ShowCorrect()
        {
            string[] lines = new string[]
            {
                "✅",
                "   ПРАВИЛЬНО!     "
  
            };
            ShowMessage(lines, 3f);
        }

        public void ShowWrong(float correctAnswer)
        {
            string[] lines = new string[]
            {
                "❌",
                "   НЕПРАВИЛЬНО!   ",
                $"Ответ: {correctAnswer,-8}"

            };
            ShowMessage(lines, 4f);
        }

        public void ShowTimeout()
        {
            string[] lines = new string[]
            {
                "⏰",
                "ВРЕМЯ ВЫШЛО!"
            };
            ShowMessage(lines, 3f);
        }

        public void Destroy()
        {
            foreach (var bg in backgrounds)
                bg.Destroy();
            foreach (var text in textLines)
                text.Destroy();
        }
    }
}