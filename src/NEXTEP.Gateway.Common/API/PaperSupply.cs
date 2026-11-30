using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
	public class PaperSupply
	{
		#region Constants
		private const string _messageBody = @"
<table style='font-family:Trebuchet MS'>
	<tr>
		<td colspan='2' style='padding-bottom:10px'><h3>A customer has placed an order for paper supplies.</h3></td>
	</tr>
	<tr>
		<td colspan='2' style='padding-bottom:2px'><b><u>Customer Information</u></b></td>
	</tr>
	<tr>
		<td>Customer</td>
		<td>{0}</td>
	</tr>    
	<tr>
		<td>Location</td>
		<td>{1}</td>
	</tr>    
	<tr>
		<td colspan='2' style='padding-bottom:2px; padding-top:10px'><b><u>Order Information</u></b></td>
	</tr>
	<tr>
		<td>Cases</td>
		<td>{11}</td>
	</tr>    
	<tr>
		<td>Express Shipping</td>
		<td>{12}<td>
	</tr> 
	<tr>
		<td>PO #</td>
		<td>{13}</td>
	</tr>
	<tr>
		<td>Comments</td>
		<td>{14}</td>
	</tr>  
	<tr>
		<td colspan='2' style='padding-bottom:2px; padding-top:10px'><b><u>Contact Information</u></b></td>
	</tr>
    <tr>
       <td>First Name</td>
        <td>{7}</td>
    </tr>
    <tr>
       <td>Last Name</td>
        <td>{8}</td>
    </tr> 
    <tr>
       <td>Email</td>
        <td>{9}</td>
    </tr>
     <tr>
       <td>Phone Number</td>
        <td>{10}</td>
    </tr>    
		<td colspan='2' style='padding-bottom:2px; padding-top:10px'><b><u>Address Information</u></b></td>
	</tr>
	<tr>
		<td>Address</td>
		<td>{2}</td>
	</tr>    
	<tr>
		<td></td>
		<td>{3}</td>
	</tr>   
	<tr>
		<td>City</td>
		<td>{4}</td>
	</tr>  
	 <tr>
		<td>State</td>
		<td>{5}</td>
	</tr>  
	 <tr>
		<td>Zip</td>
		<td>{6}</td>
	</tr>
</table>
";

		#endregion

		public enum PaperTypes
		{
			Standard = 0
		}

		private Guid _paperSupplyId;

		public Guid PaperSupplyId
		{
			get { return _paperSupplyId; }
		}

		private Locations _location;

		public Locations Location
		{
			get { return _location; }
			set { _location = value; }
		}

		private string _locationAddress1;

		public string LocationAddress1
		{
			get { return _locationAddress1; }
			set { _locationAddress1 = value; }
		}

		private string _locationAddress2;

		public string LocationAddress2
		{
			get { return _locationAddress2; }
			set { _locationAddress2 = value; }
		}

		private string _locationCity;

		public string LocationCity
		{
			get { return _locationCity; }
			set { _locationCity = value; }
		}


		private string _locationState;

		public string LocationState
		{
			get { return _locationState; }
			set { _locationState = value; }
		}

		private string _locationPostalCode;

		public string LocationPostalCode
		{
			get { return _locationPostalCode; }
			set { _locationPostalCode = value; }
		}

		private string _poNumber;

		public string PONumber
		{
			get { return _poNumber; }
			set { _poNumber = value; }
		}


		private string _comments;

		public string Comments
		{
			get { return _comments; }
			set { _comments = value; }
		}


		private int _numberOfCases;

		public int NumberOfCases
		{
			get { return _numberOfCases; }
			set { _numberOfCases = value; }
		}

		private bool  _isExpressShipping;

		public bool  IsExpressShipping
		{
			get { return _isExpressShipping; }
			set { _isExpressShipping = value; }
		}

		private PaperTypes _paperType;

		public PaperTypes PaperType
		{
			get { return _paperType; }
			set { _paperType = value; }
		}

        private string _firstName;

        public string FirstName 
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        private string _lastName;

        public string LastName 
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        private string _phoneNumber;

        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set { _phoneNumber = value; }
        }

        private string _email;

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }


		
		public void EmailOrder(Common.API.Users user)
		{
			string subject = string.Format("Paper Supply Order for Customer: {0}, Location: {1}.", Location.Company.Name, Location.Name + "/" + Location.LocationIdentifier);

			string link = string.Format(NEXTEP.Gateway.Common.Properties.Settings.Default.PaperSupply_PaymentLink, PaperSupplyId.ToString());
            string body = string.Format(_messageBody, Location.Company.Name,
                                                       Location.Name,
                                                       LocationAddress1,
                                                       LocationAddress2,
                                                       LocationCity,
                                                       LocationState,
                                                       LocationPostalCode,
                                                       _firstName,
                                                       _lastName,
                                                       _email,
                                                       _phoneNumber,
                                                       NumberOfCases,
                                                       IsExpressShipping ? "Yes" : "No",
                                                       PONumber,
                                                       Comments,
                                                       IsExpressShipping ? "style='font-weight:bold; color: red;'" : "");

			NEXTEP.Gateway.Common.Utilities.Email.SendEmail(NEXTEP.Gateway.Common.Properties.Settings.Default.Default_From_Email, NEXTEP.Gateway.Common.Properties.Settings.Default.PaperSupply_ToEmail, subject, body);
		}
	

		public bool Create()
		{
			SqlConnection con = new SqlConnection(Database.GetMyNextepConnectionSring());
		   
			try
			{
				SqlParameter[] prm = new SqlParameter[12];
				prm[0] = new SqlParameter("@PaperSupplyId", SqlDbType.UniqueIdentifier);
				_paperSupplyId = Guid.NewGuid();
				prm[0].Value = PaperSupplyId;
				prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
				prm[1].Value = new Guid(Location.LocationId);
				prm[2] = new SqlParameter("@Address1", SqlDbType.VarChar, 50);
				prm[2].Value = LocationAddress1;
				prm[3] = new SqlParameter("@Address2", SqlDbType.VarChar, 50);
				prm[3].Value = LocationAddress2;
				prm[4] = new SqlParameter("@City", SqlDbType.VarChar, 50);
				prm[4].Value = LocationCity;
				prm[5] = new SqlParameter("@State", SqlDbType.VarChar, 2);
				prm[5].Value = LocationState;
				prm[6] = new SqlParameter("@PostalCode", SqlDbType.VarChar, 10);
				prm[6].Value = LocationPostalCode;
				prm[7] = new SqlParameter("@PONumber", SqlDbType.VarChar, 50);
				prm[7].Value = PONumber;
				prm[8] = new SqlParameter("@Comments", SqlDbType.VarChar, 512);
				prm[8].Value = Comments;
				prm[9] = new SqlParameter("@NumberOfCases", SqlDbType.Int);
				prm[9].Value = NumberOfCases;
				prm[10] = new SqlParameter("@IsExpressShipping", SqlDbType.Bit);
				prm[10].Value = IsExpressShipping;
				prm[11] = new SqlParameter("@PaperType", SqlDbType.Int);
				prm[11].Value = (int)PaperType;

			  
				//execute stored procedure
				SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "PaperSupply_Create", prm);

				return true;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				
			}
			finally
			{
				con.Close();
			}

			return false;
		}



		private void InitFromDataRow(DataRow dr)
		{
			_paperSupplyId = new Guid(dr["PaperSupplyId"].ToString());
			this.Location = Locations.GetLocation(dr["LocationId"].ToString());
			this.LocationAddress1 = dr["Address1"].ToString();
			if (dr["Address2"] != DBNull.Value)
			{
				this.LocationAddress2 = dr["Address2"].ToString();
			}
			this.LocationCity = dr["City"].ToString();
			this.LocationPostalCode= dr["PostalCode"].ToString();
			this.LocationState = dr["State"].ToString();
			if (dr["PONumber"] != DBNull.Value)
			{
				this.PONumber = dr["PONumber"].ToString();
			}
			if (dr["Comments"] != DBNull.Value)
			{
				this.Comments = dr["Comments"].ToString();
			}

			this.NumberOfCases = int.Parse(dr["NumberOfCases"].ToString());
			this.IsExpressShipping =Convert.ToBoolean(dr["IsExpressShipping"]);
			this.PaperType = (PaperTypes)int.Parse(dr["PaperType"].ToString());
		}


	   

	}
}
