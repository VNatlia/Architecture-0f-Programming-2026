using System;
using System.Collections.Generic;

namespace LogicSimulationGame.Models;

public class Player
{
    public string Nickname { get; private set; }
    public bool IsLoggedIn { get; private set; }
    private List<Game> _library = new List<Game>();

    public Player(string name)
    {
        Nickname = name;
    }

    public string LogIn(string password)
    {
        if (!string.IsNullOrEmpty(password))
        {
            IsLoggedIn = true;
            return $"{Nickname} ви увійшли в аккаунт";
        }
        return "Пароль відсутній";
    }

    public void LogOut()
    {
        IsLoggedIn = false;
    }

    public void AddGameToLibrary(Game game)
    {
        _library.Add(game);
    }

    public bool OwnsGame(Game game)
    {
        return _library.Contains(game);
    }
}
