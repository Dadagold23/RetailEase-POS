<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl"
>
     <xsl:output method="text" indent="yes"/>
  
    <xsl:template match="NewDataSet">!TRNS	TRNSID	TRNSTYPE	DATE	ACCNT	NAME	CLASS	AMOUNT	DOCNUM	MEMO	CLEAR	TOPRINT	NAMEISTAXABLE	ADDR1	ADDR2	ADDR3	ADDR4	ADDR5	DUEDATE	TERMS	PAID	PAYMETH	SHIPVIA	SHIPDATE	OTHER1	REP	FOB	PONUM	INVTITLE	INVMEMO	SADDR1	SADDR2	SADDR3	SADDR4	SADDR5	PAYITEM	YEARTODATE	WAGEBASE	EXTRA	TOSEND	ISAJE
!SPL	SPLID	TRNSTYPE	DATE	ACCNT	NAME	CLASS	AMOUNT	DOCNUM	MEMO	CLEAR	QNTY	PRICE	INVITEM	PAYMETH	TAXABLE	VALADJ	REIMBEXP	SERVICEDATE	OTHER2	OTHER3	PAYITEM	YEARTODATE	WAGEBASE	EXTRA																
!ENDTRNS<xsl:apply-templates select="//Table"/></xsl:template>


 <xsl:template match='Table' >

   <xsl:if test="(./MynextepFee + ./SoftwareMaintenanceFee + ./SoftwareSubscriptionFee + ./HardwareMaintenanceFee + ./OnlineOrderingFee) > 0">
     <xsl:if test="(./MynextepFee) > 0">
TRNS<xsl:call-template name='mynextepfeedeferred' />
     </xsl:if>
     <xsl:if test="(./SoftwareSubscriptionFee) > 0">
       <xsl:if test="0 >= (./MynextepFee)">
TRNS</xsl:if>
       <xsl:if test="(./MynextepFee) > 0">
SPL</xsl:if>
       <xsl:call-template name='SoftwareSubscriptionFeedeferred' />
     </xsl:if>
     <xsl:if test="(./OnlineOrderingFee) > 0">
        <xsl:if test="0 >= (./MynextepFee + ./SoftwareSubscriptionFee)">
TRNS</xsl:if>
       <xsl:if test="(./MynextepFee + ./SoftwareSubscriptionFee) > 0">
SPL</xsl:if>
      <xsl:call-template name='OnlineOrderingFeedeferred' />
     </xsl:if>
     <xsl:if test="(./SoftwareMaintenanceFee) > 0">
       <xsl:if test="0 >= (./MynextepFee + ./SoftwareSubscriptionFee + ./OnlineOrderingFee)">
TRNS</xsl:if>
       <xsl:if test="(./MynextepFee + ./SoftwareSubscriptionFee + ./OnlineOrderingFee) > 0">
SPL</xsl:if>
      <xsl:call-template name='SoftwareMaintenanceFeedeferred' />
     </xsl:if>
     <xsl:if test="(./HardwareMaintenanceFee) > 0">
       <xsl:if test="0 >= (./MynextepFee + ./SoftwareSubscriptionFee + ./OnlineOrderingFee + ./SoftwareMaintenanceFee)">
TRNS</xsl:if>
       <xsl:if test="(./MynextepFee + ./SoftwareSubscriptionFee + ./OnlineOrderingFee + ./SoftwareMaintenanceFee) > 0">
SPL</xsl:if>
        <xsl:call-template name='HardwareMaintenanceFeedeferred' />
     </xsl:if>
     <xsl:if test="(./MynextepFee) > 0">
SPL<xsl:call-template name='mynextepfeerecurring' />
     </xsl:if>
     <xsl:if test="(./SoftwareSubscriptionFee) > 0">
SPL<xsl:call-template name='SoftwareSubscriptionFeerecurring' />
     </xsl:if>
     <xsl:if test="(./OnlineOrderingFee) > 0">
SPL<xsl:call-template name='OnlineOrderingFeerecurring' />
     </xsl:if>
     <xsl:if test="(./SoftwareMaintenanceFee) > 0">
SPL<xsl:call-template name='SoftwareMaintenanceFeerecurring' />
     </xsl:if>
     <xsl:if test="(./HardwareMaintenanceFee) > 0">
SPL<xsl:call-template name='HardwareMaintenanceFeerecurring' />
     </xsl:if>
ENDTRNS<xsl:text>&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;</xsl:text>
   </xsl:if>
