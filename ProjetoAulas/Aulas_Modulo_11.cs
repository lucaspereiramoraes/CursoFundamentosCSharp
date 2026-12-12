namespace Modulo11
{
    public class Datas
    {
        public void AulaDateTime()
        {
            var date1 = new DateTime(2026, 12, 07, 13, 40, 12); // Ano, Mês, Dia, Hora, Minuto, Segundo
            var date2 = DateTime.Parse("2026/12/07 13:47:42"); // Parse converte string para DateTime
            var date3 = DateTime.Now; // Retorna a data e hora atual do sistema
            var date4 = DateTime.Today; // Retorna a data atual do sistema, com hora zerada

            Console.WriteLine("Data e hora instanciando DateTime: " + date1);
            Console.WriteLine("Data e hora utilizando o método Parse: " + date2);
            Console.WriteLine("Data e hora atual do sistema utilidando Now: " + date3);
            Console.WriteLine("Data atual do sistema e hora zerada utilizando Today: " + date4);

            Console.WriteLine("Data e hora formatada utilizando o método ToString: " + DateTime.Now.ToString("dd-MM-yyy HH:mm:ss"));
            Console.WriteLine();

            var dateOffSet1 = new DateTimeOffset(DateTime.Now, new TimeSpan(-3, 0, 0)); // Instancia um DateTimeOffset com a data e hora atual do sistema e o fuso horário -3 horas
            Console.WriteLine("Data e hora convertida usando LocalDateTime: " + dateOffSet1.LocalDateTime); // Retorna a data e hora local do sistema
            Console.WriteLine("Data e hora UTC: " + dateOffSet1.UtcDateTime); // Retorna a data e hora em UTC (Coordinated Universal Time)
        }

        public void AulaSubtraindoDatas()
        {
            var date1 = DateTime.Now;
            var date2 = DateTime.Parse("1995-09-04");

            var diff = date1 - date2;
            var diff1 = date1.Subtract(date2); // Método opcional para subtrair datas
            Console.WriteLine(diff.TotalDays); // Retorna a diferença em dias entre as duas datas
            Console.WriteLine(diff.TotalHours); // Retorna a diferença em horas entre as duas datas

        }

        public void AulaAddDiaMesAno()
        {
            var date1 = DateTime.Now;

            Console.WriteLine(date1.AddDays(3).ToString("dd-MM-yyyy HH:mm:ss")); // Adiciona 3 dias à data atual
            Console.WriteLine(date1.AddMonths(1).ToString("dd-MM-yyyy HH:mm:ss")); // Adiciona 1 mês à data atual
            Console.WriteLine(date1.AddYears(2).ToString("dd-MM-yyyy HH:mm:ss")); // Adiciona 2 anos à data atual
        }

        public void AulaAddHoraMinutoSegundo()
        {
            var date1 = DateTime.Now;

            Console.WriteLine(date1.AddHours(3).ToString("HH:mm:ss")); // Adiciona 3 horas à hora atual
            Console.WriteLine(date1.AddMinutes(10).ToString("HH:mm:ss")); // Adiciona 10 minutos à hora atual
            Console.WriteLine(date1.AddSeconds(30).ToString("HH:mm:ss")); // Adiciona 30 segundos à hora atual
        }

        public void AulaDiaDaSemana()
        {
            var date1 = DateTime.Now;

            Console.WriteLine(date1.DayOfWeek);// Mostra o dia da semana
        }

        public void AulaDateOnly()
        {
            var somenteData = DateOnly.Parse("2026-12-08"); // Parse converte string para DateOnly (Apenas data, sem hora)
            Console.WriteLine(somenteData);
        }

        public void AulaTimeOnly()
        {
            var somenteHora = TimeOnly.Parse("09:13:41"); // Parse converte string para TimeOnly (Apenas hora, minuto e segundo)
            Console.WriteLine(somenteHora.ToString("HH:mm:ss"));
        }
    }
}