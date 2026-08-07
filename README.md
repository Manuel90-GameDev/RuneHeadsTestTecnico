# RuneHeadsTestTecnico

Mini‑gioco sviluppato in Unity, composto da tre scene principali:
- HomeScene: mostra il miglior punteggio ottenuto finora e permette di iniziare una nuova partita.
- GameScene: il giocatore si muove in un’arena, raccoglie gemme che appaiono nel tempo e accumula punti fino allo scadere del timer.
- ResultsScene: mostra il punteggio appena ottenuto, il record salvato e indica se è stato raggiunto un nuovo record.

Il progetto include persistenza dei dati tramite PlayerPrefs, gestione dello stato di gioco tramite GameManager, e un sistema di spawn delle gemme.


# SCELTE PRINCIPALI DI ARCHITETTURA

1) GameManager centralizzato (Singleton + DontDestroyOnLoad)
Il GameManager gestisce:
- punteggio corrente
- record salvato
- durata del timer
- stato della partita
- persistenza dei dati tramite PlayerPrefs
È stato posizionato nella HomeScene per garantire che esista prima di qualsiasi altra scena.

2) CanvasManager dedicati per ogni scena
Ogni scena ha un gestore UI indipendente:
- CanvasManagerHome: Mostra il record salvato e permette di iniziare una nuova partita.
- CanvasManagerGame: Gestisce timer, score live, pannello di timeout e transizione alla scena dei risultati.
- CanvasManagerResult: Mostra punteggio finale, record e messaggio “Nuovo record”.

3) Movimento del player camera‑relative (New Input System)
Il movimento è basato sulla direzione della camera, per un feeling più naturale e intuitivo.

4) Sistema di spawn delle gemme
- SpawnManager con lista di spawnpoint
- coroutine per spawn a intervalli regolari
- autodistruzione delle gemme dopo alcuni secondi
- collisione gestita dalla gemma che notifica il GameManager

5) Timer con Coroutine
Il timer è gestito nel CanvasManagerGame:
- decremento del tempo
- aggiornamento UI
- chiamata a EndGame() allo scadere


# COSE CHE AGGIUSTEREU E MIGLIOREREI CON PIU' TEMPO

1) Refactor generale
- introdurre eventi (OnScoreChanged, OnGameEnded)
- rimuovere setter pubblici non necessari
- migliorare la separazione tra logica e UI
- uniformare naming convention e struttura dei file

2) Movimento del player più avanzato
- smoothing del movimento
- coyote time e jump buffering per un salto più naturale

3) UI più curata
- layout più moderno
- animazioni UI
- feedback visivi per raccolta gemme e fine partita
- implementazione del nuovo input system

4) Sistema di spawn più intelligente
- spawn con controllo distanza dal player
- controllo se in uno spawn point è già presente una gemma
- spawn progressivo (più gemme nel tempo)
- effetti visivi per la comparsa delle gemme