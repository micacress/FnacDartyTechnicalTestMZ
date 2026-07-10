# Test technique SQL

## Durée maximale

45 minutes.


## Objectif du test

Ce test vise à évaluer votre capacité à :

* comprendre un modèle métier simple de commandes client ;
* écrire des requêtes SQL lisibles, correctes et maintenables ;
* raisonner sur les performances SQL dans un contexte à forte volumétrie ;
* identifier les risques d’un script de déploiement SQL en production ;
* proposer des améliorations pragmatiques compatibles avec une démarche CI/CD.

Le test est prévu pour SQL Server.

Un fichier `setup.sql` est fourni pour créer la structure de base et charger un jeu de données de test.

Livrable attendu : une archive ZIP contenant un script SQL par exercice, annoté, incluant les réponses aux questions.

---

## Contexte métier

Vous travaillez dans une feature team e-commerce manipulant des commandes client.

Le modèle simplifié contient :

* des clients ;
* des commandes ;
* des lignes de commande ;
* des produits.

Les commandes peuvent être nombreuses et les requêtes d’analyse sont régulièrement exécutées par période.

Pour les exercices, considérez uniquement les commandes dont le statut est `Completed`.

Dans le jeu de données fourni, la période utile est du **2026-06-01** au **2026-06-10**. Certaines journées ne contiennent aucune commande.

---

# Exercice 1 – Requête métier : chiffre d’affaires quotidien et produit le plus vendu

## Objectif

Écrire une requête retournant, pour chaque jour de la période du **2026-06-01** au **2026-06-10** :

* la date ;
* le nombre de commandes ;
* le chiffre d’affaires total ;
* le panier moyen ;
* le produit le plus vendu du jour en quantité ;
* la quantité vendue pour ce produit.

## Contraintes

* Inclure les jours sans commande.
* Trier les résultats par date croissante.
* En cas d’égalité sur le produit le plus vendu, retourner un seul produit de manière déterministe.
* Ne pas compter les commandes dont le statut n’est pas `Completed`.

---

# Exercice 2 – Analyse et optimisation d’une requête existante

On vous fournit la requête suivante :

```sql
SELECT 
    c.Email,
    COUNT(o.Id) AS NbOrders
FROM Customer c
JOIN [Order] o ON o.CustomerId = c.Id
WHERE YEAR(o.CreatedAt) = YEAR(GETDATE())
GROUP BY c.Email
ORDER BY NbOrders DESC;
```

## Questions

1. Identifiez au moins deux problèmes dans cette requête.
2. Proposez une version corrigée.
3. Expliquez les impacts possibles en production.

---

# Exercice 3 – Volumétrie et performance

## Contexte

La table `[Order]` contient plusieurs dizaines de millions de lignes.

Les requêtes les plus fréquentes sont :

* recherche de commandes par période ;
* agrégations par jour, semaine ou mois ;
* recherche des commandes d’un client ;
* jointure entre commandes et lignes de commande.

## Questions

1. Quels index proposeriez-vous sur les tables `[Order]` et `OrderItem` ?
2. Comment optimiseriez-vous les agrégations temporelles récurrentes ?
3. Quelle amélioration de modèle ou d’architecture proposeriez-vous pour tenir la charge ?

---

# Exercice 4 – Lecture critique d’un script de déploiement SQL

Vous devez relire le script suivant avant son passage en production :

```sql
ALTER TABLE [Order]
ADD DiscountAmount DECIMAL(10,2) NOT NULL DEFAULT 0;

UPDATE [Order]
SET DiscountAmount = 0;

ALTER TABLE [Order]
ALTER COLUMN DiscountAmount DECIMAL(10,2) NOT NULL;
```

## Questions

1. Quels sont les risques en production ?
2. Ce script est-il idempotent ? Pourquoi ?
3. Proposez une version améliorée ou une stratégie de déploiement plus sûre.

---

# Bonus – Top clients

Si le temps le permet, écrire une requête retournant les 10 clients ayant le plus dépensé sur la période de test.

La requête doit retourner :

* l’identifiant du client ;
* l’email ;
* le montant total dépensé ;
* le nombre de commandes.



