// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaBookResponseBody : TeaModel {
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TravelokaBookResponseBodyData Data { get; set; }
        public class TravelokaBookResponseBodyData : TeaModel {
            [NameInMap("TracerId")]
            [Validation(Required=false)]
            public string TracerId { get; set; }

            [NameInMap("bookSpec")]
            [Validation(Required=false)]
            public TravelokaBookResponseBodyDataBookSpec BookSpec { get; set; }
            public class TravelokaBookResponseBodyDataBookSpec : TeaModel {
                [NameInMap("TracerId")]
                [Validation(Required=false)]
                public string TracerId { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>2026-11-01</para>
                /// </summary>
                [NameInMap("checkInDate")]
                [Validation(Required=false)]
                public string CheckInDate { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>2026-11-03</para>
                /// </summary>
                [NameInMap("checkOutDate")]
                [Validation(Required=false)]
                public string CheckOutDate { get; set; }

                [NameInMap("contact")]
                [Validation(Required=false)]
                public TravelokaBookResponseBodyDataBookSpecContact Contact { get; set; }
                public class TravelokaBookResponseBodyDataBookSpecContact : TeaModel {
                    [NameInMap("TracerId")]
                    [Validation(Required=false)]
                    public string TracerId { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para><a href="mailto:john@example.com">john@example.com</a></para>
                    /// </summary>
                    [NameInMap("email")]
                    [Validation(Required=false)]
                    public string Email { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>John</para>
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
                    [NameInMap("personTitle")]
                    [Validation(Required=false)]
                    public string PersonTitle { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>[&quot;+628123456789&quot;]</para>
                    /// </summary>
                    [NameInMap("phone")]
                    [Validation(Required=false)]
                    public List<string> Phone { get; set; }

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

                /// <summary>
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("numRooms")]
                [Validation(Required=false)]
                public int? NumRooms { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>H001</para>
                /// </summary>
                [NameInMap("providerHotelId")]
                [Validation(Required=false)]
                public string ProviderHotelId { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>PAY_NOW</para>
                /// </summary>
                [NameInMap("rateType")]
                [Validation(Required=false)]
                public string RateType { get; set; }

                [NameInMap("roomSpecs")]
                [Validation(Required=false)]
                public List<TravelokaBookResponseBodyDataBookSpecRoomSpecs> RoomSpecs { get; set; }
                public class TravelokaBookResponseBodyDataBookSpecRoomSpecs : TeaModel {
                    [NameInMap("TracerId")]
                    [Validation(Required=false)]
                    public string TracerId { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>4b1c2b99-be21-4a08-882a-e8b01a944af8</para>
                    /// </summary>
                    [NameInMap("availabilityToken")]
                    [Validation(Required=false)]
                    public string AvailabilityToken { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("breakfastIncluded")]
                    [Validation(Required=false)]
                    public bool? BreakfastIncluded { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>R001</para>
                    /// </summary>
                    [NameInMap("providerHotelRoomId")]
                    [Validation(Required=false)]
                    public string ProviderHotelRoomId { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("refundable")]
                    [Validation(Required=false)]
                    public bool? Refundable { get; set; }

                    [NameInMap("sellingRate")]
                    [Validation(Required=false)]
                    public TravelokaBookResponseBodyDataBookSpecRoomSpecsSellingRate SellingRate { get; set; }
                    public class TravelokaBookResponseBodyDataBookSpecRoomSpecsSellingRate : TeaModel {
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
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("wifiIncluded")]
                    [Validation(Required=false)]
                    public bool? WifiIncluded { get; set; }

                }

                [NameInMap("sellingRate")]
                [Validation(Required=false)]
                public TravelokaBookResponseBodyDataBookSpecSellingRate SellingRate { get; set; }
                public class TravelokaBookResponseBodyDataBookSpecSellingRate : TeaModel {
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

                [NameInMap("totalSearchRate")]
                [Validation(Required=false)]
                public TravelokaBookResponseBodyDataBookSpecTotalSearchRate TotalSearchRate { get; set; }
                public class TravelokaBookResponseBodyDataBookSpecTotalSearchRate : TeaModel {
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
                /// <para>U1</para>
                /// </summary>
                [NameInMap("uniqueId")]
                [Validation(Required=false)]
                public string UniqueId { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("wifiIncluded")]
                [Validation(Required=false)]
                public bool? WifiIncluded { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>IO1</para>
            /// </summary>
            [NameInMap("bookingToken")]
            [Validation(Required=false)]
            public string BookingToken { get; set; }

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
