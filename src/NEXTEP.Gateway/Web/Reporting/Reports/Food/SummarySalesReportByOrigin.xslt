<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
  <xsl:output method="html" indent="yes"/>
  
  <xsl:template match="NewDataSet" >
    <table class="reportTable" cellpadding="">
      <!-- only select the "Table" children-->
      <xsl:apply-templates select="//Table"/>

      <!-- tet if erroring out, the is tag that the report engine will look for and if found won't show the report to the users-->
      <xsl:if test="count(//Table) = 0">
        _ERROR_OUT_
      </xsl:if>
    </table>
  </xsl:template>

  <!-- Table is the origin data -->
  <xsl:template match='Table' >
    <xsl:if test='preceding-sibling::Table[1]/LocationNumber != ./LocationNumber or position()=1' >
      <!-- show header -->
      <tr class='titleRow'>
        <td  class='textData' colspan='4'>
          <xsl:value-of select='./locationname' />
        </td>
      </tr>
      <tr class='subTitleRow'>
        <td  class='textData' colspan='4'>
          <xsl:text>Weekly Sales by Origin</xsl:text>
        </td>
      </tr>
      <tr class='headerRow'>
        <td class='textData'>Origin</td>
        <td class='numData'>Orders</td>
        <td  class='numData'>Average</td>
        <td class='numData'>Sales</td>
      </tr>
    </xsl:if>
    
    <!-- write out location details -->
    <tr> 
      
    <!-- for styling, do alternate rows for the details  -->
    <xsl:choose>
      <xsl:when test='position() mod 2 = 0'>
        <xsl:attribute name='class'>detailRowAlt</xsl:attribute>
      </xsl:when>
      <xsl:otherwise>
        <xsl:attribute name='class'>detailRow</xsl:attribute>
      </xsl:otherwise>
    </xsl:choose>

    <td  class='textData'>
        <xsl:value-of select='origin' />
      </td>
      <td class='numData'>
        <xsl:value-of select="format-number(./transactions, '###,##0') " />
      </td>
      <td  class='numData'>
        <!-- get the average transaction size, but be sure to not divide by 0 -->
        <xsl:choose>
          <xsl:when test='./transactions > 0'>
            <xsl:text>$</xsl:text>
            <xsl:value-of select="format-number((./sales div ./transactions), '###,##0.00') " />
          </xsl:when>
          <xsl:otherwise>
            <xsl:text>$0.00</xsl:text>
          </xsl:otherwise>
        </xsl:choose>
      </td>
      <td  class='numData'>
        <xsl:text>$</xsl:text>
        <xsl:value-of select="format-number(./sales, '###,##0.00') " />
      </td>
    </tr>

    <xsl:if test='following-sibling::Table[1]/LocationNumber != ./LocationNumber or position()=last()' >
      <!-- store current location number as a var for use later -->
      <xsl:variable name="loc" select="LocationNumber"/>
      
      <!-- show footer -->
      <tr class='footerRow'>
        <td  class='textData'>
          <xsl:text>Sales</xsl:text>
        </td>
        <td  class='numData'>
          <!-- sum all transactions that have the same location number -->
          <xsl:value-of select='sum(../Table[LocationNumber = $loc]/transactions)' />
        </td>
        <td  class='numData'>
          <xsl:choose>
            <xsl:when test='sum(../Table[LocationNumber = $loc]/transactions) > 0'>
              <xsl:text>$</xsl:text>
              <xsl:value-of select="format-number((sum(../Table[LocationNumber = $loc]/sales) div sum(../Table[LocationNumber = $loc]/transactions)), '###,##0.00') " />
            </xsl:when>
            <xsl:otherwise>
              <xsl:text>$0.00</xsl:text>
            </xsl:otherwise>
          </xsl:choose>
        </td>
        <td  class='numData'>
          <!-- sum all sales that have the same location number -->
          <xsl:text>$</xsl:text>
          <xsl:value-of select="format-number(sum(../Table[LocationNumber = $loc]/sales), '###,##0.00') " />
        </td>

      </tr>
      <!-- write out the updsell number for this location -->
      <xsl:apply-templates select="../Table2[LocationNumber = $loc]"/>
      
      
      <!-- write out the daily summary data for this location -->
      <xsl:apply-templates select="../Table1[LocationNumber = $loc]"/>
      
    </xsl:if>
  </xsl:template>
  
  <!-- table2 is the upsell table data-->
  <xsl:template match='Table2' >

    <xsl:variable name="loc" select="LocationNumber"/>

    <tr class='footerRow'>
      <td class='textData'>Upsell Total</td>
      <td colspan="3" class='numData'>
        <xsl:text>$</xsl:text>
        <xsl:value-of select="format-number(./UpsellAmount, '###,##0.00') " />
        <xsl:text> (</xsl:text>

        <xsl:choose>
          <xsl:when test='sum(../Table[LocationNumber = $loc]/sales) > 0'>
            <xsl:value-of select="format-number((./UpsellAmount div sum(../Table[LocationNumber = $loc]/sales)) * 100, '###,##0') " />
          </xsl:when>
          <xsl:otherwise>
            <xsl:text>0</xsl:text>
          </xsl:otherwise>
        </xsl:choose>
        <xsl:text>%)</xsl:text>
      </td>
    </tr>
  </xsl:template>

 <!-- table1 is the daily summary by location -->
 <xsl:template match='Table1' >
   <xsl:variable name="loc" select="LocationNumber"/>
   
   <xsl:if test='preceding-sibling::Table1[1]/LocationNumber != ./LocationNumber or position()=1' >
      <!-- show header -->
      <tr class='subTitleRow'>
        <td  class='textData' colspan='4'>
          <xsl:text>Daily Summary</xsl:text>
        </td>
      </tr>
      <tr class='headerRow'>
        <td class='textData'>Date</td>
        <td class='numData'>Orders</td>
        <td  class='numData'>Average</td>
        <td class='numData'>Sales</td>
      </tr>
    </xsl:if>

    <tr>
      <xsl:choose>
        <xsl:when test='position() mod 2 = 0'>
          <xsl:attribute name='class'>detailRowAlt</xsl:attribute>
        </xsl:when>
        <xsl:otherwise>
          <xsl:attribute name='class'>detailRow</xsl:attribute>
        </xsl:otherwise>
      </xsl:choose>

      <td class='textData'>
        <xsl:value-of select="./Date" />
      </td>
      <td class='numData'>
        <xsl:value-of select="format-number(./Transactions, '###,##0')" />
      </td>
      <td  class='numData'>
        <!-- get the average transaction size, but be sure to not divide by 0 -->
        <xsl:choose>
          <xsl:when test='./Transactions > 0'>
            <xsl:text>$</xsl:text>
            <xsl:value-of select="format-number((./Sales div ./Transactions), '###,##0.00') " />
          </xsl:when>
          <xsl:otherwise>
            <xsl:text>$0.00</xsl:text>
          </xsl:otherwise>
        </xsl:choose>
      </td>
      <td class='numData'>
        <xsl:text>$</xsl:text><xsl:value-of select="format-number(./Sales, '###,##0.00')" />
      </td>
    </tr>

   <!--show the footer for the daily sales section-->
   <xsl:if test='following-sibling::Table1[1]/LocationNumber != ./LocationNumber or position()=last()' >
     <tr class='footerRow'>
       <td  class='textData' style='padding-bottom:20px'>
         <xsl:text>Total</xsl:text>
       </td>
       <td  class='numData'>
         <!-- sum all transactions that have the same location number -->
         <xsl:value-of select='sum(../Table1[LocationNumber = $loc]/Transactions)' />
       </td>
       <td  class='numData'>
         <xsl:choose>
           <xsl:when test='sum(../Table1[LocationNumber = $loc]/Transactions) > 0'>
             <xsl:text>$</xsl:text>
             <xsl:value-of select="format-number((sum(../Table1[LocationNumber = $loc]/Sales) div sum(../Table1[LocationNumber = $loc]/Transactions)), '###,##0.00') " />
           </xsl:when>
           <xsl:otherwise>
             <xsl:text>$0.00</xsl:text>
           </xsl:otherwise>
         </xsl:choose>
       </td>
       <td  class='numData'>
         <!-- sum all sales that have the same location number -->
         <xsl:text>$</xsl:text>
         <xsl:value-of select="format-number(sum(../Table1[LocationNumber = $loc]/Sales), '###,##0.00') " />
       </td>
     </tr>
   </xsl:if>
   
  </xsl:template>

</xsl:stylesheet>
