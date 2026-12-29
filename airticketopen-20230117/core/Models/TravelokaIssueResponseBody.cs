// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaIssueResponseBody : TeaModel {
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TravelokaIssueResponseBodyData Data { get; set; }
        public class TravelokaIssueResponseBodyData : TeaModel {
            [NameInMap("TracerId")]
            [Validation(Required=false)]
            public string TracerId { get; set; }

            [NameInMap("booking")]
            [Validation(Required=false)]
            public TravelokaIssueResponseBodyDataBooking Booking { get; set; }
            public class TravelokaIssueResponseBodyDataBooking : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>ON123456</para>
                /// </summary>
                [NameInMap("issuanceId")]
                [Validation(Required=false)]
                public string IssuanceId { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>H001</para>
                /// </summary>
                [NameInMap("providerHotelId")]
                [Validation(Required=false)]
                public string ProviderHotelId { get; set; }

                [NameInMap("rooms")]
                [Validation(Required=false)]
                public List<TravelokaIssueResponseBodyDataBookingRooms> Rooms { get; set; }
                public class TravelokaIssueResponseBodyDataBookingRooms : TeaModel {
                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>T1</para>
                    /// </summary>
                    [NameInMap("availabilityToken")]
                    [Validation(Required=false)]
                    public string AvailabilityToken { get; set; }

                    [NameInMap("guestInfo")]
                    [Validation(Required=false)]
                    public TravelokaIssueResponseBodyDataBookingRoomsGuestInfo GuestInfo { get; set; }
                    public class TravelokaIssueResponseBodyDataBookingRoomsGuestInfo : TeaModel {
                        [NameInMap("guests")]
                        [Validation(Required=false)]
                        public List<TravelokaIssueResponseBodyDataBookingRoomsGuestInfoGuests> Guests { get; set; }
                        public class TravelokaIssueResponseBodyDataBookingRoomsGuestInfoGuests : TeaModel {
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

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>ON123456-1</para>
                    /// </summary>
                    [NameInMap("hotelRoomBookingId")]
                    [Validation(Required=false)]
                    public string HotelRoomBookingId { get; set; }

                    [NameInMap("perRoomBookedRate")]
                    [Validation(Required=false)]
                    public TravelokaIssueResponseBodyDataBookingRoomsPerRoomBookedRate PerRoomBookedRate { get; set; }
                    public class TravelokaIssueResponseBodyDataBookingRoomsPerRoomBookedRate : TeaModel {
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
                /// <para>FLIGGY_GLOBAL_HOTEL</para>
                /// </summary>
                [NameInMap("sourceProvider")]
                [Validation(Required=false)]
                public string SourceProvider { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>U1</para>
                /// </summary>
                [NameInMap("uniqueId")]
                [Validation(Required=false)]
                public string UniqueId { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>SOLD_OUT</para>
            /// </summary>
            [NameInMap("failureReason")]
            [Validation(Required=false)]
            public string FailureReason { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>OK</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>CreateOrderFailed</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>创建订单失败</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>260E4F99-983D-1919-834C-5C42E98E5B2B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        [NameInMap("TracerId")]
        [Validation(Required=false)]
        public string TracerId { get; set; }

    }

}
