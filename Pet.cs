namespace PetShop___Praticce;
using PetShop___Praticce;
internal class Pet
{
    public Pet(string nomeDoPet, string racaDoPet, string generoDoPet, int idadeDoPet, Dono donodoPet, Medico medico, Consulta consulta)
    {
        NomeDoPet = nomeDoPet;
        RacaDoPet = racaDoPet;
        GeneroDoPet = generoDoPet;
        IdadeDoPet = idadeDoPet;
        DonoDoPet = donodoPet;
        Medico = medico;
        Consulta = consulta;
    }

    public string NomeDoPet { get;}
    public string RacaDoPet { get;}
    public string GeneroDoPet { get;}
    public int IdadeDoPet { get;}
    public Dono DonoDoPet { get;}
    public Medico Medico;
    public Consulta Consulta;
}
