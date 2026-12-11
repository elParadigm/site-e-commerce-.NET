# 13. Fonctionnalité spéciale : la Tirelire

## L'idée

Beaucoup de clients ne peuvent pas payer un produit cher en une seule fois. La **Tirelire** permet d'acheter un produit en plusieurs petits versements, seul ou avec l'aide de ses proches (famille, amis) grâce à un lien de partage.

## Parcours utilisateur

1. Sur la page d'un produit, le client connecté clique sur **Ouvrir une tirelire** et saisit son adresse de livraison.
2. Il ajoute de l'argent quand il le souhaite (boutons +10, +20, +50, +100 TND ou montant libre). Le paiement est simulé, comme pour le paiement du panier.
3. Il partage le lien `/Tirelire/Participer/{code}`. Toute personne connectée peut verser de l'argent et laisser un petit message.
4. La barre de progression affiche l'avancement et un repère à 30 %.
5. Quand la tirelire est pleine, la commande apparaît automatiquement dans **Mes commandes**.

## Règles métier

| Règle | Où dans le code |
|---|---|
| Le prix est **figé** à l'ouverture (`TargetAmount`) : une hausse de prix ne pénalise pas le client. | `TirelireController.Create` |
| Un versement ne peut pas dépasser le montant restant. | `TirelireController.Contribute` |
| À **30 %** épargnés, un exemplaire est **retiré du stock et réservé** (`IsStockReserved`). | `TirelireController.Contribute` |
| Si le produit est en rupture au moment de réserver, le versement est refusé. | `TirelireController.Contribute` |
| À **100 %**, une `Order` est **créée automatiquement**, sans retirer le stock une seconde fois. | `TirelireController.CreateOrderAsync` |
| En cas d'**annulation**, l'exemplaire réservé retourne en stock et l'argent est remboursé (simulé). | `TirelireController.Cancel` |
| Un client ne peut avoir qu'une seule tirelire en cours par produit. | `TirelireController.Create` |
| Seul le propriétaire peut gérer ou annuler sa tirelire. | Filtre `UserId` dans `Details` et `Cancel` |

Les étapes « versement + réservation + création de la commande » sont enregistrées dans une **transaction** : soit tout est enregistré, soit rien ne l'est.

## Modèle de données

Deux nouvelles entités ont été ajoutées :

- `PiggyBank` (table `PiggyBanks`) : `ShareCode` (unique), `UserId`, `OwnerName`, `ShippingAddress`, `ProductId` → `Products`, `TargetAmount`, `SavedAmount`, `Status` (`Active`, `Completed`, `Cancelled`), `IsStockReserved`, `OrderId`, `CreatedAt`.
- `Contribution` (table `Contributions`) : `PiggyBankId` → `PiggyBanks` (suppression en cascade), `ContributorName`, `Amount`, `Message`, `CreatedAt`.

Relations :

- Un `Product` peut avoir plusieurs `PiggyBank` (suppression restreinte : on ne peut pas supprimer un produit lié à une tirelire).
- Une `PiggyBank` possède plusieurs `Contribution`.

`RemainingAmount`, `ProgressPercent`, `ReservationAmount` et `StatusLabel` sont des **propriétés calculées** : elles n'ont pas de colonne en base de données.

La migration correspondante est `Data/Migrations/20261211220000_AddPiggyBanks.cs`. Elle est appliquée automatiquement au démarrage en mode développement.

## Fichiers

- `Models/PiggyBank.cs`, `Models/Contribution.cs`
- `ViewModels/PiggyBankViewModel.cs`
- `Controllers/TirelireController.cs`
- `Views/Tirelire/` : `Index`, `Create`, `Details`, `Participer`, `_PiggyBankSummary`, `_Messages`
- `Views/Admin/Tirelires.cshtml` : suivi des tirelires et du stock réservé pour l'administrateur

## Scénario de démonstration

1. Connectez-vous avec `demo@studystore.local` / `DevUser123!`.
2. Ouvrez **Student Laptop** puis **Ouvrir une tirelire**.
3. Versez 100 TND, puis 200 TND : au-delà de 270 TND (30 %), le badge **Exemplaire réservé** apparaît et le stock du produit diminue de 1.
4. Copiez le lien de partage, déconnectez-vous, connectez-vous avec `admin@studystore.local` / `DevAdmin123!`, ouvrez le lien et versez un montant avec un message.
5. Dans **Administration → Voir les tirelires**, montrez la tirelire en cours et le stock réservé.
6. Revenez sur le compte démo et complétez la tirelire : la commande apparaît dans **Mes commandes** avec le paiement « Payé par tirelire ».
