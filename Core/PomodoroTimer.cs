using Pomodoro.Core.Estados;
using Pomodoro.Infra;

namespace Pomodoro.Core;

public class PomodoroTimer
{
    private IPomodoroEstado _estadoAtual;
    private int _ciclosConcluidos;
    private readonly Relogio _relogio;

    public PomodoroTimer(Relogio relogio)
    {
        _relogio = relogio;
        _estadoAtual = new FocoEstado();
        _ciclosConcluidos = 0;
    }

    public async Task IniciarAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"🍅 Estado: {_estadoAtual.Nome}");
            Console.WriteLine($"⏳ Duração: {_estadoAtual.Duracao}");

            await _relogio.ContarAsync(
                _estadoAtual.Duracao,
                restante =>
                {
                    Console.WriteLine($"⏱️ Restante: {restante:mm\\:ss}");
                });

            AvancarEstado();
        }
    }

    private void AvancarEstado()
    {
        if (_estadoAtual is FocoEstado)
            _ciclosConcluidos++;

        _estadoAtual = _estadoAtual.ProximoEstado(_ciclosConcluidos);
    }
}
