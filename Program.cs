using Pomodoro.Core;
using Pomodoro.Infra;

class Program
{
    static async Task Main(string[] args)
    {
        var relogio = new Relogio();
        var pomodoro = new PomodoroTimer(relogio);

        await pomodoro.IniciarAsync();
    }
}