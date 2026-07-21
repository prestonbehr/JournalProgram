using System;

class PromptGenerator
{
    public string GetPrompt()
    {
        Random random = new Random();

        int number = random.Next(5);

        if (number == 0)
        {
            return "What was the best part of your day?";
        }

        if (number == 1)
        {
            return "What did you learn today?";
        }

        if (number == 2)
        {
            return "What was something difficult today?";
        }

        if (number == 3)
        {
            return "What are you grateful for?";
        }

        return "What is something you want to improve?";
    }
}