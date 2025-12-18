# Förklaringar av Projektstruktur och Design

## 1. Varför är projektet uppdelat i Core, Database och UI mappar?

### **Core** mappen
- **Entities**: Innehåller datamodeller (Auction, Bid, User, etc.) - "Vad är en auktion?"
- **Interfaces**: Definierar kontrakt (IAuctionRepository) - "Vad kan vi göra med auktioner?"
- **Services**: Innehåller affärslogik och regler - "Hur fungerar auktioner?"

**Varför?** Core är hjärtat av applikationen. Den innehåller logiken som inte beror på databas eller användargränssnitt.

### **Database** mappen
- **Repositories**: Pratar direkt med databasen (SQL-frågor)
- **DbConnection**: Hanterar databaskopplingar

**Varför?** All databaskod är samlad på ett ställe. Om vi vill byta databas (t.ex. från MySQL till SQL Server) behöver vi bara ändra här.

### **UI** mappen
- **Menyer**: Allt som användaren ser och interagerar med (Console.WriteLine, Console.ReadLine)

**Varför?** Användargränssnittet är separerat. Om vi vill byta till en webbapp istället för konsol, ändrar vi bara UI-mappen.

**Fördelar:**
- ✅ Lättare att hitta kod
- ✅ Lättare att testa (kan testa Core utan databas)
- ✅ Lättare att ändra (byta databas eller UI påverkar inte resten)
- ✅ Flera utvecklare kan jobba parallellt

---

## 2. Varför används interfaces? Varför behöver vi dem?

### Vad är ett interface?
Ett interface är ett **kontrakt** som säger "denna klass MÅSTE ha dessa metoder". Det definierar VAD som kan göras, inte HUR.

**Exempel:**
```csharp
public interface IAuctionRepository
{
    void Add(Auction auction);        // Måste finnas
    Auction? GetById(int id);         // Måste finnas
    List<Auction> GetAll();           // Måste finnas
}
```

### Varför behöver vi dem?

**1. Flexibilitet - Lätt att byta implementation**
```csharp
// I Service använder vi interface:
private readonly IAuctionRepository _auctionRepository;

// Vi kan skicka in OLIKA implementationer:
AuctionRepository mysqlRepo = new AuctionRepository(dbConnection);  // MySQL
AuctionRepositoryMock testRepo = new AuctionRepositoryMock();       // Testdata
// Båda fungerar eftersom de implementerar samma interface!
```

**2. Testbarhet**
- Vi kan skapa en "fake" repository för tester utan att behöva en riktig databas
- Tester går snabbare och är mer pålitliga

**3. Tydlighet**
- Interface visar exakt vilka metoder som finns tillgängliga
- Andra utvecklare vet direkt vad de kan använda

**4. SOLID - Interface Segregation Principle (I)**
- Vi kan skapa små, specifika interfaces istället för en stor "super-interface"

**Vad händer om vi INTE använder interfaces?**
- ❌ Tvingas använda specifik klass (AuctionRepository) direkt
- ❌ Svårt att testa (måste ha riktig databas)
- ❌ Svårt att byta databas eller lägga till caching
- ❌ Tät koppling mellan komponenter (tight coupling)

---

## 3. Vad är "private readonly" och varför behövs det?

### Vad betyder det?

```csharp
public class AuctionService
{
    private readonly IAuctionRepository _auctionRepository;  // ← Här!
    
    public AuctionService(IAuctionRepository auctionRepository)
    {
        _auctionRepository = auctionRepository;  // ← Sätts HÄR
    }
}
```

**`private`**: Bara denna klass kan se och använda variabeln
**`readonly`**: Kan bara sättas i konstruktorn, sedan är den låst

### Varför tar konstruktorn parametrar?

Detta kallas **Dependency Injection (DI)** eller **Constructor Injection**.

**Utan parametrar (DÅLIGT):**
```csharp
public AuctionService()
{
    // Skapar repository direkt här - DÅLIGT!
    _auctionRepository = new AuctionRepository(new DbConnection());
}
```

**Problem:**
- ❌ AuctionService är nu kopplad till AuctionRepository (kan inte byta)
- ❌ Svårt att testa (skapar alltid riktig databas)
- ❌ AuctionService måste veta hur man skapar DbConnection

**Med parametrar (BRA):**
```csharp
public AuctionService(IAuctionRepository auctionRepository)
{
    _auctionRepository = auctionRepository;  // Får repository "inmatat"
}
```

**Fördelar:**
- ✅ AuctionService behöver inte veta hur man skapar repository
- ✅ Lätt att testa (kan skicka in en "fake" repository)
- ✅ Flexibel (kan skicka in olika typer av repositories)
- ✅ Följer SOLID - Dependency Inversion Principle (D)

### Varför behövs det?

**1. Separation of Concerns**
- AuctionService fokuserar på affärslogik, inte på att skapa repositories

**2. Testbarhet**
```csharp
// I tester kan vi göra:
var mockRepository = new MockAuctionRepository();
var service = new AuctionService(mockRepository);  // Fungerar perfekt!
```

**3. Flexibilitet**
- Samma service kan användas med olika repositories (MySQL, SQL Server, Mock, etc.)

