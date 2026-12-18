USE WearPR3;
GO
SELECT p.Name, p.Type, p.Price, p.OnSale, p.Purchases, v.Letter, v.Number, v.Stock
FROM Products p JOIN Variants v ON p.Id=v.ProductId
ORDER BY p.Id, v.Number;

SELECT o.Id, o.Created, o.Status, c.Login, p.Name, v.Letter, l.Quantity,
       l.UnitPrice, l.Quantity*l.UnitPrice AS LineTotal
FROM Orders o JOIN Customers c ON c.Id=o.CustomerId
JOIN OrderLine l ON l.OrderId=o.Id JOIN Variants v ON v.Id=l.VariantId
JOIN Products p ON p.Id=v.ProductId ORDER BY o.Id DESC;
