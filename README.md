# Progetto IAL's Pizza

Progetto per la realizzazione di un software di gestione ordini ai tavoli per un ristorante, scritto in C#, denominato "IAL's Pizza"

## Compatibilità

Il progetto supporta:

- .NET 10
- MS SQL Server 2025
- Browser web moderni (Chrome, Safari, Edge) con supporto ai WebSocket


## Requisiti

Per l'uso in produzione, il sistema necessita di:
- PC Server: 1 postazione sempre accesa e configurata nella rete locale con indirizzo IP statico, in grado di ospitare l'applicazione e il database.
- Dispositivi Client: almeno 1 tablet (o smartphone) dotato di browser web aggiornato per il personale di sala.
- Rete Locale: connessione wireless (Wi-Fi) con copertura stabile in tutta la sala, configurata affinché i dispositivi client possano raggiungere il PC server.
- Interfaccia: il layout è progettato con approccio responsive, ottimizzato per l'utilizzo rapido su schermi touch di dimensioni ridotte (tablet e smartphone).


## Interfaccia

L'interfaccia è dotata di funzionalità "responsive" che le permettono di adattarsi alle diverse risoluzioni e di essere utilizzata tanto su dispositivi mobile quanto su schermi di dimensioni più grandi fino ad una risoluzione massima di 1920x1080 pixel.

### Uso touch

Ad eccezione delle sezioni dedicate alla configurazione, l'interfaccia è ottimizzata per l'uso con schermi touch.

### Tema chiaro e scuro

Al fine di adattarsi meglio a tutte le condizioni di luminosità senza affaticare la vista, sono disponibili 2 temi, chiaro e scuro, liberamente attivabili dall'utente.


## Sezioni

Il sito è composto dalle seguenti sezioni:

- Dashboard 
  - Riepilogo sintetico in tempo reale dell'attività del ristorante
  - Ordini aperti
  - Tavoli occupati
  - Portate in lavorazione
  - Portate da servire
  - Breve elenco ordini recenti
  - Menù di navigazione rapida.
- Ordini
  - Visuale con lista dedicata a tutti gli ordini in corso (più recenti in alto)
  - Tasti per gestire il filtraggio dei risultati in base allo stato di avanzamento (Tutti / In attesa / In preparazione / Da servire / Servito).
  - Selezionando un ordine su questa pagina è possibile accedere alla schermata di dettaglio.
- Tavoli
  - Visuale a tessere (cards) dedicata alla gestione dei tavoli
  - Tasti per gestire il filtraggio dei risultati (Tutti / Liberi / Occupati).
  - Cliccando su una tessera relativa ad un tavolo contrassegnato come "Libero" si accede alla creazione di un nuovo ordine.
  - Cliccando su una tessera relativa ad un tavolo "Occupato" si accede alla schermata di dettaglio dell'ordine relativo.
- Menù (Configurazione)
  - Visuale a tessere dedicata alla gestione del menù
  - Tasto per inserire nuovi piatti mediante una form posta in una finestra a comparsa
  - Ogni tessera corrisponde ad un piatto o altro prodotto servito con breve descrizione, dettagli di ingredienti utilizzati, prezzo e disponibilità.
  - Schermata a comparsa con form per modificare i prodotti inseriti

## Stati dell'Ordine

> In attesa

L'ordine è stato inserito dal personale di sala

> In preparazione

Il personale addetto alla cucina sta preparando quanto ordinato

> Da servire

Il personale addetto alla cucina ha preparato quanto ordinato ed è in attesa del personale di sala

> Servito

Il personale di sala ha servito quanto ordinato al cliente

> Annullato

Qualora il cliente rifiuti quanto ordinato


## Esempio di schermata Dashboard con tema chiaro

![Dashboard](docs/dashboard_desktop_light.png)

## Esempio di schermata Ordini

![Ordini](docs/ordini_desktop_light.png)

## Esempio di schermata Tavoli

![Tavoli](docs/tavoli_desktop_light.png)

## Schema delle tabelle presenti sul database

![Schema](docs/schema_tabelle.png)

Gli script sql di creazione database e tabelle si trovano nella cartella `dataset`
