----------------------------Exercice2------------------------------------------------------------

----1. Identifiez au moins deux problèmes dans cette requête.

--PB1 : La gestion des NULL dans le JOIN. Si un client n'a pas passé de commande il ne sera pas inclus dans le résultat
--PB2 : Présence YEAR() dans le Where qui empêche l'utilisation d'index sur la colonne date. On doit parcourir chaque ligne avant de filtrer
--PB3 : Pas de gestion des users pouvant avoir le même email.

----2. Proposez une version corrigée.
SELECT 
    c.Email,
    COUNT(o.Id) AS NbOrders
FROM 
    Customer c
LEFT JOIN 
    [Order] o ON o.CustomerId = c.Id
WHERE 
    o.CreatedAt >= DATEADD(YEAR, DATEDIFF(YEAR, 0, GETDATE()), 0)  -- Début de l'année
    AND o.CreatedAt < DATEADD(YEAR, DATEDIFF(YEAR, 0, GETDATE()) + 1, 0)  -- Début de l'année suivante
GROUP BY 
   c.Id, c.Email -----Group par ID pour éviter les doublons d'Email
ORDER BY 
    NbOrders DESC;


------3. Expliquez les impacts possibles en production.
 --IMP1 : problème de performance de performance lié à la non-utlisation des index sur la colonne Date
 --IMP2 : Comptage incorrect avec le JOIN et les doublons sur les emails
