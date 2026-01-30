namespace Pomodoro.Core.Estados;

public class PausaCurtaEstado : IPomodoroEstado
{
    public string Nome => "Pausa Curta";
    public TimeSpan Duracao => TimeSpan.FromMinutes(5);

    public IPomodoroEstado ProximoEstado(int ciclosConcluidos)
    {
        return new FocoEstado();
    }
}
