using PetShop___Praticce;

//Dono dono = Dono("Hiago"); 
// Dono precisa SER um Objeto nao uma string
// hoje a Dono tem apenas uma PROPRIEDADE, Nome porem ela e apenas uma string
// futramente se tiver mais propriedades, vamos travar o sistemas
// e nao conseguir utilizar para crescer
// por isso DOno precisa seguir a logica abaixo
// das outras classes, que sao Objetos Nao Strings
// Hoje nosso sistemas esta simples, futramente a escabilidade vai aumentar

Medico medico = new Medico("Dr Eloi");
Consulta data = new Consulta(new DateTime(2025, 04, 25));
// Console.WriteLine($"{data.DataDaConsulta}");
Pet pet = new Pet("Bob", "Shi Tzu", "Macho", 12, donodoPet, medico, data);

Console.WriteLine($"{pet.NomeDoPet} {pet.RacaDoPet} {pet.GeneroDoPet} {pet.IdadeDoPet} {pet.DonoDoPet} {pet.Medico.NomeDoMedico}, {pet.Consulta.DataDaConsulta}");

Console.WriteLine("Animal 2");
Pet pet2 = new Pet("Shit", "Caramelo", "Femea", 1, "Jessia", medico, data);
Console.WriteLine($"{pet2.NomeDoPet} {pet2.RacaDoPet} {pet2.GeneroDoPet} {pet.IdadeDoPet} {pet2.DonoDoPet} {pet2.Medico.NomeDoMedico}, {pet2.Consulta.DataDaConsulta}");
