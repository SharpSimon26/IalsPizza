# Progetto IAL's Pizza

Progetto per la realizzazione di un software di gestione ordini ai tavoli per un ristorante, scritto in C#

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

## Schema delle tabelle

![Schema](docs/schema_tabelle.png)

Gli script sql di creazione database e tabelle si trovano nella cartella `dataset`