</xsl:template>

  <xsl:template name='mynextepfeedeferred'>
    <xsl:text>&#x9;1&#x9;GENERAL JOURNAL&#x9;</xsl:text>
    <xsl:value-of select='./journaldate'/>
    <xsl:text>&#x9;Deferred Revenue:mynextep</xsl:text><xsl:call-template name='AccountName' />
    <xsl:value-of select="format-number(./MynextepFee, '##0.00')"/>
    <xsl:call-template name='EndingChars' />    
  </xsl:template>

  <xsl:template name='mynextepfeerecurring'>
    <xsl:text>&#x9;6&#x9;GENERAL JOURNAL&#x9;</xsl:text>
    <xsl:value-of select='./journaldate'/>
    <xsl:text>&#x9;Recurring Revenue:mynextep</xsl:text><xsl:call-template name='AccountName' /><xsl:text>-</xsl:text>
    <xsl:value-of select="format-number(./MynextepFee, '##0.00')"/>
    <xsl:call-template name='EndingChars' />
  </xsl:template>


  <xsl:template name='SoftwareSubscriptionFeedeferred'>
    <xsl:text>&#x9;2&#x9;GENERAL JOURNAL&#x9;</xsl:text>
    <xsl:value-of select='./journaldate'/>
    <xsl:text>&#x9;Deferred Revenue:Software Subscription</xsl:text><xsl:call-template name='AccountName' />
    <xsl:value-of select="format-number(./SoftwareSubscriptionFee, '##0.00')"/>
    <xsl:call-template name='EndingChars' />
  </xsl:template>

  <xsl:template name='SoftwareSubscriptionFeerecurring'>
    <xsl:text>&#x9;7&#x9;GENERAL JOURNAL&#x9;</xsl:text>
    <xsl:value-of select='./journaldate'/>
    <xsl:text>&#x9;Recurring Revenue:Software Subscription</xsl:text><xsl:call-template name='AccountName' /><xsl:text>-</xsl:text>
    <xsl:value-of select="format-number(./SoftwareSubscriptionFee, '##0.00')"/>
    <xsl:call-template name='EndingChars' />
  </xsl:template>


  <xsl:template name='OnlineOrderingFeedeferred'>
    <xsl:text>&#x9;3&#x9;GENERAL JOURNAL&#x9;</xsl:text>
    <xsl:value-of select='./journaldate'/>
    <xsl:text>&#x9;Deferred Revenue:Online Ordering</xsl:text><xsl:call-template name='AccountName' />
    <xsl:value-of select="format-number(./OnlineOrderingFee, '##0.00')"/>
    <xsl:call-template name='EndingChars' />
  </xsl:template>

  <xsl:template name='OnlineOrderingFeerecurring'>
    <xsl:text>&#x9;8&#x9;GENERAL JOURNAL&#x9;</xsl:text>
    <xsl:value-of select='./journaldate'/>
    <xsl:text>&#x9;Recurring Revenue:Online Ordering</xsl:text><xsl:call-template name='AccountName' /><xsl:text>-</xsl:text>
    <xsl:value-of select="format-number(./OnlineOrderingFee, '##0.00')"/>
    <xsl:call-template name='EndingChars' />
  </xsl:template>

  <xsl:template name='SoftwareMaintenanceFeedeferred'>
    <xsl:text>&#x9;4&#x9;GENERAL JOURNAL&#x9;</xsl:text>
    <xsl:value-of select='./journaldate'/>
    <xsl:text>&#x9;Deferred Revenue:Software Maintenance</xsl:text><xsl:call-template name='AccountName' />
    <xsl:value-of select="format-number(./SoftwareMaintenanceFee, '##0.00')"/>
    <xsl:call-template name='EndingChars' />
  </xsl:template>

  <xsl:template name='SoftwareMaintenanceFeerecurring'>
    <xsl:text>&#x9;9&#x9;GENERAL JOURNAL&#x9;</xsl:text>
    <xsl:value-of select='./journaldate'/>
    <xsl:text>&#x9;Recurring Revenue:Software Maintenance</xsl:text><xsl:call-template name='AccountName' /><xsl:text>-</xsl:text>
    <xsl:value-of select="format-number(./SoftwareMaintenanceFee, '##0.00')"/>
    <xsl:call-template name='EndingChars' />
  </xsl:template>

  <xsl:template name='HardwareMaintenanceFeedeferred'>
    <xsl:text>&#x9;5&#x9;GENERAL JOURNAL&#x9;</xsl:text>
    <xsl:value-of select='./journaldate'/>
    <xsl:text>&#x9;Deferred Revenue:Hardware Maintenance</xsl:text><xsl:call-template name='AccountName' />
    <xsl:value-of select="format-number(./HardwareMaintenanceFee, '##0.00')"/>
    <xsl:call-template name='EndingChars' />
  </xsl:template>

  <xsl:template name='HardwareMaintenanceFeerecurring'>
    <xsl:text>&#x9;10&#x9;GENERAL JOURNAL&#x9;</xsl:text>
    <xsl:value-of select='./journaldate'/>
    <xsl:text>&#x9;Recurring Revenue:Hardware Maintenance</xsl:text><xsl:call-template name='AccountName' /><xsl:text>-</xsl:text>
    <xsl:value-of select="format-number(./HardwareMaintenanceFee, '##0.00')"/>
    <xsl:call-template name='EndingChars' />
  </xsl:template>

  <xsl:template name='AccountName'>
    <xsl:text>&#x9;</xsl:text>
    <xsl:value-of select='./QuickBooksId'/>
    <xsl:text>&#x9;</xsl:text>
    <xsl:text>&#x9;</xsl:text>
  </xsl:template>
  
  <xsl:template name='EndingChars'>
    <xsl:text>&#x9;</xsl:text>
    <xsl:value-of select='./StatementOfWork'/>
    <xsl:text>&#x9;&#x9;N&#x9;N&#x9;N&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;N&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;N&#x9;N</xsl:text>
  </xsl:template>
  
</xsl:stylesheet>

