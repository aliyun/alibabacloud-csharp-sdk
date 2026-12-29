// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaRoomListResponseBody : TeaModel {
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TravelokaRoomListResponseBodyData Data { get; set; }
        public class TravelokaRoomListResponseBodyData : TeaModel {
            [NameInMap("results")]
            [Validation(Required=false)]
            public List<TravelokaRoomListResponseBodyDataResults> Results { get; set; }
            public class TravelokaRoomListResponseBodyDataResults : TeaModel {
                [NameInMap("TracerId")]
                [Validation(Required=false)]
                public string TracerId { get; set; }

                [NameInMap("inventories")]
                [Validation(Required=false)]
                public List<TravelokaRoomListResponseBodyDataResultsInventories> Inventories { get; set; }
                public class TravelokaRoomListResponseBodyDataResultsInventories : TeaModel {
                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>T1</para>
                    /// </summary>
                    [NameInMap("availabilityToken")]
                    [Validation(Required=false)]
                    public string AvailabilityToken { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("breakfastIncluded")]
                    [Validation(Required=false)]
                    public bool? BreakfastIncluded { get; set; }

                    [NameInMap("cancellationPolicy")]
                    [Validation(Required=false)]
                    public TravelokaRoomListResponseBodyDataResultsInventoriesCancellationPolicy CancellationPolicy { get; set; }
                    public class TravelokaRoomListResponseBodyDataResultsInventoriesCancellationPolicy : TeaModel {
                        [NameInMap("providerCancellationPolicyInfoList")]
                        [Validation(Required=false)]
                        public List<TravelokaRoomListResponseBodyDataResultsInventoriesCancellationPolicyProviderCancellationPolicyInfoList> ProviderCancellationPolicyInfoList { get; set; }
                        public class TravelokaRoomListResponseBodyDataResultsInventoriesCancellationPolicyProviderCancellationPolicyInfoList : TeaModel {
                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>2023-01-01T00:00:00.000Z</para>
                            /// </summary>
                            [NameInMap("cancelDateTime")]
                            [Validation(Required=false)]
                            public string CancelDateTime { get; set; }

                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>50.00</para>
                            /// </summary>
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

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("commissionRate")]
                    [Validation(Required=false)]
                    public double? CommissionRate { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>USD</para>
                    /// </summary>
                    [NameInMap("currency")]
                    [Validation(Required=false)]
                    public string Currency { get; set; }

                    [NameInMap("mealPlan")]
                    [Validation(Required=false)]
                    public TravelokaRoomListResponseBodyDataResultsInventoriesMealPlan MealPlan { get; set; }
                    public class TravelokaRoomListResponseBodyDataResultsInventoriesMealPlan : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>BF</para>
                        /// </summary>
                        [NameInMap("code")]
                        [Validation(Required=false)]
                        public string Code { get; set; }

                        [NameInMap("pax")]
                        [Validation(Required=false)]
                        public TravelokaRoomListResponseBodyDataResultsInventoriesMealPlanPax Pax { get; set; }
                        public class TravelokaRoomListResponseBodyDataResultsInventoriesMealPlanPax : TeaModel {
                            /// <summary>
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("adults")]
                            [Validation(Required=false)]
                            public int? Adults { get; set; }

                        }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("numChargedRooms")]
                    [Validation(Required=false)]
                    public int? NumChargedRooms { get; set; }

                    [NameInMap("providerOriginalRate")]
                    [Validation(Required=false)]
                    public TravelokaRoomListResponseBodyDataResultsInventoriesProviderOriginalRate ProviderOriginalRate { get; set; }
                    public class TravelokaRoomListResponseBodyDataResultsInventoriesProviderOriginalRate : TeaModel {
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
                    /// <para>PAY_NOW</para>
                    /// </summary>
                    [NameInMap("rateType")]
                    [Validation(Required=false)]
                    public string RateType { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("refundable")]
                    [Validation(Required=false)]
                    public bool? Refundable { get; set; }

                    [NameInMap("wifiIncluded")]
                    [Validation(Required=false)]
                    public bool? WifiIncluded { get; set; }

                }

                [NameInMap("room")]
                [Validation(Required=false)]
                public TravelokaRoomListResponseBodyDataResultsRoom Room { get; set; }
                public class TravelokaRoomListResponseBodyDataResultsRoom : TeaModel {
                    [NameInMap("beds")]
                    [Validation(Required=false)]
                    public List<TravelokaRoomListResponseBodyDataResultsRoomBeds> Beds { get; set; }
                    public class TravelokaRoomListResponseBodyDataResultsRoomBeds : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>KING</para>
                        /// </summary>
                        [NameInMap("bedType")]
                        [Validation(Required=false)]
                        public string BedType { get; set; }

                        [NameInMap("description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("numBeds")]
                        [Validation(Required=false)]
                        public int? NumBeds { get; set; }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>Deluxe King Room</para>
                    /// </summary>
                    [NameInMap("caption")]
                    [Validation(Required=false)]
                    public string Caption { get; set; }

                    [NameInMap("description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    [NameInMap("embeddedAssets")]
                    [Validation(Required=false)]
                    public List<TravelokaRoomListResponseBodyDataResultsRoomEmbeddedAssets> EmbeddedAssets { get; set; }
                    public class TravelokaRoomListResponseBodyDataResultsRoomEmbeddedAssets : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>600</para>
                        /// </summary>
                        [NameInMap("height")]
                        [Validation(Required=false)]
                        public int? Height { get; set; }

                        [NameInMap("url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>800</para>
                        /// </summary>
                        [NameInMap("width")]
                        [Validation(Required=false)]
                        public int? Width { get; set; }

                    }

                    [NameInMap("hasTerrace")]
                    [Validation(Required=false)]
                    public bool? HasTerrace { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>DOUBLE</para>
                    /// </summary>
                    [NameInMap("hotelRoomType")]
                    [Validation(Required=false)]
                    public string HotelRoomType { get; set; }

                    [NameInMap("occupancyPolicy")]
                    [Validation(Required=false)]
                    public TravelokaRoomListResponseBodyDataResultsRoomOccupancyPolicy OccupancyPolicy { get; set; }
                    public class TravelokaRoomListResponseBodyDataResultsRoomOccupancyPolicy : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("maxChildOccupancy")]
                        [Validation(Required=false)]
                        public int? MaxChildOccupancy { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("maxOccupancy")]
                        [Validation(Required=false)]
                        public int? MaxOccupancy { get; set; }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>H001</para>
                    /// </summary>
                    [NameInMap("providerHotelId")]
                    [Validation(Required=false)]
                    public string ProviderHotelId { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>R001</para>
                    /// </summary>
                    [NameInMap("providerHotelRoomId")]
                    [Validation(Required=false)]
                    public string ProviderHotelRoomId { get; set; }

                    [NameInMap("size")]
                    [Validation(Required=false)]
                    public TravelokaRoomListResponseBodyDataResultsRoomSize Size { get; set; }
                    public class TravelokaRoomListResponseBodyDataResultsRoomSize : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>30</para>
                        /// </summary>
                        [NameInMap("size")]
                        [Validation(Required=false)]
                        public double? Size { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>SQUARE_METER</para>
                        /// </summary>
                        [NameInMap("unit")]
                        [Validation(Required=false)]
                        public string Unit { get; set; }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>NS</para>
                    /// </summary>
                    [NameInMap("smokingPreferences")]
                    [Validation(Required=false)]
                    public string SmokingPreferences { get; set; }

                    [NameInMap("view")]
                    [Validation(Required=false)]
                    public string View { get; set; }

                }

            }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>CityCodeRequired</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>城市编码不能为空</para>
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
