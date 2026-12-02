OrderManagementSystem – užsakymų valdymo sistema
Nedidelė internetinė užsakymų valdymo sistema, sukurta programavimo praktikos metu. Ji skirta administratoriui valdyti klientus, prekes, sandėlio likučius ir užsakymus per naršyklę.
Naudojamos technologijos
- C# ir ASP.NET Core MVC – programos logika ir MVC struktūra.
- Razor Views, HTML, CSS ir Bootstrap – naudotojo sąsaja.
- Entity Framework Core – darbas su duomenų baze.
- Microsoft SQL Server LocalDB – reliacinė duomenų bazė.
- ASP.NET Core Identity – prisijungimas ir administratoriaus rolė.
- xUnit – automatiniai testai.
- Git ir GitHub – versijų valdymas.
Sistemos funkcijos
Klientai
- Klientų sąrašo peržiūra, pridėjimas, redagavimas ir trynimas.
- Paieška pagal vardą, pavardę arba el. paštą.
- Privalomų laukų ir el. pašto formato validacija.
- Neleidžiama pašalinti kliento, su kuriuo susieti užsakymai.
Prekės ir sandėlis
- Prekių sąrašo peržiūra, pridėjimas, redagavimas ir trynimas.
- Prekės pavadinimo, kategorijos, kainos ir kiekio sandėlyje saugojimas.
- Paieška pagal pavadinimą arba kategoriją.
- Automatinis In Stock / Out of Stock rodymas pagal sandėlio likutį.
- Neleidžiama pašalinti prekės, kuri naudojama esamuose užsakymuose.
Užsakymai
- Užsakymo kūrimas pasirenkant klientą ir iki trijų skirtingų prekių.
- Prekių kiekių įvedimas ir automatinis bendros sumos apskaičiavimas.
- Kiekvienos prekės vieneto kainos išsaugojimas užsakymo sukūrimo metu.
- Užsakymų istorijos peržiūra: klientas, prekės, kiekiai, kainos, suma ir sukūrimo laikas (UTC).
- Užsakymo būsenos: New, InProgress, Completed, Canceled.
- Sandėlio kiekio patikrinimas ir sumažinimas sukuriant užsakymą.
- Rezervuoto kiekio grąžinimas atšaukus dar neįvykdytą užsakymą.
- SQL transakcijos ir sąlyginiai atnaujinimai, skirti dalinių pakeitimų bei dvigubo likučių grąžinimo rizikai mažinti.
Prisijungimas ir teisės
- Prisijungimas naudojant ASP.NET Core Identity.
- Klientų, prekių ir užsakymų valdymas leidžiamas tik naudotojams, turintiems Admin rolę.
- Vieša naudotojų registracija užblokuota.
- Numatyta vienkartinio pirmojo administratoriaus sukūrimo galimybė.
Reikalavimai
- Windows operacinė sistema.
- Visual Studio 2026 su ASP.NET and web development komponentu.
- .NET 10 SDK.
- SQL Server Express LocalDB, serverio pavadinimas: (localdb)\MSSQLLocalDB.
- SQL Server Management Studio (SSMS) – neprivaloma, bet naudinga duomenims patikrinti.
Projekto paleidimas
1. Atsisiųskite arba klonuokite projekto GitHub repozitoriją.
2. Atidarykite OrderManagementSystem sprendinį (solution) per Visual Studio.
3. Nustatykite pagrindinį OrderManagementSystem internetinės programos projektą kaip Startup Project (ne OrderManagementSystem.Tests).
4. Įsitikinkite, kad įdiegtas ir veikia SQL Server LocalDB.
5. Dešiniuoju pelės mygtuku spauskite pagrindinį projektą ir pasirinkite Manage User Secrets.
6. secrets.json faile nurodykite duomenų bazės ryšį ir pradinio administratoriaus duomenis, pavyzdžiui:
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=OrderManagementSystem;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
     },
     "InitialAdmin": {
       "Email": "admin@example.com",
       "Password": "REPLACE_WITH_A_STRONG_UNIQUE_PASSWORD"
     }
   }
   Būtina pakeisti pavyzdinį el. paštą ir slaptažodį. secrets.json turi būti vienas teisingas JSON objektas; jeigu jau yra kitų nustatymų, jų neištrinkite. Tikrų slaptažodžių nekelkite į GitHub.
7. Atkurkite NuGet paketus (Restore NuGet Packages), jei Visual Studio to neatliko automatiškai.
8. Atidarykite Tools → NuGet Package Manager → Package Manager Console, pasirinkite OrderManagementSystem kaip Default project ir įvykdykite:
   Update-Database -Context ApplicationDbContext
   Komanda pritaiko esamas EF Core migracijas ir sukuria reikiamas lenteles. Naujos migracijos vien dėl paleidimo kurti nereikia.
