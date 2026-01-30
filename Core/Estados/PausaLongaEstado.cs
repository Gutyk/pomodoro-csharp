namespace Pomodoro.Core.Estados;

public class PausaLongaEstado : IPomodoroEstado
{
    public string Nome => "Pausa Longa";
    public TimeSpan Duracao => TimeSpan.FromMinutes(15);

    public IPomodoroEstado ProximoEstado(int ciclosConcluidos)
    {
        return new FocoEstado();
    }
}
