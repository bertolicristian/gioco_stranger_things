using System;

class StrangerThingsOca
{
    // ==================== FUNZIONI ====================

    // per la mappa
    static string[] CreaMappa()
    {
        string[] mappa = new string[20]
        {
            "cibo", "nulla", "arma", "cibo", "demogorgone",
            "arma", "nulla", "cibo", "arma", "mind flayer",
            "cibo", "demogorgone", "undici", "nulla", "nulla",
            "demogorgone", "arma", "demogorgone", "cibo", "vecna"
        };
        return mappa;
    }

    // lancio del dado (massimo 4)
    static int LancioDado(Random rnd)
    {
        return rnd.Next(1, 5); // restituisce 1,2,3,4
    }

    // gestione vita da evento cibo
    static int EventoCiboStamina(int stamina)
    {
        stamina += 20;
        if (stamina > 100) stamina = 100;
        return stamina;
    }

    static int IncrementaCibo(int cibo)
    {
        return cibo + 1;
    }

    // gestione armi
    static int IncrementaArmi(int armi)
    {
        return armi + 1;
    }

    static int ResetUtilizziArma()
    {
        return 2;
    }

    // gestione Undici
    static int IncrementaUsiUndici()
    {
        return 3;
    }

    // gestione danni vita
    static int DiminuisciVita(int vita, int danno)
    {
        return vita - danno;
    }

    // gestione danni stamina
    static int DiminuisciStamina(int stamina, int danno)
    {
        return stamina - danno;
    }

    // uso cibo per vita
    static int UsaCiboPerVita(int vita)
    {
        vita += 15;
        if (vita > 100) vita = 100;
        return vita;
    }

    // combattimento danni nemico
    static int CalcolaDannoNemico(string nemico)
    {
        if (nemico == "demogorgone") return 25;
        return 70;
    }

    static int CalcolaDannoStamina(string nemico)
    {
        if (nemico == "demogorgone") return 20;
        return 30;
    }

    // Eco del Sottosopra
    static bool AttivaEcoSottosopra()
    {
        Console.WriteLine("Vuoi attivare l'Eco del Sottosopra? (s/n)");
        string scelta = Console.ReadLine();
        if (scelta == "s") return true;
        return false;
    }

    static int CalcolaStaminaEco(int stamina)
    {
        int consumata = stamina / 2;
        return stamina - consumata;
    }

    static bool EcoHaSuccesso(Random rnd)
    {
        if (rnd.Next(0, 100) < 5) return true;
        return false;
    }

    // ==================== MAIN ====================
    static void Main(string[] args)
    {
        Random rnd = new Random();

        Console.WriteLine("=====================================");
        Console.WriteLine(" STRANGER THINGS: L'OCA ");
        Console.WriteLine("=====================================");

        // SCELTA PERSONAGGIO
        Console.WriteLine("Scegli il tuo personaggio:");
        Console.WriteLine("1 - Will");
        Console.WriteLine("2 - Mike");
        Console.WriteLine("3 - Lucas");
        Console.WriteLine("4 - Dustin");

        int scelta = int.Parse(Console.ReadLine());
        string personaggio = "Will";
        if (scelta == 1) personaggio = "Will";
        else if (scelta == 2) personaggio = "Mike";
        else if (scelta == 3) personaggio = "Lucas";
        else if (scelta == 4) personaggio = "Dustin";

        Console.WriteLine($"Hai scelto: {personaggio}\n");

        // INIZIALIZZAZIONE
        string[] mappa = CreaMappa();
        int posizione = 0;
        int vita = 100;
        int stamina = 100;
        int cibo = 0;
        int armi = 0;
        int utilizziArma = 0;
        int usiUndici = 0;

        // CICLO PRINCIPALE
        while (posizione < 19 && vita > 0)
        {
            Console.WriteLine("\n-------------------------------------");
            Console.WriteLine($"VITA: {vita} | STAMINA: {stamina}");
            Console.WriteLine($"CIBO: {cibo} | ARMI: {armi} | UNDICI: {usiUndici}");

            Console.WriteLine("Premi INVIO per lanciare il dado");
            Console.ReadLine();

            int dado = LancioDado(rnd);
            Console.WriteLine($"🎲 Numero uscito: {dado}");
            posizione += dado;
            if (posizione > 19) posizione = 19;

            Console.WriteLine($"Casella {posizione + 1}: {mappa[posizione]}");

            string evento = mappa[posizione].ToLower();

            if (evento == "cibo")
            {
                cibo = IncrementaCibo(cibo);
                stamina = EventoCiboStamina(stamina);
                Console.WriteLine("Trovi cibo (+20 stamina)");
            }
            else if (evento == "arma")
            {
                armi = IncrementaArmi(armi);
                utilizziArma = ResetUtilizziArma();
                Console.WriteLine("Hai trovato un'arma! (2 utilizzi)");
            }
            else if (evento == "undici")
            {
                if (personaggio == "Mike" && usiUndici == 0)
                {
                    usiUndici = IncrementaUsiUndici();
                    Console.WriteLine("Trovi Undici! (3 utilizzi)");
                }
                else
                {
                    Console.WriteLine("Nessun evento");
                }
            }
            else if (evento == "demogorgone" || evento == "vecna")
            {
                int danno = CalcolaDannoNemico(evento);
                int dannoStamina = CalcolaDannoStamina(evento);
                vita = DiminuisciVita(vita, danno);
                stamina = DiminuisciStamina(stamina, dannoStamina);
                Console.WriteLine($"{evento} infligge {danno} danni!");
            }
            else if (evento == "mind flayer")
            {
                Console.WriteLine("Il Mind Flayer appare...");
                if (personaggio == "Will")
                {
                    if (rnd.Next(0, 100) < 80) vita = 0;
                }
                else vita = 0;
            }

            // USO CIBO
            if (cibo > 0 && vita > 0)
            {
                Console.WriteLine("Vuoi usare cibo per recuperare 15 vita? (s/n)");
                if (Console.ReadLine() == "s")
                {
                    vita = UsaCiboPerVita(vita);
                    cibo--;
                }
            }
        }

        // FINE GIOCO
        Console.WriteLine("\n=====================================");
        if (vita > 0)
            Console.WriteLine($"{personaggio} ha salvato Hawkins!");
        else
            Console.WriteLine("GAME OVER – Il Sottosopra ha vinto");
        Console.WriteLine("=====================================");
    }
}
