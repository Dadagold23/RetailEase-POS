CREATE OR ALTER PROCEDURE [dbo].[Orders_GetOrder]      
 @OrderId varchar(128)      
AS      
--2009-12-23 JMM - Added Discount      
--2014-12-02 MWP Added join to OrdersXML for references to Receipt and CompleteOrder      
--2016-06-06 MM  added ordernumber in select statement to retun in dataset      
--2016-11-29 ZED Added Join to new PaymentTypeLocation table to display Descriptions by Location      
--2021-03-23 MS added o.Locker for story 33116      
--2021-09-24 SN added properties for remote void check      
--2022-08-17 N. Luft updated IsVoidable check to use @OrderUsedForVoid and @OrderUsedForRefund values.
DECLARE @HasCashTender bit = 0, @OrderintID int, @VoidOrderIntID Int = 0    
DECLARE @OrderUsedForVoid bit = 0
DECLARE @OrderUsedForRefund bit = 0

Select @OrderintID = OrderIntID from Orders where OrderID = @OrderID    
IF EXISTS(SELECT TOP 1 OrderTenderIntId FROM OrderTender  WHERE OrderId = @OrderId AND PaymentTypeId = 2)      
SET @HasCashTender = 1      
    
SELECT TOP 1 @VoidOrderIntID = o2.OrderIntId  FROM Orders o2  WHERE VoidOrderId = @OrderId and IsVoid = 1     
If ISNULL(@VoidOrderIntID,0) = 0    
SELECT TOP 1 @VoidOrderIntID = o2.OrderIntId  FROM Orders o2  WHERE RefundOrderId = @OrderId AND IsRefund = 1    
    
IF EXISTS (SELECT * FROM Orders o2  WHERE VoidOrderId = @OrderId and IsVoid = 1)
BEGIN
	SET @OrderUsedForVoid = 1
END

IF EXISTS (SELECT * FROM Orders o2  WHERE RefundOrderId = @OrderId and IsRefund = 1)
BEGIN
	SET @OrderUsedForRefund = 1
END
    
SELECT o.OrderId,      
LocationOrderId,      
OrderNumber,      
FulfillmentDate,      
(SubTotal + ISNULL(SalesTax, 0) + ISNULL(SalesTax2, 0) + ISNULL(Tip, 0 ) + ISNULL(DeliveryFee, 0)  - ISNULL(Discount, 0)) As Total,      
PaymentType,       
[Status],      
CardType,      
ox.Receipt,      
--dbo.GetOrderPaymentText(o.OrderId, o.LocationId, o.PaymentType) as 'PaymentTypeDescription',      
'Test' as 'PaymentTypeDescription',    
o.OrderIntId,      
o.LocationId,      
o.Locker,      
o.IsVoid,      
o.Origin,      
o.VoidOrderId,      
o.LocationOrderId,      
CASE WHEN(@OrderUsedForVoid = 0 AND @OrderUsedForRefund = 0 AND o.RefundOrderId IS NULL AND o.VoidOrderId IS NULL AND  @HasCashTender = 0 AND o.IsRefund = 0 AND o.IsVoid = 0)       
    THEN 1      
    ELSE 0       
END AS 'IsVoidable'      
,@VoidOrderIntID  as OrderIntId    
FROM Orders o      
LEFT JOIN OrdersXML ox on ox.OrderIntId = o.OrderIntId      
LEFT JOIN CreditCardLog ccl ON o.CreditCardLogId = ccl.CreditCardLogId      
LEFT JOIN PaymentType pt ON pt.PaymentTypeId = o.PaymentType      
--LEFT JOIN (SELECT TOP 1 o2.OrderIntId  FROM Orders o2      
--            WHERE VoidOrderId = @OrderId OR RefundOrderId = @OrderId) v on v.OrderintId = o.OrderintId      
WHERE o.OrderIntId = @OrderintID  