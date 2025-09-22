using Rendezvenyszervezes;
Rendezvenyek pamkutya = new Rendezvenyek(new DateTime(2026, 08, 10), "Budapest", 180, 15000, "Pamkutya koncert", 14950);
Console.WriteLine(pamkutya.RendezvenyInfo("Teszt Elek"));
Console.WriteLine(pamkutya.ResztvevotHozzad(60));
Konferenciak konf = new Konferenciak(new DateTime(2026, 08, 10), "Békéscsaba", 210, 100, "Fontos Konferencia", 100, ["Példa Péter", "Metódus Mária", "Objektum Ottó"], true, "Globális felmelegedés");
Console.WriteLine(konf.eloadasokHossza());
Console.WriteLine(konf.RendezvenyInfo("Bevíz Elek"));
Console.WriteLine(konf.ResztvevotHozzad(60));