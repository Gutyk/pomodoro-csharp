namespace Pomodoro.Infra;

public class Relogio
{
    public async Task ContarAsync(
        TimeSpan duracao,
        Action<TimeSpan> aCadaSegundo)
    {
        var restante = duracao;

        while (restante > TimeSpan.Zero)
        {
            aCadaSegundo(restante);
            await Task.Delay(1000);
            restante = restante.Subtract(TimeSpan.FromSeconds(1));
        }
    }
}
