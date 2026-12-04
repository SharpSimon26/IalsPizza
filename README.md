# IAL's Pizza

Software gestionale web per le comande ai tavoli di un ristorante, sviluppato in **C#**.

## Compatibilità

Il progetto supporta:

- **.NET 10**
- **MS SQL Server 2025**
- **Browser web moderni** (Chrome, Safari, Edge) con supporto ai WebSocket

## Requisiti di sistema

Per l'utilizzo in produzione, l'infrastruttura richiede:

- **PC Server:** 1 postazione sempre accesa nella rete locale con indirizzo IP statico, dedicata a ospitare l'applicazione e il database.
- **Dispositivi Client:** almeno 1 tablet o smartphone con browser aggiornato per il personale di sala e cucina.
- **Rete Locale:** copertura Wi-Fi stabile in tutta l'area operativa, configurata per consentire ai client di raggiungere il server.

## Interfaccia utente

- **Design Responsive:** il layout si adatta automaticamente alle diverse risoluzioni, garantendo una fruizione ottimale sia su smartphone e tablet sia su schermi desktop fino al Full HD (`1920x1080` pixel).
- **Ottimizzazione Touch:** ad eccezione delle aree di configurazione, i controlli sono dimensionati per l'uso rapido su schermi touch.
- **Tema Chiaro e Scuro:** l'utente può passare liberamente dalla modalità chiara a quella scura per adattare la visibilità alle condizioni di luce della sala.

## Sezioni dell'applicazione

- **Dashboard**
  - Riepilogo in tempo reale dell'attività: ordini aperti, tavoli occupati, portate in lavorazione e portate da servire.
  - Elenco sintetico degli ordini recenti.
  - Menu di navigazione rapida.
- **Ordini**
  - Lista degli ordini in corso ordinati dal più recente.
  - Filtri rapidi per stato: *Tutti / In attesa / In preparazione / Da servire / Servito*.
  - Accesso alla schermata di dettaglio selezionando un singolo ordine.
- **Tavoli**
  - Vista a schede (*cards*) per monitorare lo stato della sala con filtri (*Tutti / Liberi / Occupati*).
  - Click su tavolo **Libero**: avvia la creazione di un nuovo ordine.
  - Click su tavolo **Occupato**: apre il dettaglio dell'ordine attivo su quel tavolo.
- **Menù (Configurazione)**
  - Catalogo a schede dei piatti e prodotti disponibili con descrizione, ingredienti, prezzo e disponibilità.
  - Finestre modali (*popup*) per l'inserimento di nuovi prodotti e la modifica di quelli esistenti.

## Flusso operativo

1. Il personale di sala assegna un tavolo libero al cliente dalla sezione **Tavoli**.
2. Il sistema crea automaticamente un ordine aperto e imposta il tavolo su **Occupato**.
3. L'addetto inserisce le portate richieste; l'ordine assume lo stato **In attesa**.
4. La cucina visualizza la comanda e avvia la lavorazione (**In preparazione**).
5. A preparazione ultimata, la cucina segnala che il piatto è pronto (**Da servire**).
6. Il personale di sala consegna il piatto al tavolo (**Servito**).
7. Al termine del pasto viene registrato il pagamento: l'ordine viene chiuso e il tavolo torna **Libero**.

### Logica di calcolo dello stato dell'ordine

Lo stato generale dell'ordine viene determinato automaticamente in base allo stato delle singole portate che lo compongono, secondo questa priorità:

1. **Da servire:** se c'è almeno una portata pronta per la consegna.
2. **In preparazione:** se non ci sono portate da servire, ma almeno una è in lavorazione.
3. **In attesa:** se tutte le portate sono ancora in coda.
4. **Servito:** quando tutte le portate dell'ordine sono state consegnate.

## Legenda degli stati

| Stato | Descrizione |
| :--- | :--- |
| **In attesa** | Ordine inserito dal personale di sala, in coda per la cucina. |
| **In preparazione** | La cucina ha preso in carico e sta preparando le portate. |
| **Da servire** | Piatti pronti al pass, in attesa di essere portati al tavolo. |
| **Servito** | Tutte le portate sono state consegnate al cliente. |
| **Annullato** | Ordine o portata annullati su richiesta/rifiuto del cliente. |
| **Chiuso** | Ordine saldato e archiviato (libera il tavolo). |

## Schermate di esempio

### Dashboard (Tema chiaro)
![Dashboard Light](docs/dashboard_desktop_light.png)

### Dashboard (Tema scuro)
![Dashboard Dark](docs/dashboard_desktop_dark.png)

### Gestione Ordini
![Ordini](docs/ordini_desktop_light.png)

### Dettaglio Ordine
![Dettaglio ordine](docs/ordine_dettaglio_light.png)

### Gestione Tavoli
![Tavoli](docs/tavoli_desktop_light.png)

### Gestione Menù
![Menù](docs/menu_desktop_light.png)

### Modifica Prodotto
![Modifica piatto](docs/menu_prodotti_modifica_light.png)

## Database

![Schema del database](docs/schema_tabelle.png)

Gli script SQL per la creazione del database e delle relative tabelle sono disponibili nella cartella `dataset/`.