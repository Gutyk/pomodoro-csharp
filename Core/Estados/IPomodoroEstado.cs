namespace Pomodoro.Core.Estados;

public interface IPomodoroEstado
{
    string Nome { get; }
    TimeSpan Duracao { get; }

    IPomodoroEstado ProximoEstado(int ciclosConcluidos);
}
