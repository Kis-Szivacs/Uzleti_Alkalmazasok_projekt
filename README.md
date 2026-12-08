# SakkMester – Online Sakk Előfizetési és Leckeplatform Dokumentáció

## 1. A projekt célja és áttekintése

A **SakkMester** egy ASP.NET Core MVC alapú, Chess.com stílusú, havidíjas előfizetési és oktatóplatform. A rendszer lényege a **szintalapú hozzáférés-kezelés**: a felhasználók különböző havidíjas csomagok közül választhatnak, és minél magasabb szintű előfizetéssel rendelkeznek, annál több szakmai sakk lecke (megnyitások, taktikák, középjáték-stratégiák, végjátékok) válik számukra elérhetővé.

## 2. Felhasznált technológiák

* **Keretrendszer:** ASP.NET Core MVC (.NET)
* **Adatbázis és ORM:** SQL Server LocalDB, Entity Framework Core (Code First, migrációk, automatikus `DbInitializer` tesztadatokkal)
* **Hitelesítés és jogosultságkezelés:** ASP.NET Core Identity (szerepkör-alapú hozzáférés: `Admin` és regisztrált felhasználó)
* **Felhasználói felület (Frontend):** Razor nézetek, Bootstrap 5, reszponzív kártyás elrendezés, központi indítóoldal (Dashboard)

## 3. Adatmodell és adatbázis-felépítés

Az alkalmazás az MVC mintát követi (`HomeController`, `SubscriptionsController`, `LessonsController`). Az Identity táblákon túl 5 fő üzleti tábla található az adatbázisban:

| Tábla (Modell) | Feladata és főbb mezői | Kapcsolatok |
| --- | --- | --- |
| **SubscriptionPlan** | Előfizetési csomagok adatai (`Name`, `Description`, `MonthlyPrice`, `TierLevel`, `Features`). | 1:N kapcsolat a `UserSubscription` és `Payment` táblákkal. |
| **UserSubscription** | A felhasználók aktív és korábbi előfizetései (`UserId`, `StartDate`, `EndDate`, `IsActive`). | N:1 kapcsolat a `SubscriptionPlan` táblával. |
| **Payment** | A sikeres havi előfizetések számlatörténete (`UserId`, `Amount`, `PaymentDate`). | N:1 kapcsolat a `SubscriptionPlan` táblával. |
| **Category** | Sakk leckék témakörei (Megnyitások, Taktika, Középjáték, Végjátékok). | 1:N kapcsolat a `ChessLesson` táblával. |
| **ChessLesson** | Sakk leckék tartalma és szükséges szintje (`Title`, `Content`, `RequiredTierLevel`). | N:1 kapcsolat a `Category` táblával. |

## 4. Előfizetési csomagok (TierLevel)

| Csomag neve | Szint | Havidíj | Hozzáférés |
| --- | --- | --- | --- |
| **Ingyenes** | 0 | 0 Ft/hó | Alap megnyitási útmutatók és ingyenes leckék |
| **Arany** | 1 | 1 990 Ft/hó | Alap és középhaladó taktikai leckék |
| **Platina** | 2 | 3 490 Ft/hó | Haladó megnyitások és középjáték-stratégiák |
| **Gyémánt** | 3 | 4 990 Ft/hó | Minden tartalom korlátlanul, nagymesteri végjátékok |

## 5. Szerepkörök és főbb funkciók

* **Vendég (nem bejelentkezett látogató):**
* Eléri a központi kezdőlapot, megtekintheti az előfizetési csomagokat és a leckék listáját.
* Az ingyenes (0-s szintű) leckéket belépés nélkül is elolvashatja; a magasabb szintű leckék lakattal jelölve jelennek meg.


* **Bejelentkezett felhasználó:**
* Előfizethet bármelyik csomagra vagy válthat magasabb/alacsonyabb szintre (a rendszer automatikusan deaktiválja a korábbi előfizetést, beállítja az új 30 napos érvényességet, és fizetős csomag esetén rögzíti a számlát a `Payments` táblában).
* Az **Előfizetésem** oldalon nyomon követheti aktuális csomagja érvényességét, lemondhatja azt, és megtekintheti korábbi befizetéseit.
* A **Sakk Leckék** oldalon a rendszer automatikusan feloldja a szintjének megfelelő vagy alacsonyabb leckéket (`UserTier >= RequiredTierLevel`).


* **Adminisztrátor (`Admin`):**
* Automatikusan legmagasabb (3-as) szintű hozzáféréssel rendelkezik minden leckéhez.
* Új sakk leckéket vehet fel (kategória és szükséges csomagszint megadásával), illetve törölhet meglévő leckéket.



## 6. Telepítés és indítás

1. A projekt megnyitása **Visual Studio** fejlesztőkörnyezetben (`.sln` fájl).
2. Az adatbázis létrehozása a Package Manager Console-ban az `Update-Database` paranccsal.
3. Az alkalmazás indítása **`F5`** billentyűvel. Első indításkor a `DbInitializer` automatikusan feltölti a 4 előfizetési csomagot, a kategóriákat, a minta sakk leckéket, valamint létrehozza az alapértelmezett adminisztrátori fiókot:
* **Admin e-mail:** `admin@sakkmester.hu`
* **Admin jelszó:** `Admin123!`
