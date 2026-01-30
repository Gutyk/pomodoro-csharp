namespace Pomodoro.Core.Estados;

public class FocoEstado : IPomodoroEstado
{
    public string Nome => "Foco";
    public TimeSpan Duracao => TimeSpan.FromMinutes(25);

    public IPomodoroEstado ProximoEstado(int ciclosConcluidos)
    {
        if (ciclosConcluidos % 4 == 0)
            return new PausaLongaEstado();

        return new PausaCurtaEstado();
    }
}
