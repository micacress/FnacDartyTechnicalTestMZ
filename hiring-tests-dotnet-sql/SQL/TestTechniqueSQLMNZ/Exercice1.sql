------------------------------------------------Exercice1----------------------------------------------

-- Sélection des données de vente quotidiennes
SELECT 
    CAST(o.CreatedAt AS DATE) AS SaleDate,  -- Date des ventes
    COUNT(DISTINCT o.Id) AS NbCommandes,      -- Nombre de commandes
    CAST(SUM(o.TotalAmount) AS INT) AS CA,       -- Chiffre d'affaires total
    CASE 
        WHEN COUNT(DISTINCT o.Id) > 0 THEN CAST(SUM(o.TotalAmount) AS INT) / COUNT(DISTINCT o.Id)  -- Panier moyen
        ELSE 0 
    END AS PanierMoyen,
    -- Produit le plus vendu et quantité
    (SELECT TOP 1 
        oi.ProductId -- ID du produit
     FROM 
        dbo.OrderItem oi
     JOIN 
        dbo.[Order] o2 ON oi.OrderId = o2.Id
     WHERE 
        o2.Status = N'Completed' 
        AND CAST(o2.CreatedAt AS DATE) = CAST(o.CreatedAt AS DATE)  -- Filtrer par date
     GROUP BY 
        oi.ProductId
     ORDER BY 
        SUM(oi.Quantity) DESC) AS ProductId,
    (SELECT TOP 1 
        SUM(oi.Quantity) -- Quantité vendue pour le produit le plus vendu
     FROM 
        dbo.OrderItem oi
     JOIN 
        dbo.[Order] o2 ON oi.OrderId = o2.Id
     WHERE 
        o2.Status = N'Completed' 
        AND CAST(o2.CreatedAt AS DATE) = CAST(o.CreatedAt AS DATE)  -- Filtrer par date
     GROUP BY 
        oi.ProductId
     ORDER BY 
        SUM(oi.Quantity) DESC) AS PdtLePlusVenduEnQte
FROM 
    dbo.[Order] o
WHERE 
    o.Status = N'Completed'                   -- Filtrer uniquement les commandes complètes
    AND o.CreatedAt BETWEEN '2026-06-01' AND '2026-06-10'  -- Filtrer par date
GROUP BY 
    CAST(o.CreatedAt AS DATE)                 -- Grouper par date
ORDER BY 
    SaleDate;  -- Trier par date