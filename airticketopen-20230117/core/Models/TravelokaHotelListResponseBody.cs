// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaHotelListResponseBody : TeaModel {
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TravelokaHotelListResponseBodyData Data { get; set; }
        public class TravelokaHotelListResponseBodyData : TeaModel {
            [NameInMap("results")]
            [Validation(Required=false)]
            public List<TravelokaHotelListResponseBodyDataResults> Results { get; set; }
            public class TravelokaHotelListResponseBodyDataResults : TeaModel {
                [NameInMap("TracerId")]
                [Validation(Required=false)]
                public string TracerId { get; set; }

                [NameInMap("hotelInventory")]
                [Validation(Required=false)]
                public TravelokaHotelListResponseBodyDataResultsHotelInventory HotelInventory { get; set; }
                public class TravelokaHotelListResponseBodyDataResultsHotelInventory : TeaModel {
                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>USD</para>
                    /// </summary>
                    [NameInMap("currency")]
                    [Validation(Required=false)]
                    public string Currency { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>Deluxe King Room</para>
                    /// </summary>
                    [NameInMap("hotelRoomName")]
                    [Validation(Required=false)]
                    public string HotelRoomName { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("maxExtraBeds")]
                    [Validation(Required=false)]
                    public int? MaxExtraBeds { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("numChargedRooms")]
                    [Validation(Required=false)]
                    public int? NumChargedRooms { get; set; }

                    [NameInMap("providerOriginalRate")]
                    [Validation(Required=false)]
                    public TravelokaHotelListResponseBodyDataResultsHotelInventoryProviderOriginalRate ProviderOriginalRate { get; set; }
                    public class TravelokaHotelListResponseBodyDataResultsHotelInventoryProviderOriginalRate : TeaModel {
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

                }

                /// <summary>
                /// <b>Example:</b>
                /// <para>H001</para>
                /// </summary>
                [NameInMap("providerHotelId")]
                [Validation(Required=false)]
                public string ProviderHotelId { get; set; }

                [NameInMap("rooms")]
                [Validation(Required=false)]
                public List<TravelokaHotelListResponseBodyDataResultsRooms> Rooms { get; set; }
                public class TravelokaHotelListResponseBodyDataResultsRooms : TeaModel {
                    [NameInMap("beds")]
                    [Validation(Required=false)]
                    public List<TravelokaHotelListResponseBodyDataResultsRoomsBeds> Beds { get; set; }
                    public class TravelokaHotelListResponseBodyDataResultsRoomsBeds : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>KING</para>
                        /// </summary>
                        [NameInMap("bedType")]
                        [Validation(Required=false)]
                        public string BedType { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("numBeds")]
                        [Validation(Required=false)]
                        public int? NumBeds { get; set; }

                    }

                    [NameInMap("occupancyPolicy")]
                    [Validation(Required=false)]
                    public TravelokaHotelListResponseBodyDataResultsRoomsOccupancyPolicy OccupancyPolicy { get; set; }
                    public class TravelokaHotelListResponseBodyDataResultsRoomsOccupancyPolicy : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("maxChildOccupancy")]
                        [Validation(Required=false)]
                        public int? MaxChildOccupancy { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("maxOccupancy")]
                        [Validation(Required=false)]
                        public int? MaxOccupancy { get; set; }

                    }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>R001</para>
                    /// </summary>
                    [NameInMap("providerHotelRoomId")]
                    [Validation(Required=false)]
                    public string ProviderHotelRoomId { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>PAY_NOW</para>
                    /// </summary>
                    [NameInMap("rateType")]
                    [Validation(Required=false)]
                    public string RateType { get; set; }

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
