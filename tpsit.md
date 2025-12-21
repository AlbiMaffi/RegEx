#Classe EsprReg

##Descrizione del progetto
In questo progetto ho versionato con GIT una classe C# che data una espressione regolare e una stringa valida quest'ultima applicando l'espressione regolare  


##Funzionalità principali
La classe `EsprReg` permette di:

- **Memorizzare un’espressione regolare**
- **Modificare l’espressione regolare**
- **Controllare se una stringa rispetta l’espressione**



## Funzionamento
Per controllare la stringa ho usato questo metodo della classe RegEx:

**`Regex.IsMatch()`**

Questo metodo restituisce:
- *true*  se la stringa coincide
- *false* se la stringa non coincide

In base al risultato, il programma stampa a console:
- *"coincidono"*
- *"non coincidono"*



##Versionamento con Git
Il progetto è stato versionato con **Git**, consentendo di:

- Salvare più versioni del codice
- Ripristinare versioni precedenti
- Condividere il progetto su **GitHub**

Questo metodo rende il lavoro più **ordinato**, **sicuro**[^1].



##Domande

- [ ] La classe utilizza correttamente le **espressioni regolari**?
- [ ] È possibile cambiare l’espressione dopo la creazione dell’oggetto?
- [ ] Il progetto è stato correttamente **versionato con Git e pubblicato su GitHub**?

---

## 📝 Note
[^1]: GitHub è una piattaforma online che permette di ospitare repository Git e gestire progetti software.
[^2]: Le espressioni regolari servono per definire modelli di ricerca all’interno delle stringhe.