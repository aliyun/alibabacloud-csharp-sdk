// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaIssueRequest : TeaModel {
        [NameInMap("hotelBooking")]
        [Validation(Required=false)]
        public TravelokaIssueRequestHotelBooking HotelBooking { get; set; }
        public class TravelokaIssueRequestHotelBooking : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>IO1</para>
            /// </summary>
            [NameInMap("bookingToken")]
            [Validation(Required=false)]
            public string BookingToken { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>H001</para>
            /// </summary>
            [NameInMap("providerHotelId")]
            [Validation(Required=false)]
            public string ProviderHotelId { get; set; }

            [NameInMap("rooms")]
            [Validation(Required=false)]
            public List<TravelokaIssueRequestHotelBookingRooms> Rooms { get; set; }
            public class TravelokaIssueRequestHotelBookingRooms : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>T1</para>
                /// </summary>
                [NameInMap("availabilityToken")]
                [Validation(Required=false)]
                public string AvailabilityToken { get; set; }

                [NameInMap("guestInfo")]
                [Validation(Required=false)]
                public TravelokaIssueRequestHotelBookingRoomsGuestInfo GuestInfo { get; set; }
                public class TravelokaIssueRequestHotelBookingRoomsGuestInfo : TeaModel {
                    [NameInMap("guests")]
                    [Validation(Required=false)]
                    public List<TravelokaIssueRequestHotelBookingRoomsGuestInfoGuests> Guests { get; set; }
                    public class TravelokaIssueRequestHotelBookingRoomsGuestInfoGuests : TeaModel {
                        [NameInMap("TracerId")]
                        [Validation(Required=false)]
                        public string TracerId { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>Jane</para>
                        /// </summary>
                        [NameInMap("firstName")]
                        [Validation(Required=false)]
                        public string FirstName { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>Doe</para>
                        /// </summary>
                        [NameInMap("lastName")]
                        [Validation(Required=false)]
                        public string LastName { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>MR</para>
                        /// </summary>
                        [NameInMap("title")]
                        [Validation(Required=false)]
                        public string Title { get; set; }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("numAdults")]
                    [Validation(Required=false)]
                    public int? NumAdults { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("numChildren")]
                    [Validation(Required=false)]
                    public int? NumChildren { get; set; }

                }

                [NameInMap("perRoomBookedRate")]
                [Validation(Required=false)]
                public TravelokaIssueRequestHotelBookingRoomsPerRoomBookedRate PerRoomBookedRate { get; set; }
                public class TravelokaIssueRequestHotelBookingRoomsPerRoomBookedRate : TeaModel {
                    [NameInMap("TracerId")]
                    [Validation(Required=false)]
                    public string TracerId { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>USD</para>
                    /// </summary>
                    [NameInMap("currency")]
                    [Validation(Required=false)]
                    public string Currency { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("fees")]
                    [Validation(Required=false)]
                    public double? Fees { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("taxes")]
                    [Validation(Required=false)]
                    public double? Taxes { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>100.00</para>
                    /// </summary>
                    [NameInMap("totalFare")]
                    [Validation(Required=false)]
                    public double? TotalFare { get; set; }

                }

                /// <summary>
                /// <b>Example:</b>
                /// <para>R001</para>
                /// </summary>
                [NameInMap("providerHotelRoomId")]
                [Validation(Required=false)]
                public string ProviderHotelRoomId { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>U1</para>
            /// </summary>
            [NameInMap("uniqueId")]
            [Validation(Required=false)]
            public string UniqueId { get; set; }

        }

    }

}
