namespace Diplomski.Aplikacija.Interfejsi
{
    public interface IUniteDeRada
    {
        Task IzvrsiUTransakcijiAsync(Func<Task> operacija);
    }
}