**Vad händer om vi INTE använder det?**
- ❌ Tät koppling mellan klasser
- ❌ Svårt att testa
- ❌ Svårt att byta implementation
- ❌ Brott mot SOLID-principerna

---

## 4. SOLID-principerna i projektet

### **S - Single Responsibility Principle (En ansvarighet per klass)**

**Exempel: AuctionService**
```csharp
public class AuctionService
{
    // Ansvar: Hantera affärslogik för auktioner
    // INTE: Prata med databasen direkt
    // INTE: Visa saker för användaren
}
```

**Exempel: AuctionRepository**
```csharp
public class AuctionRepository
{
    // Ansvar: Prata med databasen
    // INTE: Affärslogik
    // INTE: Validering
}
```

**Exempel: BidMenu**
```csharp
public class BidMenu
{
    // Ansvar: Visa meny och hantera användarinput
    // INTE: Affärslogik (det gör BidService)
    // INTE: Databas (det gör BidRepository)
}
```

**Var i koden:**
- `AuctionService.cs` - Bara auktion-logik
- `AuctionRepository.cs` - Bara databas-operationer
- `BidMenu.cs` - Bara UI

---

### **O - Open/Closed Principle (Öppen för utökning, stängd för ändring)**

**Exempel: Interfaces**
```csharp
// Vi kan lägga till NYA repositories utan att ändra Service:
public class CachedAuctionRepository : IAuctionRepository
{
    // Ny implementation med caching
    // AuctionService behöver INTE ändras!
}
```

**Var i koden:**
- `IAuctionRepository` - Kan implementeras av olika klasser
- `AuctionService` - Stängd för ändring, öppen för utökning via interfaces

---

### **L - Liskov Substitution Principle (Subtyper ska kunna ersätta bas-typer)**

**Exempel:**
```csharp
// Alla klasser som implementerar IAuctionRepository
// ska kunna användas på samma sätt:

IAuctionRepository repo1 = new AuctionRepository(dbConnection);
IAuctionRepository repo2 = new MockAuctionRepository();  // Fungerar likadant!

// Båda kan användas i AuctionService utan problem
```

**Var i koden:**
- Alla repositories implementerar sina interfaces korrekt
- Kan bytas ut mot varandra utan att bryta koden

---

### **I - Interface Segregation Principle (Små, specifika interfaces)**

**Exempel:**
```csharp
// VIKTIGT: Vi har SEPARATA interfaces för olika saker:
IAuctionRepository    // Bara för auktioner
IBidRepository        // Bara för bud
IUserRepository       // Bara för användare

// INTE: Ett stort "IDatabaseRepository" med allt
```

**Var i koden:**
- `Core/Interfaces/` - Många små interfaces istället för en stor
- Varje interface har ett specifikt syfte

---

### **D - Dependency Inversion Principle (Beroende på abstraktioner, inte konkreta klasser)**

**Exempel:**
```csharp
// BRA - Beroende på interface (abstraktion):
public class AuctionService
{
    private readonly IAuctionRepository _auctionRepository;  // ← Interface!
}

// DÅLIGT - Beroende på konkret klass:
public class AuctionService
{
    private readonly AuctionRepository _auctionRepository;  // ← Konkret klass!
}
```

**Var i koden:**
- Alla Services använder interfaces (`IAuctionRepository`, `IBidRepository`)
- Alla Repositories implementerar interfaces
- `Program.cs` skapar konkreta klasser och skickar in som interfaces

**Exempel från Program.cs:**
```csharp
AuctionRepository auctionRepository = new AuctionRepository(dbConnection);
AuctionService auctionService = new AuctionService(auctionRepository);
// auctionService får IAuctionRepository, inte AuctionRepository
```

---

## 5. Vad betyder Where(a => ...)?

### Den nuvarande koden:
```csharp
List<Auction> auctionsToClose = allAuctions
    .Where(a => !a.IsClosed && a.EndDate <= DateTime.Now)
    .ToList();
```

### Förklaring steg för steg:

**`Where`**: Filtrerar en lista - "Visa bara de som uppfyller villkoret"
**`a =>`**: "För varje auktion (kallad 'a') i listan"
**`!a.IsClosed`**: "Auktionen är INTE stängd"
**`&&`**: "OCH"
**`a.EndDate <= DateTime.Now`**: "Slutdatum har passerat"
**`.ToList()`**: Gör om resultatet till en lista

### Förenklad version (utan LINQ):

Se `AuctionService.cs` för den nya, enklare versionen med vanlig foreach-loop!

---

## Sammanfattning

**Projektstruktur:**
- **Core**: Affärslogik och modeller (oberoende av databas/UI)
- **Database**: Databaskommunikation
- **UI**: Användargränssnitt

**Interfaces:**
- Ger flexibilitet, testbarhet och tydlighet
- Möjliggör att byta implementationer

**private readonly + Constructor Injection:**
- Löser beroenden från utsidan
- Gör koden testbar och flexibel
- Följer SOLID-principerna

**SOLID:**
- **S**: Varje klass har ett ansvar
- **O**: Öppen för utökning, stängd för ändring
- **L**: Subtyper kan ersätta bas-typer
- **I**: Små, specifika interfaces
- **D**: Beroende på abstraktioner (interfaces), inte konkreta klasser