9. Paleiskite programą su F5, pasirinkę HTTPS profilį.
10. Pirmojo paleidimo metu AdminInitializer sukuria Admin rolę ir, jei administratorius dar neegzistuoja, sukuria jo paskyrą pagal konfigūraciją. Prisijunkite nurodytu el. paštu ir slaptažodžiu.
11. Sėkmingai sukūrus pradinį administratorių, pašalinkite InitialAdmin:Password reikšmę iš User Secrets. Paskyra ir jos rolė duomenų bazėje išliks.
Svarbu. User Secrets skirti vietiniam kūrimui ir nėra šifruota produkcinė paslapčių saugykla. LocalDB naudojama demonstravimui ir testavimui; realiam diegimui reikėtų atskiros duomenų bazės ir saugaus paslapčių valdymo.

Pradinio administratoriaus sukūrimas
- Jei Admin rolės nėra, ji sukuriama.
- Jei administratorius jau egzistuoja, papildoma paskyra automatiškai nekuriama.
- Jei konfigūracijoje nurodyta patvirtinta paskyra jau egzistuoja, jai gali būti suteikta Admin rolė nekeičiant slaptažodžio.
- Jei paskyros nėra ir dar nėra administratoriaus, ji sukuriama pagal konfigūracijoje nurodytus duomenis.
- Vieša savarankiška registracija išjungta.
Automatinių testų paleidimas
Sprendinyje yra atskiras OrderManagementSystem.Tests projektas, naudojantis xUnit.

Visual Studio meniu atidarykite Test → Test Explorer ir pasirinkite Run All Tests.

Taip pat galima paleisti komandą sprendinio aplanke:
dotnet test
Šiuo metu sukurti 7 automatiniai testavimo atvejai, tikrinantys:
- Užsakymo su dviem prekėmis bendrą sumą.
- Tuščio užsakymo bendrą sumą.
- Nulinio ir neigiamo prekės kiekio atmetimą.
- Tinkamų kiekių priėmimą.
- Neigiamo sandėlio likučio atmetimą.
Šie testai tikrina modelių skaičiavimą ir validaciją. Jie dar nėra pilni integraciniai testai, patikrinantys SQL transakcijas, vienalaikius užsakymus ar atšaukimą. Šie scenarijai papildomai tikrinami rankiniu būdu; automatizavimui rekomenduojama atskira testavimo duomenų bazė.
Projekto struktūra
Aplankas arba failas	Paskirtis
Controllers/	MVC valdikliai klientams, prekėms ir užsakymams
Models/	Customer, Product, Order, OrderItem, OrderStatus
ViewModels/	Formoms skirti duomenų modeliai, pvz., CreateOrderViewModel
Views/	Razor puslapiai ir Dashboard
Data/ApplicationDbContext.cs	EF Core kontekstas, lentelių ryšiai
Data/AdminInitializer.cs	Pradinės administratoriaus paskyros ir rolės inicializavimas
Migrations/	EF Core duomenų bazės migracijos
OrderManagementSystem.Tests/	Atskiras xUnit testų projektas


Architektūros paaiškinimas
Sistema sukurta pagal MVC (Model–View–Controller) architektūrą:
1. Naudotojas naršyklėje atlieka veiksmą Razor View puslapyje.
2. Controller priima užklausą, tikrina įvestį ir vykdo programos taisykles.
3. Entity Framework Core, naudodamas ApplicationDbContext, nuskaito arba pakeičia SQL Server duomenis.
4. View parodo rezultatus arba validacijos pranešimus.
Pagrindiniai duomenų ryšiai:
- Customer → Orders: vienas klientas gali turėti daug užsakymų.
- Order → OrderItems: vieną užsakymą sudaro viena ar kelios prekių eilutės.
- Product → OrderItems: kiekviena užsakymo eilutė nurodo konkrečią prekę.
Prisijungimo paskyros ir rolės saugomos ASP.NET Core Identity lentelėse, atskirai nuo verslo klientų įrašų.
Dabartiniai apribojimai
- Viename užsakyme kol kas galima pasirinkti iki trijų skirtingų prekių pozicijų.
- Užsakymo sukūrimo laikas rodomas UTC.
- Išsaugoma istorinė vieneto kaina, tačiau prekės pavadinimas užsakymų istorijoje imamas iš dabartinio prekės įrašo. Pervadinus prekę jos pavadinimas pasikeis ir senuose užsakymuose.
- Projektas sukurtas kaip praktikos ir demonstracinė sistema, o ne visiškai audituotas produkcinis sprendimas.
Galutinis patikrinimas prieš pateikimą
- [ ] Projektas sėkmingai paleidžiamas su nauja duomenų baze ir esamomis migracijomis.
- [ ] Galima sukurti pirmą administratorių naujoje aplinkoje ir prisijungti.
- [ ] Ne administratorius negali naudotis valdymo veiksmais; vieša registracija neveikia.
- [ ] Veikia klientų ir prekių pridėjimas, redagavimas, trynimas bei paieška.
- [ ] Užsakymas su keliomis prekėmis teisingai apskaičiuoja bendrą sumą.
- [ ] Sukūrus užsakymą mažėja likučiai, o jį atšaukus grąžinami tik vieną kartą.
- [ ] Visi automatiniai testai praeina.
- [ ] GitHub repozitorijoje nėra tikrų prisijungimo duomenų.