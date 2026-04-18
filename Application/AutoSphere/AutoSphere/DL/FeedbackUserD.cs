using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoSphere.BL;

namespace AutoSphere.DL
{
    internal class FeedbackUserD
    {
        public static string Insert(FeedbackUserB feedback)
        {
            int client_id = ClientID(feedback);
            int rating_id = RatingID(feedback);
            string dateOnly = DateTime.Today.ToString("yyyy-MM-dd");

            if (client_id == -1)
            {
                return "Please Enter your Correct Name";
            }

            string Query = $"INSERT INTO feedback (client_id, comment, rating_id, date) VALUES ({client_id}, '{feedback.Comment}', {rating_id}, '{dateOnly}');";
            SqlHelper.ExecuteDML(Query);
            return "Feedback Submitted";
        }
        public static int ClientID(FeedbackUserB feedback)
        {
            try
            {
                string Query = $"SELECT user_id FROM users WHERE name = '{feedback.Name}'";
                DataTable dt = SqlHelper.GetDataTable(Query);
                int id = int.Parse(dt.Rows[0]["user_id"].ToString());
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }
        public static int RatingID(FeedbackUserB feedback)
        {
            string Query = $"SELECT lookup_id FROM lookup WHERE type = 'rating' and value = '{feedback.Rating}';";
            DataTable dt = SqlHelper.GetDataTable(Query);
            int id = int.Parse(dt.Rows[0]["lookup_id"].ToString());
            return id;
        }
    }
}
