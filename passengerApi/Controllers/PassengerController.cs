using System.Web.Http;
using passengerApi.Models;
using System.Data.SqlClient;
using System.Configuration;

namespace PassengerApi.Controllers
{
    public class PassengerController : ApiController
    {
        [HttpPost]
        [Route("api/passenger")]
        public IHttpActionResult ReceivePassenger([FromBody] Passenger passenger)
        {
            if (passenger == null || string.IsNullOrEmpty(passenger.TransltName))
                return BadRequest("Invalid passenger data");

            string connStr = ConfigurationManager.ConnectionStrings["PassengerDbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"INSERT INTO TlbTranslat 
            (TransltName, TransltScondName, TransltThreeName, TransltLastName, NumberPaspport, TransltNationlity, numbervisa, MobileTranslt, SexTranslte, PlaceAcess, DateCard, PlaceCard, IDLocalex, IDTiktex, Ticketamountex, CompanyId)
            VALUES 
            (@TransltName, @TransltScondName, @TransltThreeName, @TransltLastName, @NumberPaspport, @TransltNationlity, @numbervisa, @MobileTranslt, @SexTranslte, @PlaceAcess, @DateCard, @PlaceCard, @IDLocalex, @IDTiktex, @Ticketamountex, @CompanyId)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TransltName", passenger.TransltName);
                cmd.Parameters.AddWithValue("@TransltScondName", passenger.TransltScondName);
                cmd.Parameters.AddWithValue("@TransltThreeName", passenger.TransltThreeName);
                cmd.Parameters.AddWithValue("@TransltLastName", passenger.TransltLastName);
                cmd.Parameters.AddWithValue("@NumberPaspport", passenger.NumberPaspport);
                cmd.Parameters.AddWithValue("@TransltNationlity", passenger.TransltNationlity);
                cmd.Parameters.AddWithValue("@numbervisa", passenger.numbervisa);
                cmd.Parameters.AddWithValue("@MobileTranslt", passenger.MobileTranslt);
                cmd.Parameters.AddWithValue("@SexTranslte", passenger.SexTranslte);
                cmd.Parameters.AddWithValue("@PlaceAcess", passenger.PlaceAcess);
                cmd.Parameters.AddWithValue("@DateCard", passenger.DateCard);
                cmd.Parameters.AddWithValue("@PlaceCard", passenger.PlaceCard);
                cmd.Parameters.AddWithValue("@IDLocalex", passenger.IDLocalex);
                cmd.Parameters.AddWithValue("@IDTiktex", passenger.IDTiktex);
                cmd.Parameters.AddWithValue("@Ticketamountex", passenger.Ticketamountex);
                cmd.Parameters.AddWithValue("@CompanyId", passenger.CompanyId);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            return Ok(new { message = "Passenger data received successfully" });
        }


    }
}