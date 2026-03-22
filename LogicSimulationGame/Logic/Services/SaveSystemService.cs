using System;
using LogicSimulationGame.Enums;
using LogicSimulationGame.Models;

namespace LogicSimulationGame.Logic.Services;

public class SaveSystemService
{

        public string SaveGame(Game game)
        {
            if (game.State != GameState.Running)
                throw new InvalidOperationException("Не можна зберегти: гра не завантажена");

            game.SetSaveCreated();
            return "Процес гри збережено";
        }

        public string LoadGame(Game game)
        {
            if (game.State != GameState.Running)
                throw new InvalidOperationException("Не вдається завантажити: гра не працює");

            if (!game.IsSaveFile)
                throw new InvalidOperationException("Файл збереження не знайдено");

            return "Процес гри завантажено";
        }
    }

