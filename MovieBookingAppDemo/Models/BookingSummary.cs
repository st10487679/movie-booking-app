namespace MovieBookingAppDemo.Models
{
    public class BookingSummary
    {
        /*ViewModels are used to combine and seperate data from multiple models in a single structure for display purposes. 
         * 
         * a ViewModel is not a database entity and does not represent a table 
         *  It exists purly for presentation purposes i.e.  shows what the user needs to see
         */



        //dose not need a primary key, since its not a database entity
        //the  attributes names do not have to match their respective model names,
       //just needs to be decriptive enough so tou dont confuse it with the database names
        //Movie info
        public string MovieTitle { get; set; }

        public string MovieGenre { get; set; }
        //cinema Info
        public string CinemaName {  get; set; }
        public string CinemaLocation {  get; set; }

        //booking info 
       public DateTime BookingDate { get; set; }

        public int BookingId { get; set; }


    }
}
