<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl"
>
  <xsl:output method="html" indent="yes"/>



  <xsl:template match="NewDataSet" >
    <!--create the top of the XAML-->
    <UserControl xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
             mc:Ignorable="d" >
      <FlowDocumentScrollViewer Name="scroller" Margin="0, 0, 0, 0" VerticalScrollBarVisibility="Hidden" IsEnabled="False" >
        <FlowDocument Focusable="False">
          <Table CellSpacing="0" FontSize="19px" FontFamily="Calibri" Foreground="White" Focusable="False" IsEnabled="False">
            <Table.Columns>
              <TableColumn ></TableColumn>
              <TableColumn ></TableColumn>
              <TableColumn ></TableColumn>
            </Table.Columns>
            <TableRowGroup>

              
              <!-- summary numbers-->
              <xsl:apply-templates select="//Table2"/>

              <!-- do the header row for each sub table and write out the sub tables-->
              <TableRow >
                <TableCell TextAlignment="Left" Padding="0, 20, 10, 15" >
                  <Paragraph FontWeight="Bold">Transactions By Origin</Paragraph>
                  <Table Focusable="False" BorderBrush="White" BorderThickness="0 0 1 0">
                    <Table.Columns>
                      <TableColumn ></TableColumn>
                      <TableColumn ></TableColumn>
                      <TableColumn ></TableColumn>
                      <TableColumn ></TableColumn>
                    </Table.Columns>
                    <TableRowGroup>
                      <!-- orders by origin-->
                      <xsl:apply-templates select="//Table1"/>
                    </TableRowGroup>
                  </Table>
                </TableCell>
                <TableCell TextAlignment="Left" Padding="10, 20, 10, 20">
                  <Paragraph FontWeight="Bold">Open Items</Paragraph>
                  <Table Focusable="False" BorderBrush="White" BorderThickness="0 0 1 0">
                    <Table.Columns>
                      <TableColumn ></TableColumn>
                      <TableColumn ></TableColumn>
                      <TableColumn ></TableColumn>
                    </Table.Columns>
                    <TableRowGroup>
                      <!-- open (unfulfilled) items-->
                      <xsl:apply-templates select="//Table3"/>
                    </TableRowGroup>
                  </Table>
                </TableCell>
                <TableCell TextAlignment="Left" Padding="10, 20, 0, 20" >
                  <Paragraph FontWeight="Bold">Orders By Hour</Paragraph>
                  <Table Focusable="False">
                    <Table.Columns>
                      <TableColumn ></TableColumn>
                      <TableColumn ></TableColumn>
                      <TableColumn ></TableColumn>
                    </Table.Columns>
                    <TableRowGroup>
                      <!-- order by hour-->
                      <xsl:apply-templates select="//Table"/>
                    </TableRowGroup>
                  </Table>
                </TableCell>
              </TableRow>


              <!-- finish off the top level XAML -->
            </TableRowGroup>
          </Table>
        </FlowDocument>
      </FlowDocumentScrollViewer>
    </UserControl>
  </xsl:template>



  <!-- summary numbers-->
  <xsl:template match='Table2' >
    <TableRow >
      <TableCell TextAlignment="Left" >
        <Paragraph FontWeight="Bold" >
          Total Transactions: <xsl:value-of select='./OrderCount'/>
        </Paragraph>
      </TableCell>
      <TableCell TextAlignment="Left">
        <Paragraph FontWeight="Bold">
        </Paragraph>
      </TableCell>
      <TableCell TextAlignment="Left" >
        <Paragraph FontWeight="Bold">
          Average Fulfillment Time:
          <xsl:if test="./AvgTransactionTime >= 3600">
            <xsl:value-of select="format-number(floor(./AvgTransactionTime div 3600), '0')"/>:<xsl:value-of select="format-number(floor((./AvgTransactionTime mod 3600) div 60), '00')"/>:<xsl:value-of select="format-number(./AvgTransactionTime mod 60, '00')"/>
          </xsl:if>
          <xsl:if test="3600 > ./AvgTransactionTime">
            <xsl:value-of select="format-number(floor(./AvgTransactionTime div 60), '0')"/>:<xsl:value-of select="format-number(./AvgTransactionTime mod 60, '00')"/>
          </xsl:if>
        </Paragraph>
      </TableCell>
    </TableRow>
  </xsl:template>
  
  <!-- padding is left, top, right, bottom-->
 

  <!-- orders by origin-->
  <xsl:template match='Table1' >
    <TableRow>
      <TableCell TextAlignment="Left" ColumnSpan="3" >
        <Paragraph >
          <xsl:value-of select='./Origin'/>
        </Paragraph>
      </TableCell>
      <TableCell TextAlignment="Right" Padding="0, 0, 10, 5"  >
        <Paragraph >
          <xsl:value-of select='./OrderCount'/>
        </Paragraph>
      </TableCell>
    </TableRow>
  </xsl:template>

  <!-- open (unfulfilled) items-->
  <xsl:template match='Table3' >
    <TableRow>
      <TableCell TextAlignment="Left" ColumnSpan="2" >
        <Paragraph >
          <xsl:value-of select='./ItemText'/>
        </Paragraph>
      </TableCell>
      <TableCell TextAlignment="Right" Padding="0, 0, 20, 5"  >
        <Paragraph >
          <xsl:value-of select='./ItemCount'/>
        </Paragraph>
      </TableCell>
    </TableRow>
  </xsl:template>

  <!--Table is the orders by hour -->
  <xsl:template match='Table' >
    <TableRow>
      <TableCell TextAlignment="Left" ColumnSpan="2" >
        <Paragraph >
          <xsl:value-of select='./Time'/>:00 - <xsl:value-of select='./Time'/>:59
        </Paragraph>
      </TableCell>
      <TableCell TextAlignment="Right" Padding="0, 0, 20, 5" >
        <Paragraph >
          <xsl:value-of select='./OrderCount'/>
        </Paragraph>
      </TableCell>
    </TableRow>
  </xsl:template>

</xsl:stylesheet>