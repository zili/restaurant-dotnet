# Restaurant client/serveur (.NET 10)

Simulation d'un restaurant en TCP : le serveur détient le menu, le client passe commande et reçoit l'addition.

## Structure

```
Restaurant.sln
Server/   Restaurant.Server  (TcpListener, port 5051)
Client/   Restaurant.Client  (TcpClient)
```

## Commandes

Compiler la solution :

```bash
dotnet build Restaurant.sln
```

Lancer le serveur (terminal 1) :

```bash
dotnet run --project Server
```

Lancer le client (terminal 2) :

```bash
dotnet run --project Client
```

Arrêter le serveur : `Ctrl+C`.

## Utilisation du client

1. Le client affiche le menu.
2. Saisir une commande sur une ligne : `id:nombre,id:nombre`, par exemple `1:5,3:2`.
   Plusieurs saisies s'additionnent. Si un élément est invalide, toute la ligne est refusée.
3. Une ligne vide affiche l'addition et ferme la connexion (`STOP`).

## Menu

| id | plat      | prix |
|----|-----------|------|
| 1  | Café      | 10   |
| 2  | Thé       | 12   |
| 3  | Croissant | 8    |

## Protocole (texte, une ligne par message)

| Client → Serveur      | Serveur → Client                                              |
|-----------------------|---------------------------------------------------------------|
| `MENU?`               | `MENU id;plat;prix` (une ligne par plat), puis `MENU END`     |
| `COMMANDE 1:5,3:2`    | `OK Café x5, Croissant x2` ou `ERREUR commande invalide ...`  |
| `ADDITION`            | `LIGNE plat;nombre;sous-total` (par plat), puis `TOTAL x`     |
| `STOP`                | `BYE`                                                         |

## Licence

MIT, voir [LICENSE](LICENSE).

## Présentation

Support de cours (énoncé, diagramme de séquence, correction) : sources du deck dans [presentation/](presentation/) (`deck.json`, `deck.css`, une diapositive HTML par fichier dans `slides/`).
