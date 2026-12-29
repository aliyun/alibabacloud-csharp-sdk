// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaBookingSummaryResponseBody : TeaModel {
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TravelokaBookingSummaryResponseBodyData Data { get; set; }
        public class TravelokaBookingSummaryResponseBodyData : TeaModel {
            [NameInMap("TracerId")]
            [Validation(Required=false)]
            public string TracerId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>BT1</para>
            /// </summary>
            [NameInMap("bookingToken")]
            [Validation(Required=false)]
            public string BookingToken { get; set; }

            [NameInMap("guests")]
            [Validation(Required=false)]
            public List<TravelokaBookingSummaryResponseBodyDataGuests> Guests { get; set; }
            public class TravelokaBookingSummaryResponseBodyDataGuests : TeaModel {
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

            [NameInMap("providerRoomBookingSummaryList")]
            [Validation(Required=false)]
            public List<TravelokaBookingSummaryResponseBodyDataProviderRoomBookingSummaryList> ProviderRoomBookingSummaryList { get; set; }
            public class TravelokaBookingSummaryResponseBodyDataProviderRoomBookingSummaryList : TeaModel {
                [NameInMap("availabilityToken")]
                [Validation(Required=false)]
                public string AvailabilityToken { get; set; }

                [NameInMap("cancellationPolicy")]
                [Validation(Required=false)]
                public TravelokaBookingSummaryResponseBodyDataProviderRoomBookingSummaryListCancellationPolicy CancellationPolicy { get; set; }
                public class TravelokaBookingSummaryResponseBodyDataProviderRoomBookingSummaryListCancellationPolicy : TeaModel {
                    [NameInMap("TracerId")]
                    [Validation(Required=false)]
                    public string TracerId { get; set; }

                    [NameInMap("providerCancellationPolicyInfoList")]
                    [Validation(Required=false)]
                    public List<TravelokaBookingSummaryResponseBodyDataProviderRoomBookingSummaryListCancellationPolicyProviderCancellationPolicyInfoList> ProviderCancellationPolicyInfoList { get; set; }
                    public class TravelokaBookingSummaryResponseBodyDataProviderRoomBookingSummaryListCancellationPolicyProviderCancellationPolicyInfoList : TeaModel {
                        [NameInMap("TracerId")]
                        [Validation(Required=false)]
                        public string TracerId { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>2026-10-28T00:00:00.000Z</para>
                        /// </summary>
                        [NameInMap("cancelDateTime")]
                        [Validation(Required=false)]
                        public string CancelDateTime { get; set; }

                        [NameInMap("cancellationFee")]
                        [Validation(Required=false)]
                        public double? CancellationFee { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>USD</para>
                        /// </summary>
                        [NameInMap("currency")]
                        [Validation(Required=false)]
                        public string Currency { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("nightCount")]
                        [Validation(Required=false)]
                        public int? NightCount { get; set; }

                    }

                }

                [NameInMap("mealPlan")]
                [Validation(Required=false)]
                public TravelokaBookingSummaryResponseBodyDataProviderRoomBookingSummaryListMealPlan MealPlan { get; set; }
                public class TravelokaBookingSummaryResponseBodyDataProviderRoomBookingSummaryListMealPlan : TeaModel {
                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>BF</para>
                    /// </summary>
                    [NameInMap("code")]
                    [Validation(Required=false)]
                    public string Code { get; set; }

                    [NameInMap("pax")]
                    [Validation(Required=false)]
                    public TravelokaBookingSummaryResponseBodyDataProviderRoomBookingSummaryListMealPlanPax Pax { get; set; }
                    public class TravelokaBookingSummaryResponseBodyDataProviderRoomBookingSummaryListMealPlanPax : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("adults")]
                        [Validation(Required=false)]
                        public int? Adults { get; set; }

                    }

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

                [NameInMap("roomBookingId")]
                [Validation(Required=false)]
                public string RoomBookingId { get; set; }

                [NameInMap("sellingRate")]
                [Validation(Required=false)]
                public TravelokaBookingSummaryResponseBodyDataProviderRoomBookingSummaryListSellingRate SellingRate { get; set; }
                public class TravelokaBookingSummaryResponseBodyDataProviderRoomBookingSummaryListSellingRate : TeaModel {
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

                    [NameInMap("taxes")]
                    [Validation(Required=false)]
                    public double? Taxes { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>574</para>
                    /// </summary>
                    [NameInMap("totalFare")]
                    [Validation(Required=false)]
                    public double? TotalFare { get; set; }

                }

                /// <summary>
                /// <b>Example:</b>
                /// <para>ISSUED</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>ISSUED</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            [NameInMap("totalRate")]
            [Validation(Required=false)]
            public TravelokaBookingSummaryResponseBodyDataTotalRate TotalRate { get; set; }
            public class TravelokaBookingSummaryResponseBodyDataTotalRate : TeaModel {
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

                [NameInMap("taxes")]
                [Validation(Required=false)]
                public double? Taxes { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>574</para>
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
