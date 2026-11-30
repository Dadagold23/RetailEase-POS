<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
  <!--Yes this should be tabbed as it is, it's either this or everything on one line with &#13; before the 2nd and third !... for reference, &#x9; = tab and &#13; = carridge return (&#10; = new line)-->
    <xsl:output method="html" indent="yes"/>
    <xsl:template match="NewDataSet">!TRNS&#x9;TRNSID&#x9;TRNSTYPE&#x9;DATE&#x9;ACCNT&#x9;NAME&#x9;CLASS&#x9;AMOUNT&#x9;DOCNUM
!SPL&#x9;SPLID&#x9;TRNSTYPE&#x9;DATE&#x9;ACCNT&#x9;NAME&#x9;CLASS&#x9;AMOUNT&#x9;DOCNUM
!<xsl:apply-templates select="//Table"/>ENDTRNS&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;</xsl:template>

  <xsl:template match='Table' >
    <xsl:if test="(./Id) = 1">ENDTRNS&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#x9;&#13;TRNS</xsl:if>
    <xsl:if test="(./Id) > 1">SPL</xsl:if>
    <xsl:call-template name='Row' />
    <xsl:text>&#13;</xsl:text>
  </xsl:template>

  <xsl:template name='Row'>
    <xsl:text>&#x9;</xsl:text>
    <xsl:value-of select='./Id'/>
    <xsl:text>&#x9;</xsl:text>
    <xsl:value-of select='./TRNSTYPE'/>
    <xsl:text>&#x9;</xsl:text>
    <xsl:value-of select='./Date'/>
    <xsl:text>&#x9;</xsl:text>
    <xsl:value-of select='./AccountName'/>
    <xsl:text>&#x9;</xsl:text>
    <xsl:value-of select='./Name'/>
    <xsl:text>&#x9;</xsl:text>
    <!--Value for the CLASS column, currently no value-->
    <xsl:text>&#x9;</xsl:text>
    <xsl:value-of select="format-number(./Data, '##0.00')"/>
    <xsl:text>&#x9;</xsl:text>
    <!--Value for the DOCNUM column, currently no value-->
  </xsl:template>
  
</xsl:stylesheet>

