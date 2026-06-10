# Esercizio: Refactoring orientato a testabilita e manutenibilita

## Contesto
Hai un'app console che applica sconti ai saldi di account bancari in base al tipo di account.

La versione iniziale contiene logica accoppiata e poco estendibile.
L'obiettivo e migliorare il design senza cambiare il comportamento funzionale osservabile.

## Obiettivo
Refattorizzare il codice per:

1. rendere il dominio facilmente unit-testabile;
2. rispettare il principio **Open/Closed**;
3. disaccoppiare le dipendenze tra componenti applicativi;
4. permettere l'estensione delle regole di sconto senza modificare il nucleo del servizio;
5. configurare dall'esterno l'insieme delle regole disponibili.

## Requisiti funzionali
- Ogni `AccountType` ha una percentuale di sconto diversa.
- L'applicazione deve produrre:
  - saldo originale,
  - percentuale di sconto applicata,
  - importo dello sconto,
  - nuovo saldo.

## Vincoli di progettazione
- Evitare una soluzione monolitica con branching centralizzato nel servizio principale.
- Separare chiaramente responsabilita di:
  - calcolo dello sconto,
  - selezione della regola di calcolo,
  - orchestrazione applicativa.
- Le dipendenze devono essere astratte tramite contratti.
- Le regole di sconto devono essere componibili e passate al componente applicativo in fase di costruzione.
- Aggiungere un nuovo tipo di conto non deve richiedere modifiche invasive del codice esistente.

## Consegna minima
Implementare:

- contratti (interfacce) per i componenti core;
- modelli dati utili a preservare tutte le informazioni del calcolo;
- implementazione concreta delle regole correnti;
- composizione finale nel `Program.cs` con configurazione esterna delle regole.

## Criteri di valutazione
- Correttezza del calcolo sconti
- Qualita del design (responsabilita separate)
- Aderenza a Open/Closed
- Facilita di unit test
- Leggibilita e manutenibilita del codice

## Esecuzione
Dalla root della solution:

```powershell
cd .\Swottcher
dotnet run
```

Oppure dal folder del progetto:

```powershell
cd .\Swottcher\Swottcher
dotnet run
```
