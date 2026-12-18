namespace BibliotecaUniversitaria.Dominio;

public class Bibliotecario : Usuario
{
    public Bibliotecario(string login, string nome) : base(login, nome)
    {
    }

    public override string Perfil => "Bibliotecário";

    // A reserva é feita pelo próprio membro (UC03). O resto é do bibliotecário (RN11).
    public override bool PodeExecutar(Operacao operacao) => operacao != Operacao.Reservar;
}
